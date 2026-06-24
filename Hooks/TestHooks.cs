using Allure.Net.Commons;
using Reqnroll;
using RESTfulBookerBDD.Api;
using RESTfulBookerBDD.Support;

namespace RESTfulBookerBDD.Hooks
{
    [Binding]
    public sealed class TestHooks
    {
        private readonly ScenarioState _state;
        private readonly BookerApiClient _api;
        private readonly DriverFactory _drivers;
        private readonly ScenarioContext _context;

        public TestHooks(ScenarioState state, BookerApiClient api,
            DriverFactory drivers, ScenarioContext context)
        {
            _state = state;
            _api = api;
            _drivers = drivers;
            _context = context;
        }

        [AfterScenario]
        public void CleanupScenario()
        {
            if (_state.BookingId > 0)
            {
                if (string.IsNullOrEmpty(_state.Token))
                {
                    var auth = _api.Authenticate();
                    _state.Token = auth.token;
                }
                _api.Delete(_state.BookingId, _state.Token!);
                _state.BookingId = 0;
                _state.LastResponse = null;
            }
        }

        [AfterScenario("ui", Order = 100)]
        public void AfterUiScenario()
        {
            try
            {
                if (_context.TestError is not null && _drivers.Driver is not null)
                {
                    var bytes = _drivers.Screenshot();
                    AllureApi.AddAttachment(
                        "Failure screenshot", "image/png", bytes, ".png");
                }
            }
            finally
            {
                _drivers.Dispose();
            }
        }
    }
}