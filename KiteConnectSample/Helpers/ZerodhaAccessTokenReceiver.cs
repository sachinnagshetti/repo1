using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace KiteConnectSample.Helpers
{
    public static class ZerodhaAccessTokenReceiver
    {
        public static async Task<string> GetAccessToken()
        {
            string url = "https://kite.zerodha.com/connect/login?v=3&api_key=29o5pweu4njksrqx";

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(url);

                // This will be the final response after redirects
                Console.WriteLine("Final Status Code: " + response.StatusCode);
                Console.WriteLine("Final URL: " + response.RequestMessage.RequestUri);

                string body = await response.Content.ReadAsStringAsync();
                Console.WriteLine("Body: " + body);
            }
            return "";
        }

        //public static async Task<string> GetAccessToken()
        //{
        //    string apiKey = "29o5pweu4njksrqx";
        //    string loginUrl = $"https://kite.trade/connect/login?api_key={apiKey}&v=3";

        //    string requestToken = string.Empty;

        //    var handler = new HttpClientHandler
        //    {
        //        AllowAutoRedirect = false, // We want to handle redirects manually
        //        UseCookies = true,
        //        CookieContainer = new CookieContainer()
        //    };

        //    using var client = new HttpClient(handler);
        //    string currentUrl = loginUrl;

        //    Console.WriteLine("Following Zerodha redirects to capture request_token...");

        //    while (true)
        //    {
        //        var response = await client.GetAsync(currentUrl);

        //        if (response.StatusCode == HttpStatusCode.Found || response.StatusCode == HttpStatusCode.SeeOther)
        //        {
        //            var redirectUrl = response.Headers.Location?.ToString();

        //            if (string.IsNullOrEmpty(redirectUrl))
        //            {
        //                Console.WriteLine("Redirect URL not found.");
        //                break;
        //            }

        //            Console.WriteLine($"→ Redirected to: {redirectUrl}");

        //            if (redirectUrl.Contains("request_token="))
        //            {
        //                var query = HttpUtility.ParseQueryString(new Uri(redirectUrl).Query);
        //                requestToken = query["request_token"];
        //                Console.WriteLine($"\n✅ Found request_token: {requestToken}");
        //                break;
        //            }

        //            currentUrl = redirectUrl.StartsWith("http") ? redirectUrl : $"https://kite.trade{redirectUrl}";
        //        }
        //        else
        //        {
        //            Console.WriteLine("No more redirects.");
        //            Console.WriteLine($"Final status code: {response.StatusCode}");
        //            break;
        //        }
        //    }
        //    return requestToken;
        //}
    }
}
