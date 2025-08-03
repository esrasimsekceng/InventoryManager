using Microsoft.AspNetCore.Authorization;
using DepoStok.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using PuppeteerSharp;
using PuppeteerSharp.Media;
using System.Collections.Generic;

namespace DepoStok.Controllers
{
    [Authorize]
    public class RaporController : Controller
    {
        private readonly AppDbContext _context;

        public RaporController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string seciliHareketTuru, int? seciliMalzemeId, string seciliPersonelId, DateTime? baslangicTarihi, DateTime? bitisTarihi)
        {
            var viewModel = new RaporViewModel
            {
                SeciliHareketTuru = seciliHareketTuru,
                SeciliMalzemeId = seciliMalzemeId,
                SeciliPersonelId = seciliPersonelId,
                BaslangicTarihi = baslangicTarihi,
                BitisTarihi = bitisTarihi
            };

            var query = _context.MaterialLogs.Include(log => log.Material).Include(log => log.User).AsQueryable();

            if (!string.IsNullOrEmpty(seciliHareketTuru))
            {
                if (seciliHareketTuru == "Giriş") { query = query.Where(log => log.ActionType == "NewArrival" || log.ActionType == "Added"); }
                else if (seciliHareketTuru == "Çıkış") { query = query.Where(log => log.ActionType == "Dispatched"); }
                else { query = query.Where(log => log.ActionType == seciliHareketTuru); }
            }
            if (seciliMalzemeId.HasValue) { query = query.Where(log => log.MaterialId == seciliMalzemeId.Value); }
            if (!string.IsNullOrEmpty(seciliPersonelId)) { query = query.Where(log => log.UserId == seciliPersonelId); }
            if (baslangicTarihi.HasValue) { query = query.Where(log => log.ActionDate >= baslangicTarihi.Value); }
            if (bitisTarihi.HasValue)
            {
                var gunSonu = bitisTarihi.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(log => log.ActionDate <= gunSonu);
            }

            viewModel.RaporSonuclari = await query.OrderByDescending(log => log.ActionDate).ToListAsync();
            viewModel.Malzemeler = new SelectList(await _context.Materials.OrderBy(m => m.Name).ToListAsync(), "Id", "Name", seciliMalzemeId);
            viewModel.Personeller = new SelectList(await _context.Users.OrderBy(u => u.UserName).ToListAsync(), "Id", "UserName", seciliPersonelId);

            return View(viewModel);
        }

        // Metot imzası Index ile tutarlı hale getirildi
        public async Task<IActionResult> ExcelAktar(string seciliHareketTuru, int? seciliMalzemeId, string seciliPersonelId, DateTime? baslangicTarihi, DateTime? bitisTarihi)
        {
            var query = _context.MaterialLogs.Include(log => log.Material).Include(log => log.User).AsQueryable();

            if (!string.IsNullOrEmpty(seciliHareketTuru))
            {
                if (seciliHareketTuru == "Giriş") { query = query.Where(log => log.ActionType == "NewArrival" || log.ActionType == "Added"); }
                else if (seciliHareketTuru == "Çıkış") { query = query.Where(log => log.ActionType == "Dispatched"); }
                else { query = query.Where(log => log.ActionType == seciliHareketTuru); }
            }
            if (seciliMalzemeId.HasValue) { query = query.Where(log => log.MaterialId == seciliMalzemeId.Value); }
            if (!string.IsNullOrEmpty(seciliPersonelId)) { query = query.Where(log => log.UserId == seciliPersonelId); }
            if (baslangicTarihi.HasValue) { query = query.Where(log => log.ActionDate >= baslangicTarihi.Value); }
            if (bitisTarihi.HasValue)
            {
                var gunSonu = bitisTarihi.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(log => log.ActionDate <= gunSonu);
            }
            var raporSonuclari = await query.OrderByDescending(log => log.ActionDate).ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Stok Raporu");
                var currentRow = 1;

                worksheet.Cell(currentRow, 1).Value = "Malzeme Adı";
                worksheet.Cell(currentRow, 2).Value = "İşlem Türü";
                worksheet.Cell(currentRow, 3).Value = "Adet";
                worksheet.Cell(currentRow, 4).Value = "İşlem Tarihi";
                worksheet.Cell(currentRow, 5).Value = "İşlemi Yapan Personel";
                worksheet.Row(1).Style.Font.Bold = true;

                foreach (var log in raporSonuclari)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = log.Material?.Name;
                    string actionText = log.ActionType;
                    switch (log.ActionType)
                    {
                        case "NewArrival": case "Added": actionText = "Giriş Yapıldı"; break;
                        case "Dispatched": actionText = "Çıkış Yapıldı"; break;
                        case "Faulty": actionText = "Bozuk İşaretlendi"; break;
                        case "Updated": actionText = "Güncellendi"; break;
                    }
                    worksheet.Cell(currentRow, 2).Value = actionText;
                    worksheet.Cell(currentRow, 3).Value = log.Adet;
                    worksheet.Cell(currentRow, 4).Value = log.ActionDate.ToString("dd.MM.yyyy HH:mm");
                    worksheet.Cell(currentRow, 5).Value = log.User?.UserName;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"StokRaporu_{DateTime.Now:yyyyMMdd}.xlsx");
                }
            }
        }

        // Metot imzası tutarlılık için güncellendi
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> RaporPdfView(string seciliHareketTuru, int? seciliMalzemeId, string seciliPersonelId, DateTime? baslangicTarihi, DateTime? bitisTarihi)
        {
            var query = _context.MaterialLogs.Include(log => log.Material).Include(log => log.User).AsQueryable();

            if (!string.IsNullOrEmpty(seciliHareketTuru))
            {
                if (seciliHareketTuru == "Giriş") { query = query.Where(log => log.ActionType == "NewArrival" || log.ActionType == "Added"); }
                else if (seciliHareketTuru == "Çıkış") { query = query.Where(log => log.ActionType == "Dispatched"); }
                else { query = query.Where(log => log.ActionType == seciliHareketTuru); }
            }
            if (seciliMalzemeId.HasValue) { query = query.Where(log => log.MaterialId == seciliMalzemeId.Value); }
            if (!string.IsNullOrEmpty(seciliPersonelId)) { query = query.Where(log => log.UserId == seciliPersonelId); }
            if (baslangicTarihi.HasValue) { query = query.Where(log => log.ActionDate >= baslangicTarihi.Value); }
            if (bitisTarihi.HasValue)
            {
                var gunSonu = bitisTarihi.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(log => log.ActionDate <= gunSonu);
            }
            var raporSonuclari = await query.OrderByDescending(log => log.ActionDate).ToListAsync();

            return View("RaporPdf", raporSonuclari);
        }

        // Metot imzası tutarlılık için güncellendi
        public async Task<IActionResult> PdfAktar(string seciliHareketTuru, int? seciliMalzemeId, string seciliPersonelId, DateTime? baslangicTarihi, DateTime? bitisTarihi)
        {
            await new BrowserFetcher().DownloadAsync();
            await using var browser = await Puppeteer.LaunchAsync(new LaunchOptions { Headless = true });
            await using var page = await browser.NewPageAsync();
            var url = Url.Action("RaporPdfView", "Rapor", new { seciliHareketTuru, seciliMalzemeId, seciliPersonelId, baslangicTarihi, bitisTarihi }, Request.Scheme);
            await page.GoToAsync(url, WaitUntilNavigation.Networkidle0);
            var pdfBytes = await page.PdfDataAsync(new PdfOptions { Format = PaperFormat.A4 });

            return File(pdfBytes, "application/pdf", $"StokRaporu_{DateTime.Now:yyyyMMdd}.pdf");
        }
    }
}