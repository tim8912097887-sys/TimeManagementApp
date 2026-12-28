using System.Collections.Concurrent;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TimeManagement.Api.Common.Responses;

namespace TimeManagement.Api.Common.Filters;

public sealed class RejectUnknownQueryParametersFilter(
    IModelMetadataProvider modelMetadataProvider
) : IResourceFilter, IOrderedFilter
{
    private static readonly ConcurrentDictionary<string, HashSet<string>> AllowedQueryParamsCache = new();
    private readonly IModelMetadataProvider _modelMetadataProvider = modelMetadataProvider;

    // Runs after RequireJsonContentTypeAttribute (Order = 0) and before model binding.
    public int Order => 10;

    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        var query = context.HttpContext.Request.Query;
        if (query.Count == 0)
        {
            return;
        }

        var allowedParams = GetAllowedQueryParameters(context.ActionDescriptor);
        var unknownParams = query.Keys
            .Where(key => !allowedParams.Contains(key))
            .ToList();

        if (unknownParams.Count > 0)
        {
            context.Result = new BadRequestObjectResult(
                ApiResponse.Fail(
                    ErrorCodes.ValidationError,
                    $"不支援的查詢參數: {string.Join(", ", unknownParams)}"));
        }
    }

    public void OnResourceExecuted(ResourceExecutedContext context)
    {
    }

    private HashSet<string> GetAllowedQueryParameters(ActionDescriptor actionDescriptor)
    {
        return AllowedQueryParamsCache.GetOrAdd(actionDescriptor.Id, _ =>
        {
            var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var parameter in actionDescriptor.Parameters)
            {
                AddParameterQueryNames(parameter, allowed);
            }

            foreach (var boundProperty in actionDescriptor.BoundProperties)
            {
                AddParameterQueryNames(boundProperty, allowed);
            }

            return allowed;
        });
    }

    private void AddParameterQueryNames(ParameterDescriptor parameter, HashSet<string> allowed)
    {
        if (parameter.BindingInfo?.BindingSource != BindingSource.Query)
        {
            return;
        }

        var metadata = _modelMetadataProvider.GetMetadataForType(parameter.ParameterType);
        if (metadata.IsComplexType)
        {
            var prefix = parameter.BindingInfo?.BinderModelName;
            foreach (var property in metadata.Properties)
            {
                if (!property.IsBindingAllowed)
                {
                    continue;
                }

                if (property.BindingSource is not null &&
                    property.BindingSource != BindingSource.Query)
                {
                    continue;
                }

                var propertyName = property.BinderModelName ?? property.PropertyName;
                if (string.IsNullOrEmpty(propertyName))
                {
                    continue;
                }

                var fullName = string.IsNullOrEmpty(prefix)
                    ? propertyName
                    : $"{prefix}.{propertyName}";

                allowed.Add(fullName);
            }
        }
        else
        {
            var name = parameter.BindingInfo?.BinderModelName ?? parameter.Name;
            if (!string.IsNullOrEmpty(name))
            {
                allowed.Add(name);
            }
        }
    }
}