using BackTemplate.Net10.Interfaces;
using System.Net;
using System.Text.Json;

namespace BackTemplate.Net10.Helpers
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger _logger;
        private ITgBotService _tgBotService;

        public ErrorHandlerMiddleware(RequestDelegate next, ILogger<ErrorHandlerMiddleware> logger, ITgBotService tgBotService)
        {
            _next = next;
            _logger = logger;
            _tgBotService = tgBotService;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception error)
            {
                if (error.Message != "Invalid token")
                {
                    Console.WriteLine(error.ToString());
                    var requestBody = context.Items["RequestBody"] as string;
                    var path = context.Request.Path.Value;
                    var query = context.Request.QueryString;

                    await _tgBotService.SendMessageAsync(
                        $"Project:  Back .Net10 Template \n" +
                        $"\n" +
                        $"RequestPath: {path}{query} {requestBody} \n" +
                        $"\n" +
                        $"Date:  {DateTime.Now.ToString()}\n" +
                        $"\n" +
                        $"EventType:  {error.GetType().Name}\n" +
                        $"\n" +
                        $"message:\n {error.Message}");
                }


                var response = context.Response;
                response.ContentType = "application/json";

                switch (error)
                {
                    case AppException e:
                        // custom application error
                        response.StatusCode = (int)HttpStatusCode.BadRequest;
                        break;
                    case KeyNotFoundException e:
                        // not found error
                        response.StatusCode = (int)HttpStatusCode.NotFound;
                        break;
                    default:
                        // unhandled error
                        _logger.LogError(error, error.Message);
                        response.StatusCode = (int)HttpStatusCode.InternalServerError;
                        break;
                }

                var result = JsonSerializer.Serialize(new { message = error?.Message });
                await response.WriteAsync(result);
            }
        }
    }
}
