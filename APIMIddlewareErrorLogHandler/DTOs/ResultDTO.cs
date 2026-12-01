using Newtonsoft.Json;

namespace APIMIddlewareErrorLogHandler.DTOs
{
    public class ResultDTO
    {
        [JsonProperty("Paginator", NullValueHandling = NullValueHandling.Ignore)]
        public object? Paginator { get; set; }

        [JsonProperty("Response", NullValueHandling = NullValueHandling.Ignore)]
        public object? Response { get; set; } = string.Empty;

        [JsonProperty("Error", NullValueHandling = NullValueHandling.Ignore)]
        public string? Error { get; set; }
    }
}
