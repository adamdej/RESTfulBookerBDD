using Reqnroll;
using Reqnroll.BoDi;
using RESTfulBookerBDD.Api;

namespace RESTfulBookerBDD.Support
{
    [Binding]
    public sealed class Dependencies
    {
        // SharedScenarioState is a single instance used across scenarios when tests
        // need to persist data between scenarios. Register the same instance into
        // the DI container each scenario so step classes receive the shared object.
        private static readonly ScenarioState SharedScenarioState = new ScenarioState();

        [BeforeScenario(Order = -100)]
        public void Register(IObjectContainer c)
        {
            c.RegisterInstanceAs(SharedScenarioState);
            c.RegisterInstanceAs(new BookerApiClient());
        }
    }
}