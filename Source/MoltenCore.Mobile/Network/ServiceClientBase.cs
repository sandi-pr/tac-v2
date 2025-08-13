using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Mobile;
using MoltenCore.Data.DTO.Mobile.UI;
using MoltenCore.Mobile.Session;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;

namespace MoltenCore.Mobile.Network
{
    public class ServiceClientBase
    {
        public ServiceClientBase(string baseUrl)
        {
            BaseUrl = baseUrl ?? MobileSession.ApiUrl;
        }

        public string BaseUrl { get; set; }

        public Dictionary<string, string> DefaultHeaders { get; set; } = new Dictionary<string, string>();

        static bool creating = false;
        private async Task<HttpClient> NewClient(ServiceCallRequest request)
        {
            while(creating)
            {
                await Task.Delay(1);
            }

            if(!creating)
            {
                creating = true;

                try
                {
                    var handler = new HttpClientHandler()
                    {
                        ServerCertificateCustomValidationCallback = (message, cert, chain, policy) => {

                            return true;
                        }
                    };

                    var client = new HttpClient(handler);
                    client.Timeout = new TimeSpan(0, 0, 60);
                    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("User-Agent", MobileSession.Current?.Settings?.UserAgent ?? "MoltenCore Mobile App");
                    foreach (var h in DefaultHeaders.ToList())
                    {
                        client.DefaultRequestHeaders.Add(h.Key, h.Value);
                    }

                    foreach (var h in request.Headers.ToList())
                    {
                        client.DefaultRequestHeaders.Add(h.Key, h.Value);
                    }

                    if (MobileSession.Current.IsLoggedIn)
                    {
                        client.DefaultRequestHeaders.Add("Authorization", "Bearer " + MobileSession.Current.Token.Token);
                    }

                    try
                    {
                        client.DefaultRequestHeaders.Add("DeviceId", MobileSession.Current.DeviceId);
                    }
                    catch (Exception e)
                    {

                    }
                    creating = false;
                    return client;
                }
                catch { }
                creating = false;
            }
            return null; 
            
        }
        public async Task<ServiceCallResponse<T>> Get<T>(string endpoint, Dictionary<string, object> args = null)
        {
            return await MakeRequestAsync<T>(endpoint, HttpMethod.Get, args, null);
        }
        public async Task<ServiceCallResponse<T>> Post<T>(string endpoint, object body, Dictionary<string, object> args)
        {
            return await MakeRequestAsync<T>(endpoint, HttpMethod.Post, args, body);
        }
        public async Task<ServiceCallResponse<T>> MakeRequestAsync<T>(string endpoint, HttpMethod method, Dictionary<string,object> args, object body)
        {
            return await MakeRequestAsync<T>(new ServiceCallRequest(endpoint, method, body) { Parameters = args ?? new Dictionary<string, object>() });
        }
        public async Task<ServiceCallResponse<T>> MakeRequestAsync<T>(ServiceCallRequest request, bool isRety = false)
        {
            ServiceCallResponse<T> ret = null;
            var client = await NewClient(request);
            if (request.Method == HttpMethod.Get) { ret = await GetAsync<T>(request, client); }
            if (request.Method == HttpMethod.Post) { ret = await PostAsync<T>(request, client); }
            if (request.Method == HttpMethod.Put) { ret = await PutAsync<T>(request, client); }
            if (request.Method == HttpMethod.Delete) { ret = await DeleteAsync<T>(request, client); }

            if(ret.Status == HttpStatusCode.Unauthorized && isRety == false && !request.Url.ToLower().Contains("/token"))
            {
                var loggedIn = await MobileSession.Current.AttemptToReAuthenticate();
                if(loggedIn)
                {
                    return await MakeRequestAsync<T>(request, true);
                }
                else
                {
                    await MobileSession.Current.AttemptToReAuthenticate();
                }
            }
            return ret;
        }

        private async Task<ServiceCallResponse<T>> DeleteAsync<T>(ServiceCallRequest request, HttpClient client)
        {
            var url = GenerateRequestUrl(request);
            string raw = null;
            HttpStatusCode status = HttpStatusCode.InternalServerError;
            try
            {
                MobileSession.Current.Log("Making Web Request (DELETE) Url:" + url);
                var response = await client.DeleteAsync(url);
                ProcessHeaders(response.Headers);
                raw = await response.Content.ReadAsStringAsync();
                status = response.StatusCode;
                MobileSession.Current.Log("Recieved Response (DELETE) Url:" + url + " Code:" + status.ToString() + " (" + ((int)status).ToString() + ") Data:" + raw);
                var ret = new ServiceCallResponse<T>(request, url, raw, status);
                var data = Deserialize<T>(raw);
                ret.Data = data.Result;
                ret.Error = data.Error;
                return ret;
            }
            catch (Exception e)
            {
                MobileSession.Current.Log("Web Request Crashed (DELETE) Url:" + url + " Data:" + (raw ?? "NO DATA") + " Error:" + e.Message + " Trace:" + e.StackTrace + " Source:" + (e.Source ??"NO DATA"));
                return new ServiceCallResponse<T>(request, url, raw, status) { Error = e };
            };
        }

        private async Task<ServiceCallResponse<T>> GetAsync<T>(ServiceCallRequest request, HttpClient client)
        {
            var url = GenerateRequestUrl(request);
            string raw = null;
            HttpStatusCode status = HttpStatusCode.InternalServerError;
            try
            {
                MobileSession.Current.Log("Making Web Request (GET) Url:" + url);
                var response = await client.GetAsync(url);
                ProcessHeaders(response.Headers);
                raw = await response.Content.ReadAsStringAsync();
                status = response.StatusCode;
                MobileSession.Current.Log("Recieved Response (GET) Url:" + url + " Code:" + status.ToString() + " (" + ((int)status).ToString() + ") Data:" + raw);
                var ret = new ServiceCallResponse<T>(request, url, raw, status);   
                
                var data = Deserialize<T>(raw);
                ret.Data = data.Result;
                ret.Error = data.Error;
                return ret;
            }
            catch (Exception e)
            {
                MobileSession.Current.Log("Web Request Crashed (GET) Url:" + url + " Data:" + (raw ?? "NO DATA") + " Error:" + e.Message + " Trace:" + e.StackTrace + " Source:" + (e.Source ?? "NO DATA"));
                return new ServiceCallResponse<T>(request, url, raw, status) { Error = e };
            };
        }

        private class DeserializeResult<T>
        {
            public T Result { get; set; }
            public Exception Error { get; set; }
        }

        private DeserializeResult<T> Deserialize<T>(string json)
        {
            try
            {
                return new DeserializeResult<T>() { Result = JsonConvert.DeserializeObject<T>(json) };
            }
            catch(Exception e)
            {
                return new DeserializeResult<T>() { Result = default(T), Error = e };
            }
            //MobileUIConverter
        }

        private async Task<ServiceCallResponse<T>> PostAsync<T>(ServiceCallRequest request, HttpClient client)
        {
            var url = GenerateRequestUrl(request);
            string raw = null;
            HttpStatusCode status = HttpStatusCode.InternalServerError;
            try
            {
                MobileSession.Current.Log("Making Web Request (POST) Url:" + url);
                StringContent httpRequest;
                if (request.Body == null)
                {
                    httpRequest = new StringContent("{}");
                }
                else
                {
                    JsonSerializerSettings microsoftDateFormatSettings = new JsonSerializerSettings
                    {
                        DateFormatHandling = DateFormatHandling.MicrosoftDateFormat
                    };
                    var content = JsonConvert.SerializeObject(request.Body, Formatting.Indented, microsoftDateFormatSettings);
                    MobileSession.Current.Log("Request Body (POST) Url:" + url + " Json:" + content);
                    httpRequest = new StringContent(content);
                }

                httpRequest.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
                var response = await client.PostAsync(url, httpRequest);
                ProcessHeaders(response.Headers);
                raw = await response.Content.ReadAsStringAsync();
                status = response.StatusCode;
                MobileSession.Current.Log("Recieved Response (POST) Url:" + url + " Code:" + status.ToString() + " (" + ((int)status).ToString() + ") Data:" + raw);
                var ret = new ServiceCallResponse<T>(request, url, raw, status);
                var data = Deserialize<T>(raw);
                ret.Data = data.Result;
                ret.Error = data.Error;
                return ret;
            }
            catch (Exception e)
            {
                MobileSession.Current.Log("Web Request Crashed (POST) Url:" + url + " Data:" + (raw ?? "NO DATA") + " Error:" + e.Message + " Trace:" + e.StackTrace + " Source:" + (e.Source ?? "NO DATA"));
                return new ServiceCallResponse<T>(request, url, raw, status) { Error = e };
            };
        }

        private async Task<ServiceCallResponse<T>> PutAsync<T>(ServiceCallRequest request, HttpClient client)
        {
            var url = GenerateRequestUrl(request);
            string raw = null;
            HttpStatusCode status = HttpStatusCode.InternalServerError;
            try
            {
                MobileSession.Current.Log("Making Web Request (PUT) Url:" + url);
                StringContent httpRequest;
                if (request.Body == null)
                {
                    httpRequest = new StringContent("{}");
                }
                else
                {
                    JsonSerializerSettings microsoftDateFormatSettings = new JsonSerializerSettings
                    {
                        DateFormatHandling = DateFormatHandling.MicrosoftDateFormat
                    };
                    var content = JsonConvert.SerializeObject(request.Body, Formatting.Indented, microsoftDateFormatSettings);
                    MobileSession.Current.Log("Request Body (PUT) Url:" + url + " Json:" + content);
                    httpRequest = new StringContent(content);
                }

                httpRequest.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
                var response = await client.PutAsync(url, httpRequest);
                ProcessHeaders(response.Headers);
                raw = await response.Content.ReadAsStringAsync();
                status = response.StatusCode;
                MobileSession.Current.Log("Recieved Response (PUT) Url:" + url + " Code:" + status.ToString() + " (" + ((int)status).ToString() + ") Data:" + raw);
                var ret = new ServiceCallResponse<T>(request, url, raw, status);
                var data = Deserialize<T>(raw);
                ret.Data = data.Result;
                ret.Error = data.Error;
                return ret;
            }
            catch (Exception e)
            {
                MobileSession.Current.Log("Web Request Crashed (PUT) Url:" + url + " Data:" + (raw ?? "NO DATA") + " Error:" + e.Message + " Trace:" + e.StackTrace + " Source:" + (e.Source ?? "NO DATA"));
                return new ServiceCallResponse<T>(request, url, raw, status) { Error = e };
            };
        }

        private void ProcessHeaders(HttpResponseHeaders headers)
        {
            Task.Run(delegate { 
                if (headers.Contains("ip"))
                {
                    MobileSession.Current.Ip = headers.GetValues("ip").First();
                    MobileSession.Current.Save();
                }            
            });
        }


        private string GenerateRequestUrl(ServiceCallRequest request)
        {
            MobileSession.Current.Log("Generating Request Url: " + request.Url);
            var result = BaseUrl + request.Url;
            if (request.Parameters != null && request.Parameters.Keys.Count > 0)
            {
                result += "?";
                foreach (var a in request.Parameters.ToList())
                {
                    var val = a.Value;
                    if (val == null) { val = ""; }
                    result += a.Key + "=" + Uri.EscapeDataString(val?.ToString() ?? "") + "&";
                }
            }
            if (result.EndsWith("&"))
            {
                result = result.Substring(0, result.Length - 1);
            }
            return result;
        }

        public class ServiceCallResponse<T>
        {
            public ServiceCallResponse(ServiceCallRequest request, string url, string raw, HttpStatusCode status) { Request = request; Url = url; Raw = raw; Status = status; }
            public string Raw { get; set; }
            public Exception Error { get; set; }
            public HttpStatusCode Status { get; set; }
            public T Data { get; set; }
            public string Url { get; set; }
            public ApiErrors ApiErrors()
            {
                if (Raw == null) { return null; }
                return JsonConvert.DeserializeObject<ApiErrors>(Raw);
            }
            public ServiceCallRequest Request { get; set; }
            public bool Success => Error == null && Status == Request.ExpectedStatus;
        }

        public class ServiceCallRequest
        {
            public ServiceCallRequest(string url, HttpMethod method, object body)
            {
                Url = url;
                Method = method;
                Body = body;
            }
            public string Url { get; set; }
            public HttpMethod Method { get; set; }
            public HttpStatusCode ExpectedStatus { get; set; } = HttpStatusCode.OK;
            public object Body { get; set; }
            public Dictionary<string, object> Parameters { get; set; } = new Dictionary<string, object>();
            public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
        }
    }
}