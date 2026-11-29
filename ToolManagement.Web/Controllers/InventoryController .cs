
using Microsoft.AspNetCore.Mvc;
using ToolManagement.Web.DTOs;
using ToolManagement.Web.DTOs.Inventory;
using ToolManagement.Web.Services.Interfaces;

namespace ToolManagement.Web.Controllers
{
    public class InventoryController : Controller
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        // GET: Inventory
        public async Task<IActionResult> Index()
        {
            var inventory = await _inventoryService.GetAllInventoryAsync();

            return View(inventory);
        }

        // GET: Inventory/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var item = await _inventoryService.GetInventoryByIdAsync(id);

            if (item == null)
                return NotFound();

            return View(item);
        }

        // GET: Inventory/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Inventory/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InventoryCreateDto inventory)
        {
            if (!ModelState.IsValid)
                return View(inventory);

            var result = await _inventoryService.AddInventoryAsync(inventory);

            if (result)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Unable to add inventory.");

            return View(inventory);
        }

        // GET: Inventory/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _inventoryService.GetInventoryByIdAsync(id);

            if (item == null)
                return NotFound();

            var inventoryDto = new InventoryCreateDto
            {
                ToolId = item.ToolId,
                Quantity = item.Quantity,
                MinimumStock = item.MinimumStock
            };

            ViewBag.Id = id;

            return View(inventoryDto);
        }

        // POST: Inventory/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, InventoryCreateDto inventory)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Id = id;
                return View(inventory);
            }

            var result = await _inventoryService.UpdateInventoryAsync(id, inventory);

            if (result)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Unable to update inventory.");

            ViewBag.Id = id;
            return View(inventory);
        }

        // GET: Inventory/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _inventoryService.GetInventoryByIdAsync(id);

            if (item == null)
                return NotFound();

            return View(item);
        }

        // POST: Inventory/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _inventoryService.DeleteInventoryAsync(id);

            if (!result)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }
    }
}
