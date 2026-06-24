Feature: RESTful Booker API Test

	A complete test suite for the RESTful Booker API, covering various scenarios to ensure the API functions as expected.

	Background:
		Given the RESTful Booker API is running
		When I create a new booking with the following details:
			| firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
			| John      | Doe      |        150 | true        | 2024-06-01 | 2024-06-10 | Breakfast       |
		Then the booking should be created successfully with status 200
		And the response should contain the booking ID and details

	Scenario: The learning API landing page is accessible
		Given I open the RESTful Booker landing page
		Then the page should identify RESTful Booker
		And the page should contain API learning content

	Scenario: Health Check
		Given the RESTful Booker API is running 
		Then the health check should return status 201

	Scenario: Create Authentication Token
		Given the RESTful Booker API is running
		When I authenticate with username "admin" and password "password123"
		Then I should receive a valid authentication token status 200
		And the response should contain a valid token 

	Scenario: Create Booking
		Given the RESTful Booker API is running
		When I create a new booking with the following details:
			| firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
			| John      | Doe      |        150 | true        | 2024-06-01 | 2024-06-10 | Breakfast       |
		Then the booking should be created successfully with status 200
		And the response should contain the booking ID and details

	Scenario: Get Created Booking
		Given the RESTful Booker API is running
		When I request the booking using the booking ID
		Then the booking should be retrieved successfully with status 200
		And the response should contain the correct booking details

	Scenario: Update Booking
		Given the RESTful Booker API is running
		And I have a valid authentication token
		When I update the booking with the following details:
			| firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
			| Jane      | Smith    |        200 | false       | 2024-06-05 | 2024-06-15 | Lunch           |
		Then the booking should be updated successfully with status 200
		And the response should contain the updated booking details

	Scenario: Verify The Persisted Update
		Given the RESTful Booker API is running
		And I have a valid authentication token
		When I update the booking with the following details:
			| firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
			| Jane      | Smith    | 200        | false       | 2024-06-05 | 2024-06-15 | Lunch           |
		And I request the updated booking using the booking ID
		Then the updated booking should be retrieved successfully with status 200
		And the response should contain the correct updated booking details