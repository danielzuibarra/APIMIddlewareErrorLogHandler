namespace APIMIddlewareErrorLogHandler.Models
{
    public class HTTPParams
    {
        public HTTPParams(HTTPEntranceParams @params)
        {
            this.HTTPEParams = @params;
        }

        public HTTPEntranceParams HTTPEParams { get; set; }
    }

    public class HTTPEntranceParams
    {
        public Dictionary<string, string>? Headers { get; set; }
        public Dictionary<string, string>? Query { get; set; }
        public string? Body { get; set; }
        public Dictionary<string, string>? Form { get; set; }
        public Dictionary<string, string> Routes { get; set; }
    }
}
