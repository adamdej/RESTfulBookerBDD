using RestSharp;
using RESTfulBookerBDD.Config;
using RESTfulBookerBDD.Models;
using NUnit.Framework;
using RESTfulBookerBDD.Support;

namespace RESTfulBookerBDD.Api
{
    public sealed class BookerApiClient// This class is responsible for interacting with the RESTful Booker API.
                                       // It provides methods to perform various API operations such as pinging the server, authenticating,
                                       // creating bookings, retrieving bookings, updating bookings, and deleting bookings.
                                       // Each method constructs the appropriate HTTP request, sends it to the API,
                                       // and processes the response.
    {
        private readonly RestClient _client = new(TestSettings.Load().BaseUrl);

        private RestResponse Execute(RestRequest request)
        {
            Log.Instance.Information("{Method} {Resource}",
                request.Method, request.Resource);
            var response = _client.Execute(request);
            Log.Instance.Information("Status {Status} Body {Body}",
                (int)response.StatusCode, response.Content);
            return response;
        }

        public RestResponse Ping()
        {
            return Execute(new RestRequest("/ping", Method.Get));
        }

        public AuthResponse Authenticate()
        {
            var request = new RestRequest("/auth", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddJsonBody(new AuthRequest("admin", "password123"));
            var response = Execute(request);
            Assert.That((int)response.StatusCode, Is.EqualTo(200));
            var body = Newtonsoft.Json.JsonConvert.DeserializeObject<AuthResponse>(response.Content!);
            return body!;
        }

        public CreateBookingResponse Create(Booking booking)
        {
            var request = new RestRequest("/booking", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddJsonBody(booking);
            var response = Execute(request);
            Assert.That((int)response.StatusCode, Is.EqualTo(200));
            var body = Newtonsoft.Json.JsonConvert.DeserializeObject<CreateBookingResponse>(response.Content!);
            return body!;
        }

        public RestResponse Get(int id)
        {
            var request = new RestRequest($"/booking/{id}", Method.Get);
            request.AddHeader("Accept", "application/json");
            return Execute(request);
        }

        public Booking GetBooking(int id)
        {
            var response = Get(id);
            Assert.That((int)response.StatusCode, Is.EqualTo(200));
            var body = Newtonsoft.Json.JsonConvert.DeserializeObject<Booking>(response.Content!);
            return body!;
        }

        public Booking Replace(int id, string token, Booking booking)
        {
            var request = new RestRequest($"/booking/{id}", Method.Put);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Cookie", $"token={token}");
            request.AddJsonBody(booking);
            var response = Execute(request);
            Assert.That((int)response.StatusCode, Is.EqualTo(200));
            var body = Newtonsoft.Json.JsonConvert.DeserializeObject<Booking>(response.Content!);
            return body!;
        }

        public Booking Patch(int id, string token, object body)
        {
            var request = new RestRequest($"/booking/{id}", Method.Patch);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Cookie", $"token={token}");
            request.AddJsonBody(body);
            var response = Execute(request);
            Assert.That((int)response.StatusCode, Is.EqualTo(200));
            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<Booking>(response.Content!);
            return result!;
        }

        public RestResponse Delete(int id, string token)
        {
            var request = new RestRequest($"/booking/{id}", Method.Delete);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Cookie", $"token={token}");
            return Execute(request);
        }

        public RestResponse ReplaceWithoutToken(int id, Booking booking)
        {
            var request = new RestRequest($"/booking/{id}", Method.Put);
            request.AddHeader("Content-Type", "application/json");
            request.AddJsonBody(booking);
            return Execute(request);
        }
    }
}