using NUnit.Framework;
using Reqnroll;
using RESTfulBookerBDD.Config;
using RESTfulBookerBDD.Pages;
using RESTfulBookerBDD.Support;

namespace RESTfulBookerBDD.StepDefinitions
{
    [Binding]
    public sealed class UiSteps
    {
        private readonly DriverFactory _drivers;
        private HomePage? _page;

        public UiSteps(DriverFactory drivers)
        {
            _drivers = drivers;
        }

        [Given("I open the RESTful Booker landing page")]
        public void GivenIOpenTheRESTfulBookerLandingPage()
        {
            _page = new HomePage(_drivers.Create())
                .Open(TestSettings.Load().BaseUrl);
        }

        [Then("the page should identify RESTful Booker")]
        public void ThenThePageShouldIdentifyRESTfulBooker()
        {
            Assert.That(
                _page!.Title.Contains("restful", StringComparison.OrdinalIgnoreCase)
                || _page.BodyText.Contains("restful-booker", StringComparison.OrdinalIgnoreCase));
        }

        [Then("the page should contain API learning content")]
        public void ThenThePageShouldContainAPILearningContent()
        {
            Assert.That(_page!.HasHeading, Is.True);
            Assert.That(_page.BodyText, Does.Contain("API").IgnoreCase);
        }
    }
}