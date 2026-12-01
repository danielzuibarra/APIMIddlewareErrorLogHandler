namespace APIMIddlewareErrorLogHandler.Helpers
{
    public static class RquestHeaderNames
    {
        // Platform or operating system on which the user agent is running. For example: "Windows" or "Android".
        public static readonly string AcceptsecChUaPlatform = "sec-ch-ua-platform";

        // User-agent's branding and significant version information.
        public static readonly string AsecChUa = "sec-ch-ua";

        // Indicates whether the browser is on a mobile device. It can also be used by a desktop browser to indicate a preference for a "mobile" user experience.
        public static readonly string SecChUaMobile = "sec-ch-ua-mobile";

        // Relationship between a request initiator's origin and the origin of the requested resource
        public static readonly string SecFetchSite = "Sec-Fetch-Site";

        // Allows a server to distinguish between requests originating from a user navigating between HTML pages, and requests to load images and other resources
        public static readonly string SecFetchMode = "Sec-Fetch-Mode";

        // Determine whether to service a request based on whether it is appropriate for how it is expected to be used.
        public static readonly string SecFetchDest = "Sec-Fetch-Dest";

        // Is used to guarantee that the requests received by Kestrel were proxied by IIS and didn't come from some other source.
        public static readonly string MSASPNETCORETOKEN = "MS-ASPNETCORE-TOKEN";

        // For identifying the protocol (HTTP or HTTPS) that a client used to connect to a proxy or load balancer.
        public static readonly string XOriginalProto = "X-Original-Proto";

        // For identifying the original host requested by the client in the Host HTTP request header.
        public static readonly string XOriginalFor = "X-Original-For";

        // Specifies the version of the BranchCache protocol being used for peer-to-peer content distribution in Microsoft networks.
        public static readonly string XP2PPeerDist = "X-P2P-PeerDist";

        // Indicates the minimum and maximum supported versions of content information for Microsoft's BranchCache protocol
        public static readonly string XP2PPeerDistEx = "X-P2P-PeerDistEx";
    }
}
