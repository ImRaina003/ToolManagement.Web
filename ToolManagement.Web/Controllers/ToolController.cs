
using Microsoft.AspNetCore.Mvc;
using ToolManagement.Web.DTOs;
using ToolManagement.Web.DTOs.Tools;
using ToolManagement.Web.Services.Interfaces;


namespace ToolManagement.Web.Controllers
{
    public class ToolController : Controller
    {
        private readonly IToolService _toolService;

        public ToolController(IToolService toolService)
        {
            _toolService = toolService;
        }

        // GET: Tools
        public async Task<IActionResult> Index()
        {
            var tools = await _toolService.GetAllToolsAsync();

            return View(tools);
        }

        // GET: Tools/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var tool = await _toolService.GetToolByIdAsync(id);

            if (tool == null)
                return NotFound();

            return View(tool);
        }

        // GET: Tools/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Tools/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ToolDto tool)
        {
            if (!ModelState.IsValid)
                return View(tool);

            var result = await _toolService.AddToolAsync(tool);

            if (result)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Unable to create tool.");

            return View(tool);
        }

        // GET: Tools/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var tool = await _toolService.GetToolByIdAsync(id);

            if (tool == null)
                return NotFound();

            var toolDto = new ToolDto
            {
                ToolName = tool.ToolName,
                ToolType = tool.ToolType,
                Price = tool.Price
            };

            ViewBag.Id = id;

            return View(toolDto);
        }

        // POST: Tools/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ToolDto tool)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Id = id;
                return View(tool);
            }

            var result = await _toolService.UpdateToolAsync(id, tool);

            if (result)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Unable to update tool.");

            ViewBag.Id = id;
            return View(tool);
        }

        // GET: Tools/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var tool = await _toolService.GetToolByIdAsync(id);

            if (tool == null)
                return NotFound();

            return View(tool);
        }

        // POST: Tools/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _toolService.DeleteToolAsync(id);

            if (!result)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }
    }
}
