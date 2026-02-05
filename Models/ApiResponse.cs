using System.Collections.Generic;

namespace EmployeeDirectory.Models
{
    /// <summary>
    /// Standardised API response wrapper for consistent JSON responses.
    /// Demonstrates best practices for REST API design.
    /// </summary>
    /// <typeparam name="T">The type of data being returned.</typeparam>
    public class ApiResponse<T>
    {
        /// <summary>
        /// Indicates whether the request was successful.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Human-readable message about the response.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// The response data payload.
        /// </summary>
        public T Data { get; set; }

        /// <summary>
        /// List of validation or error messages.
        /// </summary>
        public List<string> Errors { get; set; }

        /// <summary>
        /// Total count for paginated responses.
        /// </summary>
        public int? TotalCount { get; set; }

        /// <summary>
        /// Creates a successful response with data.
        /// </summary>
        public static ApiResponse<T> SuccessResponse(T data, string message = "Success")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                Errors = null
            };
        }

        /// <summary>
        /// Creates a successful response with data and total count.
        /// </summary>
        public static ApiResponse<T> SuccessResponse(T data, int totalCount, string message = "Success")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                TotalCount = totalCount,
                Errors = null
            };
        }

        /// <summary>
        /// Creates an error response.
        /// </summary>
        public static ApiResponse<T> ErrorResponse(string message, List<string> errors = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default(T),
                Errors = errors ?? new List<string>()
            };
        }
    }

    /// <summary>
    /// Non-generic API response for simple success/failure responses.
    /// </summary>
    public class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public List<string> Errors { get; set; }

        public static ApiResponse SuccessResponse(string message = "Success")
        {
            return new ApiResponse { Success = true, Message = message };
        }

        public static ApiResponse ErrorResponse(string message, List<string> errors = null)
        {
            return new ApiResponse { Success = false, Message = message, Errors = errors };
        }
    }
}
