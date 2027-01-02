using Refit;

namespace WorkerService1.Services;

public interface IPostApi
{
    [Get("/posts")]
    Task<List<PostResponse>> GetPostsAsync(CancellationToken cancellationToken = default);

    [Get("/posts")]
    Task<ApiResponse<List<PostResponse>>> GetPosts2Async(CancellationToken cancellationToken = default);
}
