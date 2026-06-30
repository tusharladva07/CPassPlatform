namespace TenantPaaSSystem.Application.Common
{
    public class OperationResult
    {
        public bool Success { get; set; }
        public int Status { get; set; }
        public string Message { get; set; }

        public static OperationResult SuccessResult(string message = null)
            => new OperationResult
            {
                Success = true,
                Status = 200,
                Message = message
            };

        public static OperationResult Fail(int status, string message)
            => new OperationResult
            {
                Success = false,
                Status = status,
                Message = message
            };
    }

    public class OperationResult<T>
    {
        public bool Success { get; set; }
        public int Status { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        public static OperationResult<T> SuccessResult(T data, string message = null)
            => new OperationResult<T>
            {
                Success = true,
                Status = 200,
                Message = message,
                Data = data
            };

        public static OperationResult<T> Fail(int status, string message)
            => new OperationResult<T>
            {
                Success = false,
                Status = status,
                Message = message,
                Data = default
            };
    }
}