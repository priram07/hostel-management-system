using Newtonsoft.Json.Linq;

namespace HostelWeb.Services
{
    // Asks Google if the "I'm not a robot" box was really ticked
    public class CaptchaService
    {
        private readonly HttpClient _httpClient;
        private readonly string _secretKey;
        private readonly bool _enabled;

        public CaptchaService(HttpClient httpClient, IConfiguration configuration)
        {
            this._httpClient = httpClient;
            this._secretKey = configuration["Recaptcha:SecretKey"] ?? "";
            this._enabled = configuration.GetValue("Recaptcha:Enabled", true);

            this._httpClient.Timeout = TimeSpan.FromSeconds(10);
        }

        public bool Verify(string? token)
        {
            // "Enabled": false in appsettings.json turns the check off, for example when there is no internet
            if (!this._enabled)
                return true;

            if (string.IsNullOrWhiteSpace(token))
                return false;

            var form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "secret", this._secretKey },
                { "response", token }
            });

            HttpResponseMessage response = this._httpClient.PostAsync("https://www.google.com/recaptcha/api/siteverify", form).Result;
            if (!response.IsSuccessStatusCode)
                return false;

            var body = response.Content.ReadAsStringAsync().Result;
            var json = JObject.Parse(body);

            return json["success"]?.Value<bool>() == true;
        }
    }
}
