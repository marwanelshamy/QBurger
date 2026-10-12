using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QBurger.Core.Interfaces;
using QBurger.Core.Models;
using QBurger.Shared.Constants;
using QBurger.ViewModels.Admin;

namespace QBurger.Controllers.Admin
{
    [Authorize(Roles = Roles.SuperAdmin)]
    [Route("Admin/Branches")]
    public class AdminBranchController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminBranchController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET /Admin/Branches
        [Route("")]
        public async Task<IActionResult> Index()
        {
            var branches = (await _unitOfWork.Branches.GetAllAsync())
                .Select(b => new BranchListItemViewModel
                {
                    Id = b.Id,
                    Name = b.Name,
                    Address = b.Address,
                    PhoneNumber = b.PhoneNumber,
                    IsActive = b.IsActive,
                    AcceptsDelivery = b.AcceptsDelivery,
                    AcceptsPickup = b.AcceptsPickup
                })
                .OrderBy(b => b.Name)
                .ToList();

            return View("~/Views/Admin/Branches/Index.cshtml", branches);
        }

        // GET /Admin/Branches/Create
        [HttpGet("Create")]
        public IActionResult Create()
        {
            return View("~/Views/Admin/Branches/Create.cshtml", new BranchFormViewModel());
        }

        // POST /Admin/Branches/Create
        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BranchFormViewModel vm)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Admin/Branches/Create.cshtml", vm);

            var branch = new Branch
            {
                Name = vm.Name,
                Address = vm.Address,
                PhoneNumber = vm.PhoneNumber,
                WhatsAppNumber = vm.WhatsAppNumber,
                Latitude = vm.Latitude,
                Longitude = vm.Longitude,
                OpeningHours = vm.OpeningHours,
                IsActive = vm.IsActive,
                AcceptsDelivery = vm.AcceptsDelivery,
                AcceptsPickup = vm.AcceptsPickup
            };

            await _unitOfWork.Branches.AddAsync(branch);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = $"'{branch.Name}' was created.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Admin/Branches/Edit/5
        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var branch = await _unitOfWork.Branches.GetByIdAsync(id);
            if (branch == null)
                return NotFound();

            var vm = new BranchFormViewModel
            {
                Id = branch.Id,
                Name = branch.Name,
                Address = branch.Address,
                PhoneNumber = branch.PhoneNumber,
                WhatsAppNumber = branch.WhatsAppNumber,
                Latitude = branch.Latitude,
                Longitude = branch.Longitude,
                OpeningHours = branch.OpeningHours,
                IsActive = branch.IsActive,
                AcceptsDelivery = branch.AcceptsDelivery,
                AcceptsPickup = branch.AcceptsPickup
            };

            return View("~/Views/Admin/Branches/Edit.cshtml", vm);
        }

        // POST /Admin/Branches/Edit/5
        [HttpPost("Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BranchFormViewModel vm)
        {
            if (id != vm.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View("~/Views/Admin/Branches/Edit.cshtml", vm);

            var branch = await _unitOfWork.Branches.GetByIdAsync(id);
            if (branch == null)
                return NotFound();

            branch.Name = vm.Name;
            branch.Address = vm.Address;
            branch.PhoneNumber = vm.PhoneNumber;
            branch.WhatsAppNumber = vm.WhatsAppNumber;
            branch.Latitude = vm.Latitude;
            branch.Longitude = vm.Longitude;
            branch.OpeningHours = vm.OpeningHours;
            branch.IsActive = vm.IsActive;
            branch.AcceptsDelivery = vm.AcceptsDelivery;
            branch.AcceptsPickup = vm.AcceptsPickup;

            _unitOfWork.Branches.Update(branch);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = $"'{branch.Name}' was updated.";
            return RedirectToAction(nameof(Index));
        }

        // POST /Admin/Branches/Toggle/5
        [HttpPost("Toggle/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int id)
        {
            var branch = await _unitOfWork.Branches.GetByIdAsync(id);
            if (branch == null)
                return NotFound();

            branch.IsActive = !branch.IsActive;
            _unitOfWork.Branches.Update(branch);
            await _unitOfWork.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // POST /Admin/Branches/Delete/5
        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var branch = await _unitOfWork.Branches.GetByIdAsync(id);
            if (branch == null)
                return NotFound();

            // Guard: don't allow deleting a branch that has real order history -
            // OrderConfiguration uses DeleteBehavior.Restrict on Order->Branch,
            // so this would throw a DB exception anyway. Catch it here with a
            // friendlier message instead of a raw 500 error.
            try
            {
                _unitOfWork.Branches.Remove(branch);
                await _unitOfWork.SaveChangesAsync();
                TempData["Success"] = $"'{branch.Name}' was deleted.";
            }
            catch (Exception)
            {
                TempData["Error"] = $"Cannot delete '{branch.Name}' — it has existing orders. Disable it instead.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}