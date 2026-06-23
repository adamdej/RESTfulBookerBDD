using NUnit.Framework;
using Reqnroll;
using RestSharp;
using Newtonsoft.Json;
using System.Text;

namespace RESTfulBookerBDD
{
    [Binding]
    public class RESTfulBookerSteps
    {
        private RestClient client;
        private RestResponse response;
        private const string BaseUrl = "https://restful-booker.herokuapp.com";
        // Use shared context for Token and BookingId
        // private static string? token;
        // private static int bookingId;
        private static dynamic testData = JsonConvert.DeserializeObject<dynamic>(File.ReadAllText("testdata.json"))!;
        private readonly TestContext _testContext;

        public RESTfulBookerSteps(TestContext testContext)
        {
            _testContext = testContext;
        }

        [Given("the RESTful Booker API is running")]
        public void GivenTheRESTfulBookerAPIIsRunning()
        {
            client = new RestClient((string)testData["baseUrl"]);
        }

        [When("I authenticate with username {string} and password {string}")]
        public void WhenIAuthenticateWithUsernameAndPassword(string username, string password)
        {
            var request = new RestRequest("/auth", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddJsonBody(new
            {
                username = (string)testData["auth"]["username"],
                password = (string)testData["auth"]["password"]
            });
            response = client!.Execute(request);
        }

        [When("I create a new booking with the following details:")]
        public void WhenICreateANewBookingWithTheFollowingDetails(DataTable table)
        {
            var request = new RestRequest("/booking", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddJsonBody(new
            {
                firstname = (string)testData["booking"]["firstname"],
                lastname = (string)testData["booking"]["lastname"],
                totalprice = (int)testData["booking"]["totalprice"],
                depositpaid = (bool)testData["booking"]["depositpaid"],
                bookingdates = new
                {
                    checkin = (string)testData["booking"]["checkin"],
                    checkout = (string)testData["booking"]["checkout"]
                },
                additionalneeds = (string)testData["booking"]["additionalneeds"]
            });
            response = client!.Execute(request);
        }

        [When("I request the booking using the booking ID")]
        public void WhenIRequestTheBookingUsingTheBookingID()
        {
            // If booking id is missing, create a booking first
            if (_testContext.BookingId <= 0)
            {
                var createReq = new RestRequest("/booking", Method.Post);
                createReq.AddHeader("Content-Type", "application/json");
                createReq.AddHeader("Accept", "application/json");
                createReq.AddJsonBody(new
                {
                    firstname = (string)testData["booking"]["firstname"],
                    lastname = (string)testData["booking"]["lastname"],
                    totalprice = (int)testData["booking"]["totalprice"],
                    depositpaid = (bool)testData["booking"]["depositpaid"],
                    bookingdates = new
                    {
                        checkin = (string)testData["booking"]["checkin"],
                        checkout = (string)testData["booking"]["checkout"]
                    },
                    additionalneeds = (string)testData["booking"]["additionalneeds"]
                });
                var createResp = client!.Execute(createReq);
                var createBody = JsonConvert.DeserializeObject<dynamic>(createResp!.Content!);
                _testContext.BookingId = (int)createBody["bookingid"];
            }

            var request = new RestRequest($"/booking/{_testContext.BookingId}", Method.Get);
            request.AddHeader("Accept", "application/json");
            response = client!.Execute(request);
        }

        [Then("the health check should return status {int}")]
        public void ThenTheHealthCheckShouldReturnStatus(int statusCode)
        {
            var request = new RestRequest("/ping", Method.Get);
            request.AddHeader("Accept", "application/json");
            response = client!.Execute(request);
            Assert.That((int)response.StatusCode, Is.EqualTo(statusCode));
        }

        [Then("the authentication response should return status {int}")]
        public void ThenTheAuthenticationResponseShouldReturnStatus(int statusCode)
        {
            Assert.That((int)response!.StatusCode, Is.EqualTo(statusCode));
        }

        [Then("the response should contain a valid token")]
        public void ThenTheResponseShouldContainAValidToken()
        {
            var body = JsonConvert.DeserializeObject<dynamic>(response!.Content!);
            _testContext.Token = body!["token"];
            Assert.That(_testContext.Token, Is.Not.Null.And.Not.Empty);
        }

        [Then("the booking should be created successfully with status {int}")]
        public void ThenTheBookingShouldBeCreatedSuccessfullyWithStatus(int statusCode)
        {
            Assert.That((int)response!.StatusCode, Is.EqualTo(statusCode));
        }

        [Then("the response should contain the booking ID and details")]
        public void ThenTheResponseShouldContainTheBookingIDAndDetails()
        {
            var body = JsonConvert.DeserializeObject<dynamic>(response!.Content!);
            Assert.That(body!["bookingid"], Is.Not.Null);
            _testContext.BookingId = (int)body["bookingid"];
        }

        [Then("the booking should be retrieved successfully with status {int}")]
        public void ThenTheBookingShouldBeRetrievedSuccessfullyWithStatus(int statusCode)
        {
            Assert.That((int)response!.StatusCode, Is.EqualTo(statusCode));
        }

        [Then("the response should contain the correct booking details")]
        public void ThenTheResponseShouldContainTheCorrectBookingDetails()
        {
            var body = JsonConvert.DeserializeObject<dynamic>(response!.Content!);
            Assert.That(body!["firstname"].ToString(), Is.EqualTo((string)testData["booking"]["firstname"]));
            Assert.That(body["lastname"].ToString(), Is.EqualTo((string)testData["booking"]["lastname"]));
            Assert.That((int)body["totalprice"], Is.EqualTo((int)testData["booking"]["totalprice"]));
            Assert.That((bool)body["depositpaid"], Is.EqualTo((bool)testData["booking"]["depositpaid"]));
            Assert.That(body["bookingdates"]["checkin"].ToString(), Is.EqualTo((string)testData["booking"]["checkin"]));
            Assert.That(body["bookingdates"]["checkout"].ToString(), Is.EqualTo((string)testData["booking"]["checkout"]));
            Assert.That(body["additionalneeds"].ToString(), Is.EqualTo((string)testData["booking"]["additionalneeds"]));
        }

        // Test case for updating a booking
        [Given("I have a valid authentication token")]
        public void GivenIHaveAValidAuthenticationToken()
        {
            // If token is not present in shared context, request a new one
            if (string.IsNullOrEmpty(_testContext.Token))
            {
                var request = new RestRequest("/auth", Method.Post);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/json");
                request.AddJsonBody(new
                {
                    username = (string)testData["auth"]["username"],
                    password = (string)testData["auth"]["password"]
                });
                response = client!.Execute(request);
                var body = JsonConvert.DeserializeObject<dynamic>(response!.Content!);
                _testContext.Token = (string?)body?["token"];
            }

            Assert.That(_testContext.Token, Is.Not.Null.And.Not.Empty);
        }

        [When("I update the booking with the following details:")]
        public void WhenIUpdateTheBookingWithTheFollowingDetails(DataTable dataTable)
        {
            var bookingData = dataTable.Rows[0];
            // Ensure we have a valid booking to update
            if (_testContext.BookingId <= 0)
            {
                var createReq = new RestRequest("/booking", Method.Post);
                createReq.AddHeader("Content-Type", "application/json");
                createReq.AddHeader("Accept", "application/json");
                createReq.AddJsonBody(new
                {
                    firstname = (string)testData["booking"]["firstname"],
                    lastname = (string)testData["booking"]["lastname"],
                    totalprice = (int)testData["booking"]["totalprice"],
                    depositpaid = (bool)testData["booking"]["depositpaid"],
                    bookingdates = new
                    {
                        checkin = (string)testData["booking"]["checkin"],
                        checkout = (string)testData["booking"]["checkout"]
                    },
                    additionalneeds = (string)testData["booking"]["additionalneeds"]
                });
                var createResp = client!.Execute(createReq);
                var createBody = JsonConvert.DeserializeObject<dynamic>(createResp!.Content!);
                _testContext.BookingId = (int)createBody["bookingid"];
            }

            var request = new RestRequest($"/booking/{_testContext.BookingId}", Method.Put);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            // include token cookie and fallback to basic auth if present
            if (!string.IsNullOrEmpty(_testContext.Token))
            {
                request.AddHeader("Cookie", $"token={_testContext.Token}");
            }
            else if (testData?["auth"]?[(string)"username"] != null)
            {
                // add Basic auth header as a fallback
                var user = (string)testData["auth"]["username"];
                var pass = (string)testData["auth"]["password"];
                var basic = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{user}:{pass}"));
                request.AddHeader("Authorization", $"Basic {basic}");
            }
            request.AddJsonBody(new
            {
                firstname = (string)testData["updateBooking"]["firstname"],
                lastname = (string)testData["updateBooking"]["lastname"],
                totalprice = (int)testData["updateBooking"]["totalprice"],
                depositpaid = (bool)testData["updateBooking"]["depositpaid"],
                bookingdates = new
                {
                    checkin = (string)testData["updateBooking"]["checkin"],
                    checkout = (string)testData["updateBooking"]["checkout"]
                },
                additionalneeds = (string)testData["updateBooking"]["additionalneeds"]
            });
            response = client!.Execute(request);
        }

        [Then("the booking should be updated successfully with status {int}")]
        public void ThenTheBookingShouldBeUpdatedSuccessfullyWithStatus(int p0)
        {
            Assert.That((int)response!.StatusCode, Is.EqualTo(p0));
        }

        [Then("the response should contain the updated booking details")]
        public void ThenTheResponseShouldContainTheUpdatedBookingDetails()
        {
            var body = JsonConvert.DeserializeObject<dynamic>(response!.Content!);
            Assert.That(body!["firstname"].ToString(), Is.EqualTo((string)testData["updateBooking"]["firstname"]));
            Assert.That(body["lastname"].ToString(), Is.EqualTo((string)testData["updateBooking"]["lastname"]));
            Assert.That((int)body["totalprice"], Is.EqualTo((int)testData["updateBooking"]["totalprice"]));
            Assert.That((bool)body["depositpaid"], Is.EqualTo((bool)testData["updateBooking"]["depositpaid"]));
            Assert.That(body["bookingdates"]["checkin"].ToString(), Is.EqualTo((string)testData["updateBooking"]["checkin"]));
            Assert.That(body["bookingdates"]["checkout"].ToString(), Is.EqualTo((string)testData["updateBooking"]["checkout"]));
            Assert.That(body["additionalneeds"].ToString(), Is.EqualTo((string)testData["updateBooking"]["additionalneeds"]));
        }

    }
}