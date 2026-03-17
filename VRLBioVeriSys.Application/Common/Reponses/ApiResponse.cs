using VRLBioVeriSys.Application.Contract.Enums;
using System.Text.Json.Serialization;
using VRLBioVeriSys.Application.Contract.Localization;

namespace VRLBioVeriSys.Application.Contract.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Message { get; set; }
    public T Payload { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ApiError? Error { get; set; }

    // Convenience static factory methods:
    public static ApiResponse<T> Ok(T data, string? message = "Success")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Payload = data,
            Message = L.Get(key: message, data?.ToString() ?? string.Empty)
        };
    }

    public static ApiResponse<T> Fail(ApiError? error = null, string? message = "Validation failed")
    {
        var localizeMsg = L.Get(key: error.Code, error.Message?.ToString() ?? string.Empty);
        error.Code = error.Code;
        error.Message = localizeMsg;
        return new ApiResponse<T> { Success = false, Message = message, Error = error };
    }

}

public class ApiError
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string Code { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string Entity { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Message { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<object>? Details { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TraceId { get; set; }

}