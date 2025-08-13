using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Utility
{
    public class PayPal
    {
        public enum Environment
        {
            Sandbox,
            Live
        }
        class PayPalAccessToken
        {
            public string scope { get; set; }
            public string access_token { get; set; }
            public string token_type { get; set; }
            public string app_id { get; set; }
            public int expires_in { get; set; }
            public string nonce { get; set; }
        }
        private static HttpClient GetPaypalHttpClient(Environment env)
        {
            string sandbox = "https://api.sandbox.paypal.com";
            if (env != Environment.Sandbox)
            {
                sandbox = "https://api.paypal.com";
            }

            var http = new HttpClient
            {
                BaseAddress = new Uri(sandbox),
                Timeout = TimeSpan.FromSeconds(30),
            };

            return http;
        }
        private static async Task<PayPalAccessToken> GetPayPalAccessTokenAsync(Environment env, string clientId, string secret, HttpClient http)
        {
            byte[] bytes = Encoding.GetEncoding("iso-8859-1").GetBytes($"{clientId}:{secret}");

            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/v1/oauth2/token");
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(bytes));

            var form = new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials"
            };

            request.Content = new FormUrlEncodedContent(form);

            HttpResponseMessage response = await http.SendAsync(request);

            string content = await response.Content.ReadAsStringAsync();
            PayPalAccessToken accessToken = JsonConvert.DeserializeObject<PayPalAccessToken>(content);
            return accessToken;
        }
        public static async Task<OrderDetails> GetOrder(Environment env, string clientid, string clientsecret, string orderid)
        {
            try
            {
                var http = GetPaypalHttpClient(env);
                var accessToken = await GetPayPalAccessTokenAsync(env, clientid, clientsecret, http);

                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/v2/checkout/orders/" + orderid);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken.access_token);
                HttpResponseMessage response = await http.SendAsync(request);

                string content = await response.Content.ReadAsStringAsync();
                var paypalPaymentCreated = JsonConvert.DeserializeObject<OrderDetails>(content);
                return paypalPaymentCreated;
            }
            catch (Exception e)
            {
                return null;
            }
        }



        public class OrderDetails
        {
            public string id { get; set; }
            public string intent { get; set; }
            public string status { get; set; }
            public Purchase_Units[] purchase_units { get; set; }
            public Payer payer { get; set; }
            public DateTime create_time { get; set; }
            public DateTime update_time { get; set; }
            public Link1[] links { get; set; }


            public class Payer
            {
                public Name name { get; set; }
                public string email_address { get; set; }
                public string payer_id { get; set; }
                public Address address { get; set; }
            }

            public class Name
            {
                public string given_name { get; set; }
                public string surname { get; set; }
            }

            public class Address
            {
                public string country_code { get; set; }
            }

            public class Purchase_Units
            {
                public string reference_id { get; set; }
                public Amount amount { get; set; }
                public Payee payee { get; set; }
                public string description { get; set; }
                public string custom_id { get; set; }
                public Item[] items { get; set; }
                public Shipping1 shipping { get; set; }
                public Payments payments { get; set; }
            }

            public class Amount
            {
                public string currency_code { get; set; }
                public string value { get; set; }
                public Breakdown breakdown { get; set; }
            }

            public class Breakdown
            {
                public Item_Total item_total { get; set; }
                public Shipping shipping { get; set; }
                public Tax_Total tax_total { get; set; }
            }

            public class Item_Total
            {
                public string currency_code { get; set; }
                public string value { get; set; }
            }

            public class Shipping
            {
                public string currency_code { get; set; }
                public string value { get; set; }
            }

            public class Tax_Total
            {
                public string currency_code { get; set; }
                public string value { get; set; }
            }

            public class Payee
            {
                public string email_address { get; set; }
                public string merchant_id { get; set; }
            }

            public class Shipping1
            {
                public Name1 name { get; set; }
                public Address1 address { get; set; }
            }

            public class Name1
            {
                public string full_name { get; set; }
            }

            public class Address1
            {
                public string address_line_1 { get; set; }
                public string admin_area_2 { get; set; }
                public string admin_area_1 { get; set; }
                public string postal_code { get; set; }
                public string country_code { get; set; }
            }

            public class Payments
            {
                public Capture[] captures { get; set; }
            }

            public class Capture
            {
                public string id { get; set; }
                public string status { get; set; }
                public Amount1 amount { get; set; }
                public bool final_capture { get; set; }
                public Seller_Protection seller_protection { get; set; }
                public Seller_Receivable_Breakdown seller_receivable_breakdown { get; set; }
                public string custom_id { get; set; }
                public Link[] links { get; set; }
                public DateTime create_time { get; set; }
                public DateTime update_time { get; set; }
            }

            public class Amount1
            {
                public string currency_code { get; set; }
                public string value { get; set; }
            }

            public class Seller_Protection
            {
                public string status { get; set; }
                public string[] dispute_categories { get; set; }
            }

            public class Seller_Receivable_Breakdown
            {
                public Gross_Amount gross_amount { get; set; }
                public Paypal_Fee paypal_fee { get; set; }
                public Net_Amount net_amount { get; set; }
            }

            public class Gross_Amount
            {
                public string currency_code { get; set; }
                public string value { get; set; }
            }

            public class Paypal_Fee
            {
                public string currency_code { get; set; }
                public string value { get; set; }
            }

            public class Net_Amount
            {
                public string currency_code { get; set; }
                public string value { get; set; }
            }

            public class Link
            {
                public string href { get; set; }
                public string rel { get; set; }
                public string method { get; set; }
            }

            public class Item
            {
                public string name { get; set; }
                public Unit_Amount unit_amount { get; set; }
                public Tax tax { get; set; }
                public string quantity { get; set; }
                public string sku { get; set; }
                public string category { get; set; }
            }

            public class Unit_Amount
            {
                public string currency_code { get; set; }
                public string value { get; set; }
            }

            public class Tax
            {
                public string currency_code { get; set; }
                public string value { get; set; }
            }

            public class Link1
            {
                public string href { get; set; }
                public string rel { get; set; }
                public string method { get; set; }
            }
        }

    }
}
