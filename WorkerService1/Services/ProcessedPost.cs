namespace WorkerService1.Services;

// Value stored in Redis: the post itself plus which worker/thread processed it.
public record ProcessedPost(PostResponse Post, string WorkerId, int ThreadId, DateTimeOffset ProcessedAt);
