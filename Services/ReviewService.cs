using dotnet_book_review_app.Models;
using dotnet_book_review_app.Repositories;

namespace dotnet_book_review_app.Services;

public class ReviewService(ReviewRepository reviewRepository)
{
    private readonly ReviewRepository _reviewRepository = reviewRepository;

    public async Task<IEnumerable<Review>> GetAllReviewsAsync()
    {
        return await _reviewRepository.GetAllAsync();
    }

    public async Task<Review?> GetReviewByIdAsync(int id)
    {
        return await _reviewRepository.GetByIdAsync(id);
    }

    public async Task AddReviewAsync(Review review)
    {
        await _reviewRepository.AddAsync(review);
    }

    public async Task UpdateReviewAsync(Review review)
    {
        await _reviewRepository.UpdateAsync(review);
    }

    public async Task DeleteReviewAsync(int id)
    {
        await _reviewRepository.DeleteAsync(id);
    }
}