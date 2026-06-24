using AventStack.ExtentReports;
using Reqnroll;
using RESTfulBookerBDD.Support;

namespace RESTfulBookerBDD.Hooks
{
    [Binding]
    public sealed class ExtentHooks // This class is responsible for integrating ExtentReports with SpecFlow scenarios.
                                    // It creates a test entry in the report before each scenario,
                                    // logs each step, and marks the scenario as passed or failed after execution.
    {
        private readonly ScenarioContext _context;
        private ExtentTest? _test;

        public ExtentHooks(ScenarioContext context)
        {
            _context = context;
        }

        [BeforeScenario(Order = -50)]// This method runs before each scenario and initializes the ExtentTest instance for reporting.
        public void Before()
        {
            _test = ExtentReport.Instance.CreateTest(_context.ScenarioInfo.Title);
            foreach (var tag in _context.ScenarioInfo.CombinedTags)
                _test.AssignCategory(tag);
        }

        [AfterStep]
        public void Step()
        {
            _test?.Info(_context.StepContext.StepInfo.Text);
        }

        [AfterScenario(Order = 200)]
        public void After()
        {
            if (_context.TestError is null)
                _test?.Pass("Scenario passed");
            else
                _test?.Fail(_context.TestError);

            ExtentReport.Instance.Flush();
        }
    }
}