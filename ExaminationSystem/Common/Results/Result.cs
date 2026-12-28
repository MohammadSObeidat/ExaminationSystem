namespace ExaminationSystem.Common.Results
{
    public class Result
    {
        public bool IsSuccess { get; protected init; }
        public ErrorType Type { get; protected init; }
        public IDictionary<string, string[]>? Errors { get; protected init; }

        protected Result() { }

        public static Result Success()
        {
            return new Result
            {
                IsSuccess = true,
                Type = ErrorType.None,
            };
        }

        public static Result Failure(ErrorType type, IDictionary<string, string[]> errors)
        {
            return new Result
            {
                Type = type,
                Errors = errors
            };
        }
    }

    public sealed class Result<T> : Result
    {
        public T? Data { get; private init; }

        private Result() { }

        public static Result<T> Success(T data)
        {
            return new Result<T>
            {
                IsSuccess = true,
                Type = ErrorType.None,
                Data = data
            };
        }

        public static new Result<T> Failure(ErrorType type, IDictionary<string, string[]> errors)
        {
            return new Result<T>
            {
                Type = type,
                Errors = errors
            };
        }
    }
}
