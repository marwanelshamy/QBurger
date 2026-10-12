using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QBurger.Core.Interfaces;
using QBurger.Shared.Constants;
using QBurger.ViewModels.Admin;

namespace QBurger.Controllers.Admin
{
    [Authorize(Roles = Roles.SuperAdmin)]
    [Route("Admin/Reviews")]
    public class AdminReviewsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminReviewsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET /Admin/Reviews?pendingOnly=true
        [Route("")]
        public async Task<IActionResult> Index(bool pendingOnly = false)
        {
            var reviews = await _unitOfWork.GetReviewsWithDetailsAsync();

            if (pendingOnly)
                reviews = reviews.Where(r => !r.IsApproved).ToList();

            var vm = reviews.Select(r => new ReviewModerationViewModel
            {
                Id = r.Id,
                ProductName = r.Product?.Name ?? "—",
                ReviewerName = r.ApplicationUser?.FullName ?? "—",
                Rating = r.Rating,
                Comment = r.Comment,
                IsApproved = r.IsApproved,
                CreatedAt = r.CreatedAt
            }).ToList();

            ViewBag.PendingOnly = pendingOnly;
            return View("~/Views/Admin/Reviews/Index.cshtml", vm);
        }

        // POST /Admin/Reviews/Approve/5
        [HttpPost("Approve/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var review = await _unitOfWork.Reviews.GetByIdAsync(id);
            if (review == null)
                return NotFound();

            review.IsApproved = true;
            _unitOfWork.Reviews.Update(review);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = "Review approved.";
            return RedirectToAction(nameof(Index));
        }

        // POST /Admin/Reviews/Reject/5 - unapprove (or re-hide if it was already approved)
        [HttpPost("Reject/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var review = await _unitOfWork.Reviews.GetByIdAsync(id);
            if (review == null)
                return NotFound();

            review.IsApproved = false;
            _unitOfWork.Reviews.Update(review);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = "Review hidden.";
            return RedirectToAction(nameof(Index));
        }

        // POST /Admin/Reviews/Delete/5
        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _unitOfWork.Reviews.GetByIdAsync(id);
            if (review == null)
                return NotFound();

            _unitOfWork.Reviews.Remove(review);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = "Review deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}