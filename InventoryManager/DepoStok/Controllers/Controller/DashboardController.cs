using DepoStok.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DepoStok.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager; // UserManager eklendi

        // Constructor güncellendi
        public DashboardController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Kart İstatistikleri
                ViewBag.TotalQuantity = await _context.Materials.SumAsync(m => m.TotalQuantity);
                ViewBag.FaultyQuantity = await _context.Materials.SumAsync(m => m.FaultyQuantity);
                ViewBag.WorkingQuantity = (ViewBag.TotalQuantity ?? 0) - (ViewBag.FaultyQuantity ?? 0);

                // --- YENİ EKLENEN KOD: Son Giriş Yapanları Çekme ---
                var lastLogins = await _context.LoginLogs
                    .Include(l => l.User) // Kullanıcı bilgisini de getirmek için
                    .OrderByDescending(l => l.LoginDate)
                    .Take(2)
                    .ToListAsync();

                ViewBag.LastLogins = lastLogins;
                // --- BİTTİ ---

                // Pasta Grafiği İçin Veriler (Bugünkü İşlemler)
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);
                int addedCount = await _context.MaterialLogs.CountAsync(x => x.ActionDate >= today && x.ActionDate < tomorrow && (x.ActionType == "Added" || x.ActionType == "NewArrival"));
                int faultyCount = await _context.MaterialLogs.CountAsync(x => x.ActionDate >= today && x.ActionDate < tomorrow && x.ActionType == "Faulty");
                int deletedCount = await _context.MaterialLogs.CountAsync(x => x.ActionDate >= today && x.ActionDate < tomorrow && x.ActionType == "Deleted");
                int updatedCount = await _context.MaterialLogs.CountAsync(x => x.ActionDate >= today && x.ActionDate < tomorrow && x.ActionType == "Updated");
                int dispatchedCount = await _context.MaterialLogs.CountAsync(x => x.ActionDate >= today && x.ActionDate < tomorrow && x.ActionType == "Dispatched");

                ViewBag.AddedCount = addedCount;
                ViewBag.FaultyCount = faultyCount;
                ViewBag.DeletedCount = deletedCount;
                ViewBag.UpdatedCount = updatedCount;
                ViewBag.DispatchedCount = dispatchedCount; // Çıkış yapılanları da grafiğe ekleyebiliriz

                ViewBag.TotalTodaysTransactions = addedCount + faultyCount + deletedCount + updatedCount + dispatchedCount;

                return View();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Dashboard verileri yüklenirken bir hata oluştu.";
                // Hata durumunda ViewBag'leri sıfırla
                ViewBag.TotalQuantity = 0;
                ViewBag.FaultyQuantity = 0;
                ViewBag.WorkingQuantity = 0;
                ViewBag.LastLogins = new List<LoginLog>();
                ViewBag.TotalTodaysTransactions = 0;
                return View();
            }
        }
    }
}