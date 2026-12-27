using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Net.Http.Headers;
using TimeManagement.Api.Common.Responses;

namespace TimeManagement.Api.Validation.Tasks;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public sealed class RequireJsonContentTypeAttribute : Attribute, IResourceFilter
{
    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        var contentType = context.HttpContext.Request.ContentType;

        if (string.IsNullOrWhiteSpace(contentType) ||
            !MediaTypeHeaderValue.TryParse(contentType, out var mediaType) ||
            !mediaType.MediaType.Equals("application/json", StringComparison.OrdinalIgnoreCase))
        {
            context.Result = new ObjectResult(
                ApiResponse.Fail(ErrorCodes.UnsupportedMediaType, "不支援的 Content-Type"))
            {
                StatusCode = StatusCodes.Status415UnsupportedMediaType
            };
        }
    }

    public void OnResourceExecuted(ResourceExecutedContext context)
    {
    }
}