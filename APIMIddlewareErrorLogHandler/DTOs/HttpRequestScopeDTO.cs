namespace APIMIddlewareErrorLogHandler.DTOs
{
    public class HttpRequestScopeDTO
    {
        public string? Url { get; set; }
        public string? Method { get; set; }
        public IHeaderDictionary? Headers { get; set; }
        public IQueryCollection? Query { get; set; }
        public Stream? Body { get; set; }
        public bool HasFormContentType { get; set; } = false;
        public IFormCollection? Form { get; set; }
        public RouteValueDictionary? RouteValues { get; set; }
    }
}
