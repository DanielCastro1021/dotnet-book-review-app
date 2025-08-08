using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using dotnet_book_review_app.Services;
using dotnet_book_review_app.Models;
using System.Security.Claims;

namespace dotnet_book_review_app.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly ReviewService _reviewService;
        private readonly BookService _bookService;

        public ReviewsController(ReviewService reviewService, BookService bookService)
        {
            _reviewService = reviewService;
            _bookService = bookService;
        }

        // GET: Reviews/Create/5 (BookId)
        [Authorize]
        public async Task<IActionResult> Create(int bookId)
        {
            var book = await _bookService.GetBookByIdAsync(bookId);
            if (book == null)
            {
                return NotFound();
            }

            ViewBag.Book = book;
            var review = new Review { BookId = bookId };
            return View(review);
        }

        // POST: Reviews/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(Review review)
        {
            if (ModelState.IsValid)
            {
                // Get the current user's ID
                review.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
                review.CreatedDate = DateTime.UtcNow;

                await _reviewService.AddReviewAsync(review);
                TempData["SuccessMessage"] = "Review added successfully!";
                return RedirectToAction("Details", "Books", new { id = review.BookId });
            }

            // If we got this far, something failed, redisplay form
            var book = await _bookService.GetBookByIdAsync(review.BookId);
            ViewBag.Book = book;
            return View(review);
        }

        // GET: Reviews/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var review = await _reviewService.GetReviewByIdAsync(id);
            if (review == null)
            {
                return NotFound();
            }

            // Check if the current user owns this review
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (review.UserId != currentUserId)
            {
                return Forbid();
            }

            var book = await _bookService.GetBookByIdAsync(review.BookId);
            ViewBag.Book = book;
            return View(review);
        }

        // POST: Reviews/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, Review review)
        {
            if (id != review.Id)
            {
                return NotFound();
            }

            // Check if the current user owns this review
            var existingReview = await _reviewService.GetReviewByIdAsync(id);
            if (existingReview == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (existingReview.UserId != currentUserId)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Preserve original values
                    review.UserId = existingReview.UserId;
                    review.CreatedDate = existingReview.CreatedDate;

                    await _reviewService.UpdateReviewAsync(review);
                    TempData["SuccessMessage"] = "Review updated successfully!";
                    return RedirectToAction("Details", "Books", new { id = review.BookId });
                }
                catch (KeyNotFoundException)
                {
                    return NotFound();
                }
            }

            var book = await _bookService.GetBookByIdAsync(review.BookId);
            ViewBag.Book = book;
            return View(review);
        }

        // GET: Reviews/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _reviewService.GetReviewByIdAsync(id);
            if (review == null)
            {
                return NotFound();
            }

            // Check if the current user owns this review
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (review.UserId != currentUserId)
            {
                return Forbid();
            }

            var book = await _bookService.GetBookByIdAsync(review.BookId);
            ViewBag.Book = book;
            return View(review);
        }

        // POST: Reviews/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var review = await _reviewService.GetReviewByIdAsync(id);
            if (review == null)
            {
                return NotFound();
            }

            // Check if the current user owns this review
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (review.UserId != currentUserId)
            {
                return Forbid();
            }

            var bookId = review.BookId;

            try
            {
                await _reviewService.DeleteReviewAsync(id);
                TempData["SuccessMessage"] = "Review deleted successfully!";
                return RedirectToAction("Details", "Books", new { id = bookId });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
