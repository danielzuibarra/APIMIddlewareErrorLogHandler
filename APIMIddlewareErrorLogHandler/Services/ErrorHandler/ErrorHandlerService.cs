using APIMIddlewareErrorLogHandler.DTOs;
using APIMIddlewareErrorLogHandler.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json;
using System.Reflection;
using System.Text;

namespace APIMIddlewareErrorLogHandler.Services.ErrorHandler
{
    public class ErrorHandlerService : IErrorHandlerService
    {
        private readonly TokenScopeDTO _tokenScopeDto;
        private readonly HttpRequestScopeDTO _httpRequestScopeDto;
        private readonly ErrorsHandlerDB _context;
        private ResultDTO _result = new ResultDTO();

        public ErrorHandlerService(TokenScopeDTO tokenScopeDto, HttpRequestScopeDTO httpRequestScopeDto, ErrorsHandlerDB context)
        {
            _tokenScopeDto = tokenScopeDto;
            _httpRequestScopeDto = httpRequestScopeDto;
            _context = context;
        }

        public async Task<int> InsertServerErrorHandler(Exception exception)
        {
            try
            {
                _context.ChangeTracker.Clear();
                var errorsHandler = new ErrorsHandler();
                errorsHandler.UserId = int.TryParse(_tokenScopeDto.UserId, out int userId) ? userId : null;
                errorsHandler.Path = exception.StackTrace;
                errorsHandler.ErrorDate = DateTime.Now;
                errorsHandler.ErrorMessage = exception.GetBaseException().Message;
                errorsHandler.ErrorData = GetData();
                errorsHandler.ErrorType = exception.GetType().Name;
                errorsHandler.RequestUrl = _httpRequestScopeDto.Url;
                errorsHandler.RequestMethod = _httpRequestScopeDto.Method;
                errorsHandler.Browser = _httpRequestScopeDto.Headers?[Microsoft.Net.Http.Headers.HeaderNames.UserAgent];
                await _context.ErrorsHandler.AddAsync(errorsHandler);
                await _context.SaveChangesAsync();
                return errorsHandler.IdErrorHandler;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetBaseException().Message);
                return 0;
            }
        }

        public async Task<ResultDTO> GetErrorsHandlers(GetErrorsHandlerDTO getErrorsHandlers, int page, int rowsPerPage)
        {
            try
            {
                PaginatorDTO _paginator = new PaginatorDTO();
                var query = _context.ErrorsHandler
                    .Where(x => (getErrorsHandlers.StartDate == null || x.ErrorDate.Date >= getErrorsHandlers.StartDate.Value.Date)
                    && (getErrorsHandlers.EndDate == null || x.ErrorDate.Date <= getErrorsHandlers.EndDate.Value.Date)
                    && (getErrorsHandlers.ErrorType == null || x.ErrorType.ToLower().Contains(getErrorsHandlers.ErrorType.ToLower()))
                    && (getErrorsHandlers.IdErrorHandler == null || x.IdErrorHandler == getErrorsHandlers.IdErrorHandler)
                    )
                    .Select(
                    x => new
                    {
                        x.IdErrorHandler,
                        x.UserId,
                        x.Path,
                        x.ErrorDate,
                        x.ErrorMessage,
                        x.ErrorData,
                        x.ErrorType,
                        x.RequestUrl,
                        x.RequestMethod,
                        x.Browser,
                        x.Ip,
                        x.Category
                    });
                var totalRecords = await query.CountAsync();
                if (page > 0 && rowsPerPage > 0)
                {
                    query = query.Skip((page - 1) * rowsPerPage).Take(rowsPerPage);
                }

                var errorsHandlers = await query.ToListAsync();
                var paginator = new PaginatorDTO
                {
                    ActualPage = page,
                    RowsPerPage = rowsPerPage,
                    Records = totalRecords,
                    Pages = rowsPerPage > 0 ? (int)Math.Ceiling((double)totalRecords / rowsPerPage) : 1
                };
                _result.Response = errorsHandlers;
                _result.Paginator = paginator;
                return _result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private string GetData()
        {
            try
            {

                HTTPEntranceParams httpEParams = new HTTPEntranceParams();

                if (!_httpRequestScopeDto.Headers.IsNullOrEmpty())
                {
                    var lDefaultHeaders = typeof(Microsoft.Net.Http.Headers.HeaderNames).GetFields(BindingFlags.Static | BindingFlags.Public).Select(p => p.GetValue(null).ToString()).ToList();
                    lDefaultHeaders.AddRange(typeof(HeaderNames).GetFields(BindingFlags.Static | BindingFlags.Public).Select(p => p.GetValue(null).ToString()).ToList());
                    var paramHeaders = _httpRequestScopeDto.Headers!.Where(h => !lDefaultHeaders.Contains(h.Key, StringComparer.InvariantCultureIgnoreCase));

                    if (paramHeaders.Any())
                    {
                        httpEParams.Headers = paramHeaders.ToDictionary(h => h.Key, h => h.Value.ToString());
                    }
                }

                if (_httpRequestScopeDto.Query!.Any())
                {
                    httpEParams.Query = _httpRequestScopeDto.Query!.ToDictionary(h => h.Key, h => h.Value.ToString());
                }

                if (!_httpRequestScopeDto.HasFormContentType && _httpRequestScopeDto.Body != null && _httpRequestScopeDto.Body.Length > 0)
                {
                    _httpRequestScopeDto.Body.Seek(0, SeekOrigin.Begin);
                    using (StreamReader reader = new StreamReader(_httpRequestScopeDto.Body, Encoding.UTF8, true, 1024, true))
                    {
                        httpEParams.Body = reader.ReadToEnd();
                    }

                }

                if (_httpRequestScopeDto.HasFormContentType && !_httpRequestScopeDto.Form.Files.IsNullOrEmpty())
                {
                    var dictionary = new Dictionary<string, string>();
                    foreach (var file in _httpRequestScopeDto.Form.Files)
                    {
                        dictionary.Add("ContentType", file.ContentType);
                        dictionary.Add("FileName", file.FileName);
                        dictionary.Add("Length", file.Length.ToString());
                    }
                    httpEParams.Form = dictionary;
                }

                if (_httpRequestScopeDto.RouteValues!.Any())
                {
                    var filteredRouteValues = _httpRequestScopeDto.RouteValues!.Where(h => h.Key != "action" && h.Key != "controller").ToDictionary(h => h.Key, h => h.Value?.ToString());

                    if (filteredRouteValues.Any())
                    {
                        httpEParams.Routes = filteredRouteValues;
                    }
                }

                return JsonConvert.SerializeObject(new HTTPParams(httpEParams));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetErrorData: {ex.Message} StackTrace: {ex.StackTrace}");
                return $"Error: GetErrorData: {ex.Message} StackTrace: {ex.StackTrace}";
            }
        }

        public async Task InsertServerLog()
        {
            try
            {
                _context.ChangeTracker.Clear();
                var errorsHandler = new ErrorsHandler();

                errorsHandler.UserId = int.TryParse(_tokenScopeDto.UserId, out int userId) ? userId : null;
                errorsHandler.ErrorDate = DateTime.Now;
                errorsHandler.ErrorData = GetData();
                errorsHandler.ErrorType = "Request";
                errorsHandler.RequestUrl = _httpRequestScopeDto.Url;
                errorsHandler.RequestMethod = _httpRequestScopeDto.Method;
                errorsHandler.Browser = _httpRequestScopeDto.Headers?[Microsoft.Net.Http.Headers.HeaderNames.UserAgent];
                errorsHandler.Category = "Log";
                await _context.ErrorsHandler.AddAsync(errorsHandler);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetBaseException().Message);
            }
        }

        public async Task<int> ErrorsHandlerSeed()
        {
            try
            {
                _context.ChangeTracker.Clear();
                var errorsHandler = new ErrorsHandler();
                errorsHandler.UserId = 12345;
                errorsHandler.ErrorDate = DateTime.Now;
                errorsHandler.ErrorMessage = "Error message seed";
                errorsHandler.ErrorData = "Seed";
                errorsHandler.ErrorType = "SeedException";
                errorsHandler.RequestUrl = "www.Seed.com";
                errorsHandler.RequestMethod = "Post";
                errorsHandler.Browser = "Firefox";
                errorsHandler.Category = "Log";
                await _context.ErrorsHandler.AddAsync(errorsHandler);
                await _context.SaveChangesAsync();
                return errorsHandler.IdErrorHandler;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetBaseException().Message);
                return 0;
            }
        }
    }
}
