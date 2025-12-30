using Company.Resources.Application.IServices;
using Company.Resources.Core.DTO;
using Company.Resources.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Company.Resources.Web.Controllers
{
    [Authorize]
    public class GostController : Controller
    {
        private readonly IGostService _gostService;

        public GostController(IGostService gostService)
        {
            _gostService = gostService;
        }


        // GET: Controller
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString,
        int? pageNumber)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }
            ViewData["CurrentFilter"] = searchString;
            var gosts = (await _gostService.GetAllGostsAsync()); // Получаем все
            if (!string.IsNullOrEmpty(searchString))
            {
                gosts = gosts.Where(r => r.Name.ToLower().Contains(searchString.ToLower()));
            }
            switch (sortOrder)
            {
                case "name_desc":
                    gosts = gosts.OrderByDescending(s => s.Name);
                    break;
                default:
                    gosts = gosts.OrderBy(s => s.Name);
                    break;
            }
            int pageSize = 15;
            return View(PaginatedList<GostDto>.Create(gosts.ToList(), pageNumber ?? 1, pageSize));
        }


        // GET: /Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var gost = await _gostService.GetGostByIdAsync(id.Value);
            if (gost == null) return NotFound();
            return View(gost);
        }


        // GET: ResourceController/Create
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Gosts = await _gostService.GetAllGostsAsync();
            return View();
        }


        // POST: ResourceController/Create
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] CreateGostDto gostDto)
        {
            if (ModelState.IsValid)
            {
                await _gostService.AddGostAsync(gostDto);
                return RedirectToAction(nameof(Index));
            }
            return View(gostDto);
        }

        // GET: ResourceController/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var gost = await _gostService.GetGostByIdAsync(id.Value);
            if (gost == null) return NotFound();
            // Для Edit потребуется UpdateProductDto
            var updateDto = new UpdateGostDto
            {
                Id = gost.GostId,
                Name = gost.Name
            };
            return View(updateDto);
        }


        // POST: ResourceController/Edit/5
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] UpdateGostDto gostDto)
        {
            if (id != gostDto.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    await _gostService.UpdateGostAsync(id, gostDto);
                }
                catch (KeyNotFoundException)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Index));
            }
            return View(gostDto);
        }

        // GET: ResourceController/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var gost = await _gostService.GetGostByIdAsync(id.Value);
            if (gost == null) return NotFound();
            return View(gost);
        }

        // POST: ResourceController/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _gostService.DeleteGostAsync(id);
            return RedirectToAction(nameof(Index));
        }
        // Дополнительное отображение данных:
        // GET: Goods/FilteredGoods
        public async Task<IActionResult> FilteredGosts(int? gostId, string gostName)
        {
            IEnumerable<GostDto> gosts;

            if (!string.IsNullOrEmpty(gostName))
            {
                gosts = await _gostService.GetGostsByNameAsync(gostName);
            }
            else
            {
                gosts = await _gostService.GetAllGostsAsync();
            }
            return View(gosts);
        }
    }
}
