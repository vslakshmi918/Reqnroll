Feature: Login
 
	Scenario: Successful login

	  Given I navigate to the login page

	  When I login with email "subhavangalapudi@gmail.com" and password "Subha1982"

	  Then I should be logged in successfully
 
	Scenario: Login with invalid password

	  Given I navigate to the login page

	  When I login with email "subhavangalapudi@gmail.com" and password "@#$%"

	  Then I should not be logged in successfully, a message should display
 
	Scenario: Login with invalid email

	  Given I navigate to the login page

	  When I login with email "@#$%^&!*UYT@gmail.com" and password "subha1982"

	  Then I should not be logged in successfully, a message should display
 
	Scenario: Login without email

	  Given I navigate to the login page

	  When I login with only password "Subha1982"

	  Then I should not be logged in successfully
 
	Scenario: Login without password

	  Given I navigate to the login page

	  When I login with only email "subhavangalapudi@gmail.com"

	  Then I should not be logged in successfully
 
	Scenario: Clicking Remember Me button

	  Given I navigate to the login page

	  When I enter email and password and click the rememberMe button

	  Then I should be checked in successfully
 
	Scenario: Clicking Forgot Password link

	  Given I navigate to the login page

	  When I click the ForgotPassword link

	  Then I should be navigated to the send verification Email page

 