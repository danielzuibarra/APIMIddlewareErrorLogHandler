using System.Text.Json.Serialization;

namespace APIMIddlewareErrorLogHandler.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum LogType
    {
        // For any request that is not an exception, such as logging information or warnings.
        LOG,
        // For any request that results in an exception, such as unhandled exceptions or errors that occur during processing.
        EXCEPTION
    }
}
