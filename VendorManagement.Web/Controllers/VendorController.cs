using Microsoft.AspNetCore.Mvc;
using VendorManagement.Common.Models;
using VendorManagement.Core.DTOs;
using VendorManagement.Core.Interfaces;

namespace VendorManagement.Web.Controllers
{
    public class VendorController : Controller
    {
        private readonly IVendorService _vendorService;

        public VendorController(IVendorService vendorService)
        {
            _vendorService = vendorService;
        }

        // Vendor List Page
        public IActionResult Index()
        {
            return View();
        }

        // AJAX call: Search + Filter
        [HttpPost]
        public async Task<IActionResult> Search(VendorSearchDto searchDto)
        {
            var (items, total) = await _vendorService.SearchAsync(searchDto);
            return PartialView("_VendorListPartial", items);
        }

        // Create View
        public IActionResult Create()
        {
            return View();
        }

        // Save New Vendor
        [HttpPost]
        public async Task<IActionResult> Create(VendorCreateDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _vendorService.CreateAsync(model);
            TempData["Success"] = "Vendor created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // Edit View
        public async Task<IActionResult> Edit(int id)
        {
            var vendor = await _vendorService.GetByIdAsync(id);
            if (vendor == null)
                return NotFound();

            return View(vendor);
        }

        // Update
        [HttpPost]
        public async Task<IActionResult> Edit(int id, VendorCreateDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _vendorService.UpdateAsync(id, model);
            TempData["Success"] = "Vendor updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // Delete (AJAX)
        [HttpPost]
        public async Task<JsonResult> Delete(int id)
        {
            await _vendorService.DeleteAsync(id);
            return Json(ApiResponse<string>.SuccessResponse("Vendor deleted successfully"));
        }
    }
}
