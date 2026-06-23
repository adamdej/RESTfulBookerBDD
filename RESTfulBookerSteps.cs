using NUnit.Framework;
using Reqnroll;
using RestSharp;
using Newtonsoft.Json;

namespace RESTfulBookerBDD
{
    [Binding]
    public class RESTfulBookerSteps
    {
        private RestClient client;
        private RestResponse response;
        private const string BaseUrl = "https://restful-booker.herokuapp.com";
        private static string? token;
        private static int bookingId;

        [Given("the RESTful Booker API is running")]
        public void GivenTheRESTfulBookerAPIIsRunning()
        {
            client = new RestClient(BaseUrl);
        }

        [Then("the health check should return status {int}")]
        public void ThenTheHealthCheckShouldReturnStatus(int statusCode)
        {
            var request = new RestRequest("/ping", Method.Get);
            response = client.Execute(request);
            Assert.That((int)response.StatusCode, Is.EqualTo(statusCode));
        }

        [When("I authenticate with username {string} and password {string}")]
        public void WhenIAuthenticateWithUsernameAndPassword(string username, string password)
        {
            var request = new RestRequest("/auth", Method.Post);
            request.AddJsonBody(new { username = username, password = password });
            response = client.Execute(request);
        }

        [Then("I should receive a valid authentication token status {int}")]
        public void ThenIShouldReceiveAValidAuthenticationTokenStatus(int statusCode)
        {
            Assert.That((int)response.StatusCode, Is.EqualTo(statusCode));
        }

        [Then("the response should contain a valid token")]
        public void ThenTheResponseShouldContainAValidToken()
        {
            var body = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(response.Content);
            token = body["token"];
            Assert.That(token, Is.Not.Null.And.Not.Empty);
        }

        [When("I create a new booking with the following details:")]
        public void WhenICreateANewBookingWithTheFollowingDetails(DataTable dataTable)
        {
            var bookingDetails = dataTable.Rows[0];
            var request = new RestRequest("/booking", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddJsonBody(new
            {
                firstname = bookingDetails["firstname"],
                lastname = bookingDetails["lastname"],
                totalprice = int.Parse(bookingDetails["totalprice"]),
                depositpaid = bool.Parse(bookingDetails["depositpaid"]),
                bookingdates = new
                {
                    checkin = bookingDetails["checkin"],
                    checkout = bookingDetails["checkout"]
                },
                additionalneeds = bookingDetails["additionalneeds"]
            });
            response = client.Execute(request);
        }

        [Then("the booking should be created successfully with status {int}")]
        public void ThenTheBookingShouldBeCreatedSuccessfullyWithStatus(int p0)
        {
            Assert.That((int)response.StatusCode, Is.EqualTo(p0));
        }

        [Then("the response should contain the booking ID and details")]
        public void ThenTheResponseShouldContainTheBookingIDAndDetails()
        {
            var body = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(response.Content);
            Assert.That(body["bookingid"], Is.Not.Null);
            bookingId = (int)body["bookingid"];
        }

        [When("I request the booking using the booking ID")]
        public void WhenIRequestTheBookingUsingTheBookingID()
        {
            var request = new RestRequest($"/booking/{bookingId}", Method.Get);
            request.AddHeader("Accept", "application/json");
            response = client.Execute(request);
        }

        [Then("the booking should be retrieved successfully with status {int}")]
        public void ThenTheBookingShouldBeRetrievedSuccessfullyWithStatus(int p0)
        {
            Assert.That((int)response.StatusCode, Is.EqualTo(p0));
        }

        [Then("the response should contain the correct booking details")]
        public void ThenTheResponseShouldContainTheCorrectBookingDetails()
        {
            var body = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(response.Content);
            Assert.That(body["firstname"].ToString(), Is.EqualTo("John"));
            Assert.That(body["lastname"].ToString(), Is.EqualTo("Doe"));
            Assert.That((int)body["totalprice"], Is.EqualTo(150));
            Assert.That((bool)body["depositpaid"], Is.EqualTo(true));
            Assert.That(body["bookingdates"]["checkin"].ToString(), Is.EqualTo("2024-06-01"));
            Assert.That(body["bookingdates"]["checkout"].ToString(), Is.EqualTo("2024-06-10"));
            Assert.That(body["additionalneeds"].ToString(), Is.EqualTo("Breakfast"));
        }


    }
}