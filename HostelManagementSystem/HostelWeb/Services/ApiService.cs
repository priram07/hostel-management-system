using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace HostelWeb.Services
{
    public class ApiResult
    {
        public bool Success { get; set; }
        public string Error { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public T? As<T>() => JsonConvert.DeserializeObject<T>(Content);
    }

    // Small helper so controllers do not repeat the HttpClient code
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService(HttpClient httpClient, IConfiguration configuration)
        {
            this._httpClient = httpClient;
            this._httpClient.BaseAddress = new Uri(configuration["ApiBaseUrl"] ?? "http://localhost:5071/api/");
        }

        public T? Get<T>(string url)
        {
            HttpResponseMessage response = this._httpClient.GetAsync(url).Result;
            if (!response.IsSuccessStatusCode)
                return default;

            var data = response.Content.ReadAsStringAsync().Result;
            return JsonConvert.DeserializeObject<T>(data);
        }

        public ApiResult Post(string url, object body)
        {
            return ToResult(this._httpClient.PostAsync(url, ToContent(body)).Result);
        }

        public ApiResult Put(string url, object body)
        {
            return ToResult(this._httpClient.PutAsync(url, ToContent(body)).Result);
        }

        public ApiResult Delete(string url)
        {
            return ToResult(this._httpClient.DeleteAsync(url).Result);
        }

        private static StringContent ToContent(object body)
        {
            return new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
        }

        private static ApiResult ToResult(HttpResponseMessage response)
        {
            var content = response.Content.ReadAsStringAsync().Result;
            var result = new ApiResult { Success = response.IsSuccessStatusCode, Content = content };

            if (!result.Success)
                result.Error = ReadError(content);

            return result;
        }

        // API errors are plain text, or a validation JSON with an "errors" list
        private static string ReadError(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return "The request failed.";

            if (content.TrimStart().StartsWith("{"))
            {
                try
                {
                    var json = JObject.Parse(content);
                    if (json["errors"] is JObject errors)
                    {
                        var messages = errors.Properties().SelectMany(p => p.Value.Select(v => v.ToString()));
                        return string.Join(" ", messages);
                    }
                    return json["title"]?.ToString() ?? "The request failed.";
                }
                catch (Exception) { return "The request failed."; }
            }

            return content.Trim('"');
        }
    }
}
