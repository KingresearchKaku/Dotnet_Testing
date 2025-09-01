using System.ComponentModel.DataAnnotations;

namespace StockMarket2026.Models.CommonResponseModel
{
    public class CommonResponseModel<T>
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }


        public CommonResponseModel(int statusCode, string message, T data = default)
        {
            StatusCode = statusCode;
            Message = message;
            Data = data;
        }

        // Factory methods for common responses
        public static CommonResponseModel<T> Success(string message, T data = default)
            => new(200, message, data);

        public static CommonResponseModel<T> Created(string message, T data = default)
            => new(201, message, data);

        public static CommonResponseModel<T> BadRequestBody(string message)
            => new(400, message);

        public static CommonResponseModel<T> Unauthorized(string message)
            => new(401, message);

        public static CommonResponseModel<T> Forbidden(string message)
            => new(403, message);

        public static CommonResponseModel<T> NotFound(string message)
            => new(404, message);

        public static CommonResponseModel<T> Conflict(string message)
            => new(409, message);

        public static CommonResponseModel<T> TooManyRequests(string message)
            => new(429, message);

        public static CommonResponseModel<T> InternalServerError(string message)
            => new(500, message);
    }





}
