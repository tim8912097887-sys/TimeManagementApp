// using TimeManagement.Api.Common.Exceptions;
// using TimeManagement.Api.Common.Responses;
// using TimeManagement.Api.DTOs.Tasks;
// using TimeManagement.Api.Entities.Tasks;
// using TaskStatus = TimeManagement.Api.Entities.Tasks.TaskStatus;

// namespace TimeManagement.Api.Validation.Tasks;

// public static class TaskValidator
// {
//     public static Guid ParseTaskId(string id)
//     {
//         if (!Guid.TryParseExact(id, "D", out var taskId))
//         {
//             throw new DomainException(
//                 StatusCodes.Status400BadRequest,
//                 ErrorCodes.InvalidTaskId,
//                 "Task ID 格式錯誤");
//         }

//         return taskId;
//     }

//     public static (string Title, TaskPriority Priority, int? EstimatedDuration) ValidateCreate(
//         CreateTaskRequestDto? request)
//     {
//         if (request is null)
//         {
//             throw new DomainException(
//                 StatusCodes.Status400BadRequest,
//                 ErrorCodes.ValidationError,
//                 "請求資料驗證失敗");
//         }

//         var title = ValidateTitle(request.Title);
//         var priority = ValidatePriority(request.Priority);
//         var estimatedDuration = ValidateEstimatedDuration(request.EstimatedDuration);

//         return (title, priority, estimatedDuration);
//     }

//     public static (
//         bool HasTitle, string? Title,
//         bool HasPriority, TaskPriority? Priority,
//         bool HasEstimatedDuration, int? EstimatedDuration,
//         bool HasStatus, TaskStatus? Status) ValidateUpdate(UpdateTaskRequestDto? request)
//     {
//         if (request is null)
//         {
//             throw new DomainException(
//                 StatusCodes.Status400BadRequest,
//                 ErrorCodes.ValidationError,
//                 "請求資料驗證失敗");
//         }

//         if (!request.Title.HasValue &&
//             !request.Priority.HasValue &&
//             !request.EstimatedDuration.HasValue &&
//             !request.Status.HasValue)
//         {
//             throw new DomainException(
//                 StatusCodes.Status400BadRequest,
//                 ErrorCodes.EmptyUpdate,
//                 "沒有提供任何更新欄位");
//         }

//         string? title = null;
//         if (request.Title.HasValue)
//         {
//             title = ValidateTitle(request.Title.Value);
//         }

//         TaskPriority? priority = null;
//         if (request.Priority.HasValue)
//         {
//             priority = ValidatePriority(request.Priority.Value);
//         }

//         int? estimatedDuration = null;
//         if (request.EstimatedDuration.HasValue)
//         {
//             estimatedDuration = ValidateEstimatedDuration(request.EstimatedDuration.Value);
//         }

//         TaskStatus? status = null;
//         if (request.Status.HasValue)
//         {
//             status = ValidateStatus(request.Status.Value);
//         }

//         return (
//             request.Title.HasValue, title,
//             request.Priority.HasValue, priority,
//             request.EstimatedDuration.HasValue, estimatedDuration,
//             request.Status.HasValue, status
//         );
//     }

//     public static (TaskStatus? Status, int Page, int Limit) ValidateQuery(
//         GetTasksQueryDto query,
//         bool hasStatusParam)
//     {
//         TaskStatus? status = null;
//         if (hasStatusParam || query.Status is not null)
//         {
//             status = ValidateStatus(query.Status);
//         }

//         if (query.Page < 1)
//         {
//             throw new DomainException(
//                 StatusCodes.Status400BadRequest,
//                 ErrorCodes.ValidationError,
//                 "page 必須為大於或等於 1 的整數");
//         }

//         if (query.Limit is < 1 or > 100)
//         {
//             throw new DomainException(
//                 400,
//                 ErrorCodes.ValidationError,
//                 "limit 必須介於 1 到 100");
//         }

//         return (status, query.Page, query.Limit);
//     }

//     private static string ValidateTitle(string? title)
//     {
//         if (title is null)
//         {
//             throw new DomainException(
//                 StatusCodes.Status400BadRequest,
//                 ErrorCodes.ValidationError,
//                 "title 不可為空");
//         }

//         var trimmed = title.Trim();
//         if (trimmed.Length is < 1 or > 100)
//         {
//             throw new DomainException(
//                 StatusCodes.Status400BadRequest,
//                 ErrorCodes.ValidationError,
//                 "title 長度必須為 1 到 100 字元");
//         }

//         return trimmed;
//     }

//     private static TaskPriority ValidatePriority(string? priority)
//     {
//         if (string.IsNullOrEmpty(priority) ||
//             !Enum.TryParse<TaskPriority>(priority, ignoreCase: false, out var parsed) ||
//             !Enum.IsDefined(parsed))
//         {
//             throw new DomainException(
//                 StatusCodes.Status400BadRequest,
//                 ErrorCodes.ValidationError,
//                 "priority 必須為 HIGH、MEDIUM 或 LOW");
//         }

//         return parsed;
//     }

//     private static TaskStatus ValidateStatus(string? status)
//     {
//         if (string.IsNullOrEmpty(status) ||
//             !Enum.TryParse<TaskStatus>(status, ignoreCase: false, out var parsed) ||
//             !Enum.IsDefined(parsed))
//         {
//             throw new DomainException(
//                 StatusCodes.Status400BadRequest,
//                 ErrorCodes.ValidationError,
//                 "status 必須為 PENDING、IN_PROGRESS 或 COMPLETED");
//         }

//         return parsed;
//     }

//     private static int? ValidateEstimatedDuration(int? estimatedDuration)
//     {
//         if (estimatedDuration is <= 0)
//         {
//             throw new DomainException(
//                 StatusCodes.Status400BadRequest,
//                 ErrorCodes.ValidationError,
//                 "estimatedDuration 必須為大於 0 的整數或 null");
//         }

//         return estimatedDuration;
//     }
// }


using TimeManagement.Api.Common.Exceptions;
using TimeManagement.Api.Common.Responses;
using TimeManagement.Api.DTOs.Tasks;
using TimeManagement.Api.Entities.Tasks;
using TaskStatus = TimeManagement.Api.Entities.Tasks.TaskStatus;

namespace TimeManagement.Api.Validation.Tasks;

public static class TaskValidator
{
    public static Guid ParseTaskId(string id)
    {
        if (!Guid.TryParseExact(id, "D", out var taskId))
        {
            throw new DomainException(
                StatusCodes.Status400BadRequest,
                ErrorCodes.InvalidTaskId,
                "Task ID 格式錯誤");
        }

        return taskId;
    }

    public static (string Title, TaskPriority Priority, int? EstimatedDuration) ValidateCreate(
        CreateTaskRequestDto? request)
    {
        if (request is null)
        {
            throw new DomainException(
                StatusCodes.Status400BadRequest,
                ErrorCodes.ValidationError,
                "請求資料驗證失敗");
        }

        var title = ValidateTitle(request.Title);
        var priority = ValidatePriority(request.Priority);
        var estimatedDuration = ValidateEstimatedDuration(request.EstimatedDuration);

        return (title, priority, estimatedDuration);
    }

    public static (
        bool HasTitle, string? Title,
        bool HasPriority, TaskPriority? Priority,
        bool HasEstimatedDuration, int? EstimatedDuration,
        bool HasStatus, TaskStatus? Status) ValidateUpdate(UpdateTaskRequestDto? request)
    {
        if (request is null)
        {
            throw new DomainException(
                StatusCodes.Status400BadRequest,
                ErrorCodes.ValidationError,
                "請求資料驗證失敗");
        }

        if (!request.Title.HasValue &&
            !request.Priority.HasValue &&
            !request.EstimatedDuration.HasValue &&
            !request.Status.HasValue)
        {
            throw new DomainException(
                StatusCodes.Status400BadRequest,
                ErrorCodes.EmptyUpdate,
                "沒有提供任何更新欄位");
        }

        string? title = null;
        if (request.Title.HasValue)
        {
            title = ValidateTitle(request.Title.Value);
        }

        TaskPriority? priority = null;
        if (request.Priority.HasValue)
        {
            priority = ValidatePriority(request.Priority.Value);
        }

        int? estimatedDuration = null;
        if (request.EstimatedDuration.HasValue)
        {
            estimatedDuration = ValidateEstimatedDuration(request.EstimatedDuration.Value);
        }

        TaskStatus? status = null;
        if (request.Status.HasValue)
        {
            status = ValidateStatus(request.Status.Value);
        }

        return (
            request.Title.HasValue, title,
            request.Priority.HasValue, priority,
            request.EstimatedDuration.HasValue, estimatedDuration,
            request.Status.HasValue, status
        );
    }

    public static (TaskStatus? Status, int Page, int Limit) ValidateQuery(
        GetTasksQueryDto query,
        bool hasStatusParam)
    {
        TaskStatus? status = null;
        if (hasStatusParam || query.Status is not null)
        {
            status = ValidateStatus(query.Status);
        }

        if (query.Page < 1)
        {
            throw new DomainException(
                StatusCodes.Status400BadRequest,
                ErrorCodes.ValidationError,
                "page 必須為大於或等於 1 的整數");
        }

        if (query.Limit is < 1 or > 100)
        {
            throw new DomainException(
                400,
                ErrorCodes.ValidationError,
                "limit 必須介於 1 到 100");
        }

        return (status, query.Page, query.Limit);
    }

    private static string ValidateTitle(string? title)
    {
        if (title is null)
        {
            throw new DomainException(
                StatusCodes.Status400BadRequest,
                ErrorCodes.ValidationError,
                "title 不可為空");
        }

        var trimmed = title.Trim();
        if (trimmed.Length is < 1 or > 100)
        {
            throw new DomainException(
                StatusCodes.Status400BadRequest,
                ErrorCodes.ValidationError,
                "title 長度必須為 1 到 100 字元");
        }

        return trimmed;
    }

    private static TaskPriority ValidatePriority(string? priority)
    {
        if (!TryParseExactEnumName<TaskPriority>(priority, out var parsed))
        {
            throw new DomainException(
                StatusCodes.Status400BadRequest,
                ErrorCodes.ValidationError,
                "priority 必須為 HIGH、MEDIUM 或 LOW");
        }

        return parsed;
    }

    private static TaskStatus ValidateStatus(string? status)
    {
        if (!TryParseExactEnumName<TaskStatus>(status, out var parsed))
        {
            throw new DomainException(
                StatusCodes.Status400BadRequest,
                ErrorCodes.ValidationError,
                "status 必須為 PENDING、IN_PROGRESS 或 COMPLETED");
        }

        return parsed;
    }

    private static bool TryParseExactEnumName<TEnum>(string? value, out TEnum parsed)
        where TEnum : struct, Enum
    {
        if (string.IsNullOrEmpty(value) || !Enum.IsDefined(typeof(TEnum), value))
        {
            parsed = default;
            return false;
        }

        return Enum.TryParse(value, ignoreCase: false, out parsed);
    }

    private static int? ValidateEstimatedDuration(int? estimatedDuration)
    {
        if (estimatedDuration is <= 0)
        {
            throw new DomainException(
                StatusCodes.Status400BadRequest,
                ErrorCodes.ValidationError,
                "estimatedDuration 必須為大於 0 的整數或 null");
        }

        return estimatedDuration;
    }
}