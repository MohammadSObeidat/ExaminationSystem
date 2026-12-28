namespace ExaminationSystem.Common.Results
{
    public class EndpointResponse
    {
        public int StatusCode { get; protected init; }
        public bool IsSuccess { get; protected init; }
        public IDictionary<string, string[]>? Errors { get; protected init; }

        protected EndpointResponse() { }

        public static EndpointResponse Success(int statusCode = 200)
        {
            return new EndpointResponse { 
                StatusCode = statusCode, 
                IsSuccess = true 
            };
        }

        public static EndpointResponse Failure(int statusCode, IDictionary<string, string[]> errors)
        {
            return new EndpointResponse
            {
                StatusCode = statusCode,
                Errors = errors,
            };
        }

        public static EndpointResponse From(Result result, int successCode = 200)
        {
            return result.IsSuccess
                ? Success(successCode)
                : Failure(GetStatusCode(result.Type), result.Errors!);
        }

        public static EndpointResponse<T> From<T>(Result<T> result, int successCode = 200)
        {
            return result.IsSuccess
                ? EndpointResponse<T>.Success(successCode, result.Data!)
                : EndpointResponse<T>.Failure(GetStatusCode(result.Type), result.Errors!);
        }

        private static int GetStatusCode(ErrorType type) => type switch
        {
            ErrorType.Validation => 400,
            ErrorType.Unauthorized => 401,
            ErrorType.Forbidden => 403,
            ErrorType.NotFound => 404,
            ErrorType.Conflict => 409,
            _ => 500
        };
    }

    public class EndpointResponse<T> : EndpointResponse
    {
        public T? Data { get; private init; }

        private EndpointResponse() { }

        public static EndpointResponse<T> Success(int statusCode, T data)
        {
            return new EndpointResponse<T>
            {
                StatusCode = statusCode,
                IsSuccess = true,
                Data = data
            };
        }

        public static new EndpointResponse<T> Failure(int statusCode, IDictionary<string, string[]> errors)
        {
            return new EndpointResponse<T>
            {
                StatusCode = statusCode,
                Errors = errors,
            };
        }
    }
}
