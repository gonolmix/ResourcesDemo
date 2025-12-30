using Company.Resources.Application.IServices;
using Company.Resources.Core.DTO;
using Company.Resources.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Company.Resources.Web.Controllers
{
    [Authorize]
    public class ResourceController : Controller
    {
        private readonly IResourceService _resourceService;
        private readonly IGostService _gostService;

        public ResourceController(IResourceService resourceService, IGostService gostService)
        {
            _resourceService = resourceService;
            _gostService = gostService;
        }


        // GET: ResourceController
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString,
        int? pageNumber)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["GostSortParm"] = sortOrder == "Gost" ? "gost_desc" : "Gost";
            ViewData["CharacteristicsSortParm"] = sortOrder == "Characteristics" ? "characteristics_desc" : "Characteristics";
            ViewData["UnitSortParam"] = sortOrder == "Unit" ? "unit_desc" : "Unit";
            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }
            ViewData["CurrentFilter"] = searchString;
            var resources = (await _resourceService.GetAllResourcesAsync()); // Получаем все
         if (!string.IsNullOrEmpty(searchString))
            {
                resources = resources.Where(r => (r.Name != null && r.Name.ToLower().Contains(searchString.ToLower())) || (r.GostName != null && r.GostName.ToLower().Contains(searchString.ToLower())));
            }
            switch (sortOrder)
            {
                case "name_desc":
                    resources = resources.OrderByDescending(s => s.Name);
                    break;
                case "Gost":
                    resources = resources.OrderBy(s => s.GostName);
                    break;
                case "gost_desc":
                    resources = resources.OrderByDescending(s => s.GostName);
                    break;
                case "Characteristics":
                    resources = resources.OrderBy(s => s.Characteristics);
                    break;
                case "characteristics_desc":
                    resources = resources.OrderByDescending(s => s.Characteristics);
                    break;
                case "Unit":
                    resources = resources.OrderBy(s => s.Unit);
                    break;
                case "unit_desc":
                    resources = resources.OrderByDescending(s => s.Unit);
                    break;
                default:
                    resources = resources.OrderBy(s => s.Name);
                    break;
            }
            int pageSize = 15;
            return View(PaginatedList<ResourceDto>.Create(resources.ToList(), pageNumber ?? 1, pageSize));
        }


        // GET: ResourceController/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var resource = await _resourceService.GetResourceByIdAsync(id.Value);
            if (resource == null) return NotFound();
            return View(resource);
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
        public async Task<IActionResult>Create([Bind("Name,GostId,Characteristics,Unit")]CreateResourceDto resourceDto)
        {
            if (ModelState.IsValid)
            {
                await _resourceService.AddResourceAsync(resourceDto);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Gosts = await _gostService.GetAllGostsAsync();
            return View(resourceDto);
        }

        // GET: ResourceController/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var resource = await _resourceService.GetResourceByIdAsync(id.Value);
            if (resource == null) return NotFound();
            ViewBag.Gosts = await _gostService.GetAllGostsAsync();
            // Для Edit потребуется UpdateProductDto
            UpdateResourceDto updateDto;
            if (resource.GostName == null || resource.GostName == "")
            {
                updateDto = new UpdateResourceDto
                {
                    Id = resource.ResourceId,
                    Name = resource.Name,
                    Characteristics = resource.Characteristics,
                    Unit = resource.Unit,
                };
            }
            else
            { 
                updateDto = new UpdateResourceDto
            {
                Id = resource.ResourceId,
                Name = resource.Name,
                Characteristics = resource.Characteristics,
                Unit = resource.Unit,
                GostId = (await _gostService.GetGostByNameAsync(resource.GostName)).GostId
            };
            }
            return View(updateDto);
        }


        // POST: ResourceController/Edit/5
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,[Bind("Id,Name,GostId,Characteristics,Unit")]UpdateResourceDto resourceDto)
        {
            if (id != resourceDto.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    await _resourceService.UpdateResourceAsync(id, resourceDto);
                }
                catch (KeyNotFoundException)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Gosts = await _gostService.GetAllGostsAsync();
            return View(resourceDto);
        }

        // GET: ResourceController/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var resource = await _resourceService.GetResourceByIdAsync(id.Value);
            if (resource == null) return NotFound();
            return View(resource);
        }

        // POST: ResourceController/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _resourceService.DeleteResourceAsync(id);
            return RedirectToAction(nameof(Index));
        }




    }
}
