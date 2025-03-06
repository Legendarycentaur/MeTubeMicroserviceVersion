// using MeTube.Entity.DTOs;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MeTube.Web.Services.IServices;

namespace MeTube.Web.Services
{
    public class RestService : IRestService
    {
        private HttpClient _httpClient;
        private readonly string _baseUrl;

        public RestService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClient = httpClientFactory.CreateClient("API");
            _baseUrl = configuration["BlobStorage:BaseUrl"] ?? "http://127.0.0.1:10000/devstoreaccount1"; // 🔥 Hämtar från appsettings.json
        }

        public async Task<Stream> GetStreamAsync(string url){
            Console.WriteLine("RestService Started");
            Console.WriteLine(url);
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStreamAsync();
        }
        /// <summary>
        /// Does a Get command to a specific url and returns the data as a specific type T 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="url"></param>
        /// <returns>A Serialized object or throws Exeption</returns>
        /// <exception cref="InvalidOperationException"></exception>
        public async Task<T> GetAsync<T>(string url)
        {
            var response = await _httpClient.GetAsync(url);
            //response.EnsureSuccessStatusCode();
            if (response.IsSuccessStatusCode)
            {
                if (typeof(T) == typeof(HttpResponseMessage))
                {
                    return (T)(object)response;
                }
                var json = await response.Content.ReadAsStringAsync();
                try
                {
                    var options = new JsonSerializerOptions()
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    return JsonSerializer.Deserialize<T>(json, options);
                }
                catch (JsonException ex)
                {
                    throw new InvalidOperationException($"Error deserializing response: {ex.Message}");
                }
            }
            return default;
        }
        /// <summary>
        /// Used to do a post command to a specific url with a specific data
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="url"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task<HttpResponseMessage> PostAsync<T>(string url, T data)
        {
            var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            return response;
        }

        /// <summary>
        /// Used to do a post command to a specific url with a MultipartContent usialy or some kind of httpContent
        /// </summary>
        /// <param name="url"></param>
        /// <param name="content">Some kind of HttpContent>
        /// <returns>Task</returns>
        public async Task PostMultiPart(string url, HttpContent content)
        {
            var response = await _httpClient.PostAsync(url, content);
            try
            {
                response.EnsureSuccessStatusCode();
            }
            catch { }
        }


        /// <summary>
        /// Used to do a put command to a specific url with a specific data
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="url"></param>
        /// <param name="data"></param>
        /// <returns>HttpResponseMessage</returns>
        public async Task<HttpResponseMessage> PutAsync<T>(string url, T data)

        {
            var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(url, content);
            return response;
        }

        public async Task DeleteAsync(string url)
        {
            var response = await _httpClient.DeleteAsync(url);
            try
            {
                response.EnsureSuccessStatusCode();
            }
            catch { }

        }
        /// <summary>
        /// Used to add tokenbased authentication to the httpclient
        /// </summary>
        /// <param name="Token"> Type String</param>
        /// <returns>Task</returns>
        public async Task AddAuthentication(string Token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);
        }
        /// <summary>
        /// Used to create the image url that wil be used for getting the image from the blob storage
        /// </summary>
        /// <param name="imagePath"></param>
        /// <returns></returns>
        public string GetImageUrl(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath))
            {
                return string.Empty;
            }


            return $"{_baseUrl}/imageblobs/{imagePath}";
        }
        /// <summary>
        /// Used to update the metadata of a video
        /// </summary>
        /// <param name="videoId">int</param>
        /// <param name="updateDto">UpdateVideoDTO</param>
        /// <returns>Bool</returns>
        // public async Task<bool> UpdateVideoMetadata(int videoId, UpdateVideoDTO updateDto)
        // {
        //     var response = await _httpClient.PutAsJsonAsync($"video/update/{videoId}", updateDto);
        //     return response.IsSuccessStatusCode;
        // }

    }
}
