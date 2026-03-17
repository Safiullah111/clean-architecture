using System.Diagnostics;
using System.Text.Json;
using VRLBioVeriSys.Application.Contract.Common;
using VRLBioVeriSys.Application.Contract.Common.Expections.BusinessExceptions;
using VRLBioVeriSys.Application.Contract.Localization;
using VRLBioVeriSys.EntityFrameWork.Exceptions;
using VRLBioVeriSys.Presentation.MiddleWare;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IExceptionStatusCodeMapper _statusCodeMapper;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IExceptionStatusCodeMapper statusCodeMapper)
    {
        _next = next;
        _logger = logger;
        _statusCodeMapper = statusCodeMapper;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (BusinessException bex)
        {
            _logger.LogWarning(bex, "Business exception occurred.");

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = 403;

            var error = new ApiError
            {
                Code = bex.Code,
                Message = L.Get(bex.Code, bex.Message)
            };
            await context.Response.WriteAsync(JsonSerializer.Serialize(ApiResponse<string>.Fail(error)));
        }
        catch (RepositoryException rex)
        {
            _logger.LogWarning(rex, "Repository exception occurred.");

            context.Response.ContentType = "application/json";
            context.Response.ContentType = "application/json";

            context.Response.StatusCode = 403;


            var error = new ApiError
            {
                Entity = rex.Message,
                Details = rex.ExceptionsList?.ToList()
            };
            await context.Response.WriteAsync(JsonSerializer.Serialize(ApiResponse<string>.Fail(error)));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception.");
            var traceId = context.TraceIdentifier;

            _logger.LogError(ex, "Unhandled exception occurred. TraceId: {TraceId}", traceId);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            var errorResponse = new ApiError
            {
                Code = "InternalServerError",
                Message = "An unexpected error occurred. Please contact support.",
                TraceId = traceId
            }
        ;

            await context.Response.WriteAsync(JsonSerializer.Serialize(ApiResponse<string>.Fail(errorResponse)));
        }
    }
}
