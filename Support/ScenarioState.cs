using RestSharp;

namespace RESTfulBookerBDD.Support
{
    public class ScenarioState
    {
        public string? Token { get; set; }
        public int BookingId { get; set; }
        public RestResponse? LastResponse { get; set; }
    }
}