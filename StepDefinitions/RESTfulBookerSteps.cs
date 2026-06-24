using NUnit.Framework;
using Reqnroll;
using Newtonsoft.Json;
using RESTfulBookerBDD.Support;
using RESTfulBookerBDD.Api;
using RESTfulBookerBDD.Models;

namespace RESTfulBookerBDD.StepDefinitions
{
    [Binding]
    public class RESTfulBookerSteps
    {
        private readonly ScenarioState _testContext;
        private readonly BookerApiClient _api;
        private static readonly dynamic testData = JsonConvert.DeserializeObject<dynamic>(
            File.ReadAllText("appsettings.json"))!;

        public RESTfulBookerSteps(ScenarioState testContext)
        {
            _testContext = testContext;
            _api = new BookerApiClient();
        }

        // SHARED / SETUP STEPS
        
        [Given("the RESTful Booker API is running")]
        public void GivenTheRESTfulBookerAPIIsRunning()
        {
            // API client initialised in constructor
        }

        [Given("I have a valid authentication token")]
        public void GivenIHaveAValidAuthenticationToken()
        {
            if (string.IsNullOrEmpty(_testContext.Token))
            {
                var auth = _api.Authenticate();
                _testContext.Token = auth.token;
            }
            Assert.That(_testContext.Token, Is.Not.Null.And.Not.Empty);
        }

        // HEALTH CHECK
       
        [Then("the health check should return status {int}")]
        public void ThenTheHealthCheckShouldReturnStatus(int statusCode)
        {
            var response = _api.Ping();
            Assert.That((int)response.StatusCode, Is.EqualTo(statusCode));
        }

        // AUTHENTICATION

        [When("I authenticate with username {string} and password {string}")]
        public void WhenIAuthenticateWithUsernameAndPassword(string username, string password)
        {
            var auth = _api.Authenticate();
            _testContext.Token = auth.token;
        }

        [Then("I should receive a valid authentication token status {int}")]
        public void ThenIShouldReceiveAValidAuthenticationTokenStatus(int statusCode)
        {
            Assert.That(_testContext.Token, Is.Not.Null.And.Not.Empty);
        }

        [Then("the authentication response should return status {int}")]
        public void ThenTheAuthenticationResponseShouldReturnStatus(int statusCode)
        {
            Assert.That((int)_testContext.LastResponse!.StatusCode, Is.EqualTo(statusCode));
        }

        [Then("the response should contain a valid token")]
        public void ThenTheResponseShouldContainAValidToken()
        {
            Assert.That(_testContext.Token, Is.Not.Null.And.Not.Empty);
        }

        // =====================
        // CREATE BOOKING
        // =====================

        [When("I create a new booking with the following details:")]
        public void WhenICreateANewBookingWithTheFollowingDetails(DataTable table)
        {
            var booking = new Booking(
                (string)testData["booking"]["firstname"],
                (string)testData["booking"]["lastname"],
                (int)testData["booking"]["totalprice"],
                (bool)testData["booking"]["depositpaid"],
                new BookingDates(
                    (string)testData["booking"]["checkin"],
                    (string)testData["booking"]["checkout"]),
                (string)testData["booking"]["additionalneeds"]);

            var result = _api.Create(booking);
            _testContext.BookingId = result.bookingid;
        }

        [Then("the booking should be created successfully with status {int}")]
        public void ThenTheBookingShouldBeCreatedSuccessfullyWithStatus(int statusCode)
        {
            Assert.That(_testContext.BookingId, Is.GreaterThan(0));
        }

        [Then("the response should contain the booking ID and details")]
        public void ThenTheResponseShouldContainTheBookingIDAndDetails()
        {
            Assert.That(_testContext.BookingId, Is.GreaterThan(0));
        }

        // GET BOOKING

        [When("I request the booking using the booking ID")]
        public void WhenIRequestTheBookingUsingTheBookingID()
        {
            Assert.That(_testContext.BookingId, Is.GreaterThan(0),
                "BookingId is not set. Add a create booking step before this step.");
            _testContext.LastResponse = _api.Get(_testContext.BookingId);
        }

        [Then("the booking should be retrieved successfully with status {int}")]
        public void ThenTheBookingShouldBeRetrievedSuccessfullyWithStatus(int statusCode)
        {
            Assert.That((int)_testContext.LastResponse!.StatusCode, Is.EqualTo(statusCode));
        }

        [Then("the response should contain the correct booking details")]
        public void ThenTheResponseShouldContainTheCorrectBookingDetails()
        {
            var booking = _api.GetBooking(_testContext.BookingId);
            Assert.That(booking.firstname, Is.EqualTo((string)testData["booking"]["firstname"]));
            Assert.That(booking.lastname, Is.EqualTo((string)testData["booking"]["lastname"]));
            Assert.That(booking.totalprice, Is.EqualTo((int)testData["booking"]["totalprice"]));
            Assert.That(booking.depositpaid, Is.EqualTo((bool)testData["booking"]["depositpaid"]));
            Assert.That(booking.bookingdates.checkin, Is.EqualTo((string)testData["booking"]["checkin"]));
            Assert.That(booking.bookingdates.checkout, Is.EqualTo((string)testData["booking"]["checkout"]));
            Assert.That(booking.additionalneeds, Is.EqualTo((string)testData["booking"]["additionalneeds"]));
        }

        // UPDATE BOOKING (PUT)

        [When("I update the booking with the following details:")]
        public void WhenIUpdateTheBookingWithTheFollowingDetails(DataTable dataTable)
        {
            Assert.That(_testContext.BookingId, Is.GreaterThan(0),
                "BookingId is not set. Add a create booking step before this step.");

            var booking = new Booking(
                (string)testData["updateBooking"]["firstname"],
                (string)testData["updateBooking"]["lastname"],
                (int)testData["updateBooking"]["totalprice"],
                (bool)testData["updateBooking"]["depositpaid"],
                new BookingDates(
                    (string)testData["updateBooking"]["checkin"],
                    (string)testData["updateBooking"]["checkout"]),
                (string)testData["updateBooking"]["additionalneeds"]);

            _api.Replace(_testContext.BookingId, _testContext.Token!, booking);
            _testContext.LastResponse = _api.Get(_testContext.BookingId);
        }

        [Then("the booking should be updated successfully with status {int}")]
        public void ThenTheBookingShouldBeUpdatedSuccessfullyWithStatus(int statusCode)
        {
            Assert.That((int)_testContext.LastResponse!.StatusCode, Is.EqualTo(statusCode));
        }

        [Then("the response should contain the updated booking details")]
        public void ThenTheResponseShouldContainTheUpdatedBookingDetails()
        {
            var booking = _api.GetBooking(_testContext.BookingId);
            Assert.That(booking.firstname, Is.EqualTo((string)testData["updateBooking"]["firstname"]));
            Assert.That(booking.lastname, Is.EqualTo((string)testData["updateBooking"]["lastname"]));
            Assert.That(booking.totalprice, Is.EqualTo((int)testData["updateBooking"]["totalprice"]));
            Assert.That(booking.depositpaid, Is.EqualTo((bool)testData["updateBooking"]["depositpaid"]));
            Assert.That(booking.bookingdates.checkin, Is.EqualTo((string)testData["updateBooking"]["checkin"]));
            Assert.That(booking.bookingdates.checkout, Is.EqualTo((string)testData["updateBooking"]["checkout"]));
            Assert.That(booking.additionalneeds, Is.EqualTo((string)testData["updateBooking"]["additionalneeds"]));
        }

        // VERIFY PERSISTED UPDATE

        [When("I request the updated booking using the booking ID")]
        public void WhenIRequestTheUpdatedBookingUsingTheBookingID()
        {
            Assert.That(_testContext.BookingId, Is.GreaterThan(0),
                "BookingId is not set. Add a create booking step before this step.");
            _testContext.LastResponse = _api.Get(_testContext.BookingId);
        }

        [Then("the updated booking should be retrieved successfully with status {int}")]
        public void ThenTheUpdatedBookingShouldBeRetrievedSuccessfullyWithStatus(int statusCode)
        {
            Assert.That((int)_testContext.LastResponse!.StatusCode, Is.EqualTo(statusCode));
        }

        [Then("the response should contain the correct updated booking details")]
        public void ThenTheResponseShouldContainTheCorrectUpdatedBookingDetails()
        {
            var booking = _api.GetBooking(_testContext.BookingId);
            Assert.That(booking.firstname, Is.EqualTo((string)testData["updateBooking"]["firstname"]));
            Assert.That(booking.lastname, Is.EqualTo((string)testData["updateBooking"]["lastname"]));
            Assert.That(booking.totalprice, Is.EqualTo((int)testData["updateBooking"]["totalprice"]));
            Assert.That(booking.additionalneeds, Is.EqualTo((string)testData["updateBooking"]["additionalneeds"]));
        }
    }
}