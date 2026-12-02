# API Middleware Error Log Handler

An ASP.NET Core REST API example that issues JWTs using Windows authentication, automatically logs requests and exceptions through middleware, and provides endpoints for querying those logs.

> **Storage note:** The application uses an Entity Framework Core `InMemory` database named `ErrorsHandler`. Users and logs exist only while the process is running and are lost when the API restarts. Configure persistent storage before using this in production.

## Benefits

- **Centralized exception handling:** Maps exception types to HTTP responses in one place, so controllers don’t need to define that logic individually.
- **Simpler error tracking:** Logs request and exception details with a searchable `IdErrorHandler` to help investigate reported issues.
- **Lightweight logging for smaller projects:** Provides local logging without requiring a separate service such as Application Insights.
- **Room to grow:** The current in-memory storage is temporary and can be replaced with persistent storage as the project grows.

## DEMO
### 1. Windows authentication and JWT
<img src="https://github.com/danielzuibarra/APIMIddlewareErrorLogHandler/blob/master/DEMO/01-windows-auth-jwt.gif" alt="01-windows-auth-jwt" width="480">
The API authenticates the Windows user and issues a JWT for subsequent requests.

### 2. Protected request and automatic logging
<img src="https://github.com/danielzuibarra/APIMIddlewareErrorLogHandler/blob/master/DEMO/02-protected-request-log.gif" alt="02-protected-request-log" width="480">
A protected request is made with the JWT, and the middleware automatically records its details.

### 3. Exception response and Search by error ID
<img src="https://github.com/danielzuibarra/APIMIddlewareErrorLogHandler/blob/master/DEMO/03-exception-response.gif" alt="03-exception-response" width="480">
The API returns the mapped HTTP status and an error ID, which is then used to find the corresponding log entry.

## Technologies

- C# and ASP.NET Core Web API on .NET 7.
- Windows integrated authentication through Negotiate for requesting a token.
- JWT Bearer authentication with HMAC-SHA256 signing to protect the other controllers.
- Entity Framework Core InMemory for demonstration storage.
- Swagger / OpenAPI, enabled in the `Development` environment.
- Newtonsoft.Json for serializing logged request data.

## Requirements and running the API

1. Install the .NET 7 SDK.
2. From the repository root, run:

   ```bash
   dotnet restore
   dotnet run --project APIMIddlewareErrorLogHandler/APIMIddlewareErrorLogHandler.csproj
   ```

3. With the local HTTPS profile, the API listens on `https://localhost:7029` and `http://localhost:5098`. In development, Swagger is available at `/swagger`.

Negotiate authentication must be enabled and configured correctly on the server/host. If you publish to IIS, review its authentication settings; the included IIS Express profile does not enable Windows Authentication by default.

## Authentication flow

1. The client calls `GET /Authorization/Token`. This controller requires Windows authentication (Negotiate). The host validates the integrated Windows identity, and the endpoint accepts an optional `userId` header. If omitted, it defaults to `1345`.
2. The service looks up an enabled user with that ID in the `User` table and creates an HMAC-SHA256 signed JWT. The token contains the `name` and `userid` claims. Its lifetime is configured by `JwtSettings:Expiration` (currently 480 minutes). On success, the response body contains the token as text.
3. For subsequent calls, the client sends the token in this header:

   ```http
   Authorization: Bearer <jwt>
   ```

   `ErrorHandlerController` and `ExceptionThrowerController` require JWT Bearer authentication. The token middleware reads the JWT claims to associate the `UserId` with log entries. The API validates the signature using the configured key, but does not validate the issuer or audience.

If the user is not registered or is disabled, the service returns an explanatory string instead of a JWT. **To complete:** make this case return an HTTP error status and define a consistent response contract.

### Request and logging flow

```mermaid
flowchart TD
    A[Client] --> B[GET /Authorization/Token]
    B --> C[Windows authentication with Negotiate]
    C --> D[Look up enabled user by userId]
    D --> E[Create signed JWT]
    E --> F[Return JWT to client]
    F --> G[Call protected API with Authorization: Bearer token]
    G --> H[HTTP request middleware captures request context]
    H --> I[Token middleware reads user claims]
    I --> J[JWT Bearer authentication and authorization]
    J --> K[Controller action]
    K -->|Successful response| L[Save request log]
    L --> M[Return response]
    K -->|Throws exception| N[Exception middleware catches exception]
    N --> O[Save exception and get IdErrorHandler]
    O --> P[Return mapped HTTP status and error ID]
```

## Automatic middleware logging

Middleware captures request context and saves log data, so individual controller actions do not need to implement their own logging:

- `HttpRequestHandler` captures the method, path, headers, query, body, route values, and form file metadata. After a request completes successfully, it saves a `Log` entry.
- `ExceptionHandler` catches exceptions that were not handled by request code, saves an exception entry, and returns the corresponding HTTP status.
- Entries are stored in the `ErrorsHandler` entity. They include `IdErrorHandler`, the user ID (if the token supplied `userid`), date, type, exception message and stack trace, request URL and method, User-Agent, and serialized request data. The model has an IP field, but the current code does not populate it.

### Request data captured

`ErrorData` contains an `HTTPEParams` object that may include:

- Headers that are not in the list of excluded standard headers.
- Query parameters and route values (the `action` and `controller` keys are omitted).
- The full body when the request is not a form.
- For forms, file metadata: content type, file name, and size. Binary file contents are not stored.

The middleware does not copy all standard headers indiscriminately: it excludes the names defined by ASP.NET and an additional list in `RquestHeaderNames`. However, custom headers or headers not included in those exclusion lists may be stored. The full request body is also logged. Avoid sending secrets or personal data in these fields, and review the exclusion list or add redaction before using the API with real data.

Requests that complete successfully create `Log` entries. If a request throws an exception, the request middleware rethrows it before inserting a successful-request log; the exception middleware saves a separate entry. Exception entries store the .NET exception type name in `LogType` (for example, `FileNotFoundException`).

### Log fields and their purpose

Each record in `ErrorsHandler` contains the following fields:

| Field | What it contains | Why it is useful |
| --- | --- | --- |
| `IdErrorHandler` | Automatically generated record ID. | Lets support or developers find a reported error quickly; exception responses include this ID when saving succeeds. |
| `UserId` | The `userid` claim from the JWT, when available and numeric. | Identifies which authenticated application user made the request. It is empty for requests without a usable JWT claim. |
| `Path` | Exception stack trace. | Helps locate the code path where an exception occurred. It is not populated for successful request logs. |
| `ErrorDate` | Date and time when the log record is created (`DateTime.Now`). | Helps find and order events by when they occurred. |
| `ErrorMessage` | Base exception message. | Gives a short description of the exception. It is not populated for successful request logs. |
| `ErrorData` | Serialized request data, including applicable headers, query values, body, form file metadata, and route values. | Provides request context for reproducing and diagnosing the issue. Review the data capture section above for exclusions and sensitive-data considerations. |
| `LogType` | `Log` for successful requests; the .NET exception type name for exceptions. | Distinguishes successful request records from exception records and shows the exception class. |
| `RequestUrl` | Request path (not the query string). | Shows which API route was called. Query parameters, when captured, are in `ErrorData`. |
| `RequestMethod` | HTTP method, such as `GET`, `POST`, or `DELETE`. | Helps identify the operation performed on the route. |
| `Browser` | The request's `User-Agent` header. | Provides client/browser information that can help reproduce client-specific problems. |
| `Ip` | The model includes this field, but the current code does not populate it. | Reserved for client IP tracking if it is implemented later. |

## Exceptions and HTTP responses

The middleware saves the exception before responding. When the log is saved, it appends the `IdErrorHandler` to the response text (`message - id`). This ID helps locate the log when someone reports a problem. If saving the log fails, the service returns `0` as the ID.

| Exception | HTTP status |
| --- | ---: |
| `UnauthorizedAccessException` | 401 Unauthorized |
| `HANDLEDException`, `ArgumentException`, `InvalidOperationException`, `BadHttpRequestException` | 400 Bad Request |
| `KeyNotFoundException`, `FileNotFoundException` | 404 Not Found |
| Any other exception | 500 Internal Server Error |

To add a rule, add the exception type to the `ExceptionHandler` switch and define the expected HTTP status. `HANDLEDException` is a custom exception intended for business errors that should return 400.

## Endpoints to try

All endpoints below, except `GET /Authorization/Token`, require the `Authorization: Bearer <jwt>` header.

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/Authorization/Token` | Issues a JWT after Windows authentication. Accepts an optional `userId` header; defaults to `1345`. |
| `GET` | `/api/ErrorHandler/ErrorsHandlers` | Queries logs with optional `StartDate`, `EndDate`, `LogType`, and `IdErrorHandler` query filters. Normal request entries use `Log`; exception entries store the .NET type name, such as `FileNotFoundException`. `page` and `rowsPerPage` are headers; defaults are 1 and 10. |
| `POST` | `/api/ErrorHandler/ErrorsHandlerSeedRquest/{fromRouteTest}` | Sample endpoint for observing query, body, header, and route binding. It currently returns 200 only; it does not insert test data. |
| `POST` | `/api/ExceptionThrower/UnauthorizedAccessException` | Throws `UnauthorizedAccessException` (401). |
| `DELETE` | `/api/ExceptionThrower/HANDLEDException` | Throws `HANDLEDException` (400). |
| `GET` | `/api/ExceptionThrower/FileNotFoundException` | Throws `FileNotFoundException` (404). |
| `GET` | `/api/ExceptionThrower/GenericException` | Throws an unclassified exception (500). |

Example: query a log by ID:

```http
GET /api/ErrorHandler/ErrorsHandlers?IdErrorHandler=1
Authorization: Bearer <jwt>
```

Example token request in PowerShell using the current Windows credentials (adjust the port if you use another profile):

```powershell
$token = Invoke-RestMethod -Uri "https://localhost:7029/Authorization/Token" -Method Get -UseDefaultCredentials -SkipCertificateCheck
```

Use `$token` as the Bearer token in Swagger or your HTTP client. To request a specific user in this demo, add the `userId: 1345` header to the token request.

## Configuration to review before publishing

- Replace `JwtSettings:Key` with a strong secret, store it outside the repository (for example, in environment variables or a secret store), and rotate any test key that has been shared.
- Confirm the token lifetime (`JwtSettings:Expiration`, in minutes), and configure issuer/audience if required.
- Configure a persistent database provider and a user provisioning/seed mechanism. User `1345`, inserted at startup, is a demonstration seed only.
- Complete deployment and operations details that are not defined in the code: URLs/environments, IIS/Negotiate configuration, log retention and access, sensitive data handling, and support contact.
- Align the `LogType` filter values: the enum declares `LOG` and `EXCEPTION`, but exceptions are currently stored with their .NET type name (`ArgumentException`, `FileNotFoundException`, etc.).
- Review logging of custom headers and full request bodies, as they may contain credentials or sensitive information.

## Contact

- **Author:** [Daniel Zuñiga](https://danielzuibarra.com/)
- **GitHub:** [@danielzuibarra](https://github.com/danielzuibarra)
- **Email:** danielzuibarra@gmail.com
- **LinkedIn:** [danielzuibarra](https://www.linkedin.com/in/danielzuibarra/)


