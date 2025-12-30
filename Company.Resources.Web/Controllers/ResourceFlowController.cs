using Company.Resources.Application.IServices;
using Company.Resources.Application.Services;
using Company.Resources.Core.DTO;
using Company.Resources.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Company.Resources.Web.Controllers
{
    [Authorize]
    public class ResourceFlowController : Controller
    {
        private readonly IResourceService _resourceService;
        private readonly IResourceFlowService _resourceFlowService;

        public ResourceFlowController(IResourceFlowService resourceFlowService, IResourceService resourceService)
        {
            _resourceFlowService = resourceFlowService;
            _resourceService = resourceService;
        }


        // GET: ResourceController
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString,
        int? pageNumber)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["ResourceSortParm"] = sortOrder == "Resource" ? "resource_desc" : "Resource";
            ViewData["YearSortParm"] = sortOrder == "Year" ? "year_desc" : "Year";
            ViewData["QuarterSortParam"] = sortOrder == "Quarter" ? "quarter_desc" : "Quarter";
            ViewData["DeliveredQtySortParm"] = sortOrder == "DeliveredQty" ? "deliveredQty_desc" : "DeliveredQty";
            ViewData["UsedQtySortParm"] = sortOrder == "UsedQty" ? "usedQty_desc" : "UsedQty";
            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }
            ViewData["CurrentFilter"] = searchString;
            var resourceFlows = (await _resourceFlowService.GetAllResourceFlowsAsync()); // Получаем все
            if (!string.IsNullOrEmpty(searchString))
            {
                resourceFlows = resourceFlows.Where(rf => (rf.ResourceName != null && rf.ResourceName.ToLower().Contains(searchString.ToLower())));
            }
            switch (sortOrder)
            {
                case "Resource":
                    resourceFlows = resourceFlows.OrderByDescending(rf => rf.ResourceName);
                    break;
                case "resource_desc":
                    resourceFlows = resourceFlows.OrderByDescending(rf => rf.ResourceName);
                    break;
                case "Year":
                    resourceFlows = resourceFlows.OrderBy(rf => rf.Year);
                    break;
                case "year_desc":
                    resourceFlows = resourceFlows.OrderByDescending(rf => rf.Year);
                    break;
                case "Quarter":
                    resourceFlows = resourceFlows.OrderBy(rf => rf.Quarter);
                    break;
                case "quarter_desc":
                    resourceFlows = resourceFlows.OrderByDescending(rf => rf.Quarter);
                    break;
                case "DeliveredQty":
                    resourceFlows = resourceFlows.OrderBy(rf => rf.DeliveredQty);
                    break;
                case "deliveredQty_desc":
                    resourceFlows = resourceFlows.OrderByDescending(rf => rf.DeliveredQty);
                    break;
                case "UsedQty":
                    resourceFlows = resourceFlows.OrderBy(rf => rf.UsedQty);
                    break;
                case "usedQty_desc":
                    resourceFlows = resourceFlows.OrderByDescending(rf => rf.UsedQty);
                    break;
                default:
                    resourceFlows = resourceFlows.OrderBy(rf => rf.ResourceFlowId);
                    break;
            }
            int pageSize = 15;
            return View(PaginatedList<ResourceFlowDto>.Create(resourceFlows.ToList(), pageNumber ?? 1, pageSize));
        }


        // GET: PlanSupplyController/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var resourceFlow = await _resourceFlowService.GetResourceFlowByIdAsync(id.Value);
            if (resourceFlow == null) return NotFound();
            return View(resourceFlow);
        }


        // GET: PlanSupplyController/Create
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Resources = await _resourceService.GetAllResourcesAsync();
            return View();
        }


        // POST: PlanSupplyController/Create
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ResourceId, Year, Quarter, DeliveredQty, UsedQty")] CreateResourceFlowDto resourceFlowDto)
        {
            if (ModelState.IsValid)
            {
                await _resourceFlowService.AddResourceFlowAsync(resourceFlowDto);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Resources = await _resourceService.GetAllResourcesAsync();
            return View(resourceFlowDto);
        }

        // GET: PlanSupplyController/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var resourceFlow = await _resourceFlowService.GetResourceFlowByIdAsync(id.Value);
            if (resourceFlow == null) return NotFound();
            ViewBag.Resources = await _resourceService.GetAllResourcesAsync();
            var updateDto = new UpdateResourceFlowDto
            {
                Id = resourceFlow.ResourceFlowId,
                Year = resourceFlow.Year,
                Quarter = resourceFlow.Quarter,
                DeliveredQty = resourceFlow.DeliveredQty,
                UsedQty = resourceFlow.UsedQty,
                ResourceId = resourceFlow.ResourceId
            };
            return View(updateDto);
        }


        // POST: PlanSupplyController/Edit/5
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ResourceId, Year, Quarter, DeliveredQty, UsedQty")] UpdateResourceFlowDto resourceFlowDto)
        {
            if (id != resourceFlowDto.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    await _resourceFlowService.UpdateResourceFlowAsync(id, resourceFlowDto);
                }
                catch (KeyNotFoundException)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Resources = await _resourceService.GetAllResourcesAsync();
            return View(resourceFlowDto);
        }

        // GET: PlanSupplyController/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var resourceFlow = await _resourceFlowService.GetResourceFlowByIdAsync(id.Value);
            if (resourceFlow == null) return NotFound();
            return View(resourceFlow);
        }

        // POST: PlanSupplyController/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _resourceFlowService.DeleteResourceFlowAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
