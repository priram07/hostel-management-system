namespace HostelAPI.Helpers
{
    public class ServiceResult
    {
        public bool Success { get; private set; }

        public bool NotFound { get; private set; }

        public string? Error { get; private set; }

        public static ServiceResult Ok() => new() { Success = true };

        public static ServiceResult Fail(string error) => new() { Error = error };

        public static ServiceResult Missing(string error) => new() { NotFound = true, Error = error };
    }
}
