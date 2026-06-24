# RESTful Booker BDD Automation Framework

A complete Behaviour-Driven Development (BDD) test automation framework built with **Reqnroll**, **RestSharp**, **Selenium**, **Serilog**, **Extent Reports** and **Allure** in C#.

---

## Table of Contents

- [What is BDD?](#what-is-bdd)
- [Project Overview](#project-overview)
- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Setup and Installation](#setup-and-installation)
- [Configuration](#configuration)
- [Running Tests](#running-tests)
- [Test Scenarios](#test-scenarios)
- [Reporting](#reporting)
- [Key Concepts](#key-concepts)
- [How Everything Works Together](#how-everything-works-together)

---

## What is BDD?

Behaviour-Driven Development (BDD) is a software development methodology that encourages collaboration between developers, testers, and business stakeholders. It extends Test-Driven Development (TDD) by using natural language to describe application behaviour, making it easier for all team members to understand the system's functionality.

BDD uses **Gherkin syntax** to write test scenarios in plain English:

```gherkin
Given the RESTful Booker API is running
When I create a new booking with the following details
Then the booking should be created successfully with status 200
```

Each line maps to a **step definition** in C# that executes the actual test logic.

---

## Project Overview

This framework tests the [RESTful Booker API](https://restful-booker.herokuapp.com) — a public learning API that supports a full CRUD booking workflow. The framework covers:

- API health check
- Authentication token creation
- Booking creation, retrieval, update and deletion
- UI smoke test using Selenium
- Negative testing
- Full HTML and interactive reporting

---

## Tech Stack

| Tool | Purpose |
|------|---------|
| Reqnroll | BDD framework for .NET (successor to SpecFlow) |
| NUnit | Test execution framework |
| RestSharp | HTTP client for API calls |
| Selenium WebDriver | Browser automation for UI smoke tests |
| Serilog | Logging to console and file |
| Extent Reports | HTML test report generation |
| Allure | Interactive test report with history and trends |
| Newtonsoft.Json | JSON serialisation and deserialisation |

---

## Project Structure

```
RESTfulBookerBDD/
├── Api/
│   └── BookerApiClient.cs        # All HTTP requests to the API
├── Config/
│   └── TestSettings.cs           # Loads appsettings.json
├── Features/
│   └── RESTfulBooker.feature     # Gherkin test scenarios
├── Hooks/
│   ├── TestHooks.cs              # Before/After scenario setup and teardown
│   └── ExtentHooks.cs            # Extent report hooks
├── Models/
│   └── BookingModels.cs          # Typed data models
├── Pages/
│   └── HomePage.cs               # Selenium page object
├── StepDefinitions/
│   ├── RESTfulBookerSteps.cs     # API step definitions
│   └── UiSteps.cs                # UI step definitions
├── Support/
│   ├── ScenarioState.cs          # Shared state between steps
│   ├── Dependencies.cs           # Dependency injection registration
│   ├── DriverFactory.cs          # Selenium WebDriver factory
│   ├── ExtentReport.cs           # Extent report configuration
│   └── Log.cs                    # Serilog configuration
├── appsettings.json              # Test configuration and data
├── allureConfig.json             # Allure report configuration
├── reqnroll.json                 # Reqnroll configuration
└── run-tests.bat                 # Script to run tests and open report
```

---

## Prerequisites

- .NET 8 SDK or later
- Visual Studio 2022 (with Reqnroll extension installed)
- Google Chrome browser
- Allure CLI installed (`scoop install allure` or `npm install -g allure-commandline`)
- Git Bash or any terminal

---

## Setup and Installation

**Step 1: Clone the repository**
```bash
git clone <your-repo-url>
cd RESTfulBookerBDD
```

**Step 2: Restore NuGet packages**
```bash
dotnet restore
```

**Step 3: Build the project**
```bash
dotnet build
```

---

## Configuration

All test data and settings live in `appsettings.json`:

```json
{
  "BaseUrl": "https://restful-booker.herokuapp.com",
  "Browser": "chrome",
  "Headless": true,
  "Auth": {
    "Username": "admin",
    "Password": "password123"
  },
  "Booking": {
    "Firstname": "John",
    "Lastname": "Doe",
    "Totalprice": 150,
    "Depositpaid": true,
    "Checkin": "2024-06-01",
    "Checkout": "2024-06-10",
    "Additionalneeds": "Breakfast"
  },
  "UpdateBooking": {
    "Firstname": "Jane",
    "Lastname": "Smith",
    "Totalprice": 200,
    "Depositpaid": false,
    "Checkin": "2024-06-05",
    "Checkout": "2024-06-15",
    "Additionalneeds": "Lunch"
  }
}
```

To change test data, update this file — no code changes needed.

---

## Running Tests

**Run all tests:**
```bash
dotnet test
```

**Run only smoke tests:**
```bash
dotnet test --filter "TestCategory=smoke"
```

**Run only API tests:**
```bash
dotnet test --filter "TestCategory=api"
```

**Run only UI tests:**
```bash
dotnet test --filter "TestCategory=ui"
```

**Run tests and open Allure report:**
```bash
dotnet test
allure serve "bin\Debug\net10.0\allure-results"
```

Or use the included script:
```bash
./run-tests.bat
```

---

## Test Scenarios

### Background (runs before every scenario)
```gherkin
Given the RESTful Booker API is running
And a booking exists in the system
And I have a valid authentication token
```

### UI Smoke Test (`@ui @smoke`)
Verifies the RESTful Booker landing page is accessible and contains expected content using Selenium WebDriver.

### Health Check (`@api @smoke`)
Verifies the API is running and returns status 201.

### Create Authentication Token
Sends credentials to the auth endpoint and verifies a valid token is returned.

### Create Booking
Creates a new booking with details from `appsettings.json` and verifies a booking ID is returned.

### Get Created Booking
Retrieves the booking using the booking ID and verifies all details match.

### Update Booking
Performs a full PUT update on the booking and verifies the updated values are returned.

### Verify The Persisted Update
Updates the booking then performs an independent GET request to confirm the update was actually saved — not just echoed in the PUT response.

---

## Reporting

### Extent Report
Generated automatically after every test run. Open the file in any browser:
```
bin/Debug/net10.0/TestResults/extent-report.html
```

Shows pass/fail status, tags, and step-by-step breakdown for each scenario.

### Allure Report
Interactive report with history, trends and attachments:
```bash
allure serve "bin\Debug\net10.0\allure-results"
```

This opens a dashboard in your browser showing detailed test results, timeline and category breakdowns.

### Serilog Logs
Every HTTP request and response is logged to:
- Console (visible while tests run)
- `logs/automation-YYYY-MM-DD.log` (saved for review)

Example log output:
```
[11:22:01 INF] Post /booking
[11:22:01 INF] Status 200 Body {"bookingid":726,...}
```

---

## Key Concepts

### BDD Flow
```
Feature file (plain English Gherkin)
    ↓
Step Definitions (connects Gherkin to C#)
    ↓
BookerApiClient (sends HTTP requests)
    ↓
RESTful Booker API
    ↓
Results → Serilog logs + Extent report + Allure report
```

### Background vs AfterScenario Hook
The `Background` and `[AfterScenario]` hook work as a pair around every scenario:

| Background | AfterScenario Hook |
|------------|-------------------|
| Creates a fresh booking | Deletes the booking |
| Gets a fresh token | Resets the token |
| Runs **before** the scenario | Runs **after** the scenario |
| Sets up ScenarioState | Cleans up ScenarioState |

This ensures every scenario is fully independent with no data leaking between tests.

### ScenarioState
Shared state class that passes data between steps within the same scenario:
- `Token` — authentication token
- `BookingId` — ID of the booking created for this scenario
- `LastResponse` — most recent HTTP response for status code assertions

### BookerApiClient vs Step Definitions
- `BookerApiClient` — the **HOW**: handles all HTTP requests and responses
- `RESTfulBookerSteps` — the **WHAT**: connects Gherkin steps to the API client

### Tags
Tags label scenarios for selective test execution:
- `@ui` — UI tests using Selenium
- `@smoke` — quick smoke tests
- `@api` — API tests
- `@regression` — full regression suite
- `@negative` — negative/error scenarios

---

## How Everything Works Together

1. **Reqnroll** reads the `.feature` file and matches each Gherkin line to a step definition
2. **Background** runs before each scenario to create fresh test data
3. **Step definitions** call `BookerApiClient` to make API calls
4. **ScenarioState** passes shared data like `Token` and `BookingId` between steps
5. **Serilog** logs every request and response to console and file
6. **ExtentHooks** records each step result to the Extent HTML report
7. **Allure** captures detailed results for the interactive report
8. **AfterScenario hook** cleans up by deleting the booking and resetting state
9. **DriverFactory** manages the Chrome browser for UI tests and disposes it after `@ui` scenarios
