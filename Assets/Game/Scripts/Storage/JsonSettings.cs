using System.Text.Json;

namespace StorageService
{
    public static class JsonSettings
    {
        public static readonly JsonSerializerOptions Options = new()
        {
            IncludeFields = true,
            PropertyNameCaseInsensitive = true,
        };
    }
}
