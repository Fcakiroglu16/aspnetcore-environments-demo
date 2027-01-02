using System.Text.Json;
using System.Text.Json.Serialization;

namespace WorkerService1.Services;

// Refit 17+ does not build JSON metadata by reflection; response types must be listed here.
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(List<PostResponse>))]
[JsonSerializable(typeof(ProcessedPost))]
public partial class PostApiJsonContext : JsonSerializerContext;
