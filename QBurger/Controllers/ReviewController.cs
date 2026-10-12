using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using QBurger.Core.Interfaces;
using QBurger.Core.Models;
using QBurger.ViewModels.Menu;

namespace QBurger.Controllers
{
    // Must be logged in to review - prevents anonymous/guest spam reviews
    [Authorize]
    [EnableRateLimiting("checkout")]
    public class ReviewController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        // POST /Review/Submit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(ReviewSubmitViewModel vm, int branchId)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please provide a valid rating (1-5 stars).";
                return RedirectToAction("Details", "Menu", new { id = vm.ProductId, branchId });
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge(); // shouldn't happen given [Authorize], but safe fallback

            var review = new Review
            {
                ProductId = vm.ProductId,
                ApplicationUserId = user.Id,
                Rating = vm.Rating,
                Comment = vm.Comment,
                IsApproved = false // always starts pending - admin moderates (Step 24 second half)
            };

            await _unitOfWork.Reviews.AddAsync(review);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = "Thanks! Your review has been submitted and is awaiting approval.";
            return RedirectToAction("Details", "Menu", new { id = vm.ProductId, branchId });
        }
    }
}