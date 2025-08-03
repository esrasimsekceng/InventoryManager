using Microsoft.AspNetCore.Authorization;
using DepoStok.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace DepoStok.Controllers
{
    [Authorize]
    public class MalzemeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public MalzemeController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Malzeme Listesi
        public async Task<IActionResult> Index()
        {
            var materials = await _context.Materials.Include(m => m.MaterialLogs).ToListAsync();
            return View(materials);
        }

        // GET: Yeni Malzeme Ekleme Formu
        public IActionResult Yeni()
        {
            var viewModel = new MaterialViewModel { TotalQuantity = 0, FaultyQuantity = 0 };
            return View(viewModel);
        }

        // POST: Yeni Malzeme Kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Yeni(MaterialViewModel viewModel)
        {
            if (viewModel.FaultyQuantity > viewModel.TotalQuantity)
            {
                ModelState.AddModelError("FaultyQuantity", "Bozuk adet, toplam adetten büyük olamaz.");
            }

            if (ModelState.IsValid)
            {
                var material = new Material
                {
                    Name = viewModel.Name.Trim(),
                    TotalQuantity = viewModel.TotalQuantity,
                    FaultyQuantity = viewModel.FaultyQuantity
                };
                _context.Materials.Add(material);
                await _context.SaveChangesAsync();

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                _context.MaterialLogs.Add(new MaterialLog
                {
                    MaterialId = material.Id,
                    ActionType = "Added",
                    ActionDate = DateTime.Now,
                    Adet = material.TotalQuantity,
                    UserId = userId
                });
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Malzeme başarıyla eklendi!";
                return RedirectToAction("Index");
            }
            return View(viewModel);
        }

        // GET: Malzeme Düzenleme Formu
        public async Task<IActionResult> Duzenle(int? id)
        {
            if (id == null) return NotFound();
            var material = await _context.Materials.FindAsync(id);
            if (material == null) return NotFound();
            var viewModel = new MaterialViewModel
            {
                Id = material.Id,
                Name = material.Name,
                TotalQuantity = material.TotalQuantity,
                FaultyQuantity = material.FaultyQuantity
            };
            return View(viewModel);
        }

        // POST: Malzeme Güncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(MaterialViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                if (viewModel.FaultyQuantity > viewModel.TotalQuantity)
                {
                    ModelState.AddModelError("FaultyQuantity", "Bozuk adet, toplam adetten büyük olamaz.");
                    return View(viewModel);
                }
                var material = await _context.Materials.FindAsync(viewModel.Id);
                if (material == null) return NotFound();

                material.Name = viewModel.Name;
                material.TotalQuantity = viewModel.TotalQuantity;
                material.FaultyQuantity = viewModel.FaultyQuantity;

                _context.Update(material);
                await _context.SaveChangesAsync();

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                _context.MaterialLogs.Add(new MaterialLog
                {
                    MaterialId = material.Id,
                    ActionType = "Updated",
                    ActionDate = DateTime.Now,
                    Adet = 0,
                    UserId = userId
                });
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Malzeme başarıyla güncellendi!";
                return RedirectToAction(nameof(Index));
            }
            return View(viewModel);
        }

        // GET: Toplu Silme Sayfası
        public async Task<IActionResult> TopluSil()
        {
            var materials = await _context.Materials.ToListAsync();
            return View(materials);
        }

        // POST: Toplu Silme İşlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TopluSil(int[] selectedIds)
        {
            if (selectedIds != null && selectedIds.Length > 0)
            {
                var materialsToDelete = await _context.Materials
                    .Where(m => selectedIds.Contains(m.Id))
                    .ToListAsync();

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                foreach (var material in materialsToDelete)
                {
                    _context.MaterialLogs.Add(new MaterialLog
                    {
                        MaterialId = material.Id,
                        ActionType = "Deleted",
                        ActionDate = DateTime.Now,
                        Adet = material.TotalQuantity,
                        UserId = userId
                    });
                }

                _context.Materials.RemoveRange(materialsToDelete);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"{materialsToDelete.Count} malzeme başarıyla silindi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Lütfen silmek istediğiniz malzemeleri seçiniz.";
            }
            return RedirectToAction("Index");
        }

        // GET: Güncelleme için Malzeme Seçme Sayfası
        public async Task<IActionResult> GuncelleSec()
        {
            var materials = await _context.Materials.ToListAsync();
            return View(materials);
        }



        // MalzemeController.cs içine eklenecek

        // GET: /Malzeme/CalisirMalzemeler
        public async Task<IActionResult> CalisirMalzemeler()
        {
            var materials = await _context.Materials
                .Where(m => (m.TotalQuantity - m.FaultyQuantity) > 0)
                .OrderBy(m => m.Name)
                .ToListAsync();

            return View(materials);
        }

        // GET: /Malzeme/BozukMalzemeler
        public async Task<IActionResult> BozukMalzemeler()
        {
            var materials = await _context.Materials
                .Where(m => m.FaultyQuantity > 0)
                .OrderBy(m => m.Name)
                .ToListAsync();

            return View(materials);
        }




        // AJAX METOTLARI
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> YeniGeldi(int materialId, int quantity)
        {
            var material = await _context.Materials.FindAsync(materialId);
            if (material == null) return NotFound();

            material.TotalQuantity += quantity;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            _context.MaterialLogs.Add(new MaterialLog { MaterialId = materialId, ActionType = "NewArrival", ActionDate = DateTime.Now, Adet = quantity, UserId = userId });
            await _context.SaveChangesAsync();

            // DEĞİŞİKLİK: Geriye güncel stok sayılarını da gönderiyoruz
            return Json(new
            {
                success = true,
                message = $"{quantity} adet {material.Name} stoğa eklendi.",
                newTotal = material.TotalQuantity,
                newFaulty = material.FaultyQuantity
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Bozuldu(int materialId, int quantity)
        {
            var material = await _context.Materials.FindAsync(materialId);
            if (material == null) return NotFound();
            int workingQuantity = material.TotalQuantity - material.FaultyQuantity;
            if (quantity > workingQuantity)
            {
                return Json(new { success = false, message = $"Stokta sadece {workingQuantity} adet çalışır ürün var." });
            }

            material.FaultyQuantity += quantity;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            _context.MaterialLogs.Add(new MaterialLog { MaterialId = materialId, ActionType = "Faulty", ActionDate = DateTime.Now, Adet = quantity, UserId = userId });
            await _context.SaveChangesAsync();

            // DEĞİŞİKLİK: Geriye güncel stok sayılarını da gönderiyoruz
            return Json(new
            {
                success = true,
                message = $"{quantity} adet {material.Name} bozuk olarak işaretlendi.",
                newTotal = material.TotalQuantity,
                newFaulty = material.FaultyQuantity
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CikisYap(int materialId, int quantity)
        {
            var material = await _context.Materials.FindAsync(materialId);
            if (material == null) return NotFound();
            int workingQuantity = material.TotalQuantity - material.FaultyQuantity;
            if (quantity > workingQuantity)
            {
                return Json(new { success = false, message = $"Stokta en fazla {workingQuantity} adet çıkış yapabilirsiniz." });
            }

            material.TotalQuantity -= quantity;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            _context.MaterialLogs.Add(new MaterialLog { MaterialId = materialId, ActionType = "Dispatched", ActionDate = DateTime.Now, Adet = quantity, UserId = userId });
            await _context.SaveChangesAsync();

            // DEĞİŞİKLİK: Geriye güncel stok sayılarını da gönderiyoruz
            return Json(new
            {
                success = true,
                message = $"{quantity} adet {material.Name} çıkışı yapıldı.",
                newTotal = material.TotalQuantity,
                newFaulty = material.FaultyQuantity
            });
        }
    }
}