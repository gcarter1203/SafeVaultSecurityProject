# SafeVault Security Project

## Project Overview

SafeVault is a secure web application developed using ASP.NET Core 10
and C# as part of a Coursera secure software development project.

The application demonstrates secure coding practices designed to
protect sensitive information, including user credentials and
financial records.

Microsoft Copilot was used to assist with identifying security
vulnerabilities, generating secure code, debugging errors, and
developing automated security tests.

## Technologies Used

- C#
- ASP.NET Core 10
- .NET 10
- MySQL
- BCrypt
- NUnit
- Microsoft Copilot
- Visual Studio Code
- GitHub

## Security Vulnerabilities Identified

### 1. SQL Injection

SQL injection is a vulnerability that occurs when untrusted
user input is incorporated directly into SQL statements.

Potential risks included:

- Unauthorized access to database records
- Manipulation of database queries
- Exposure of sensitive user information

**Security Fix:**

Parameterized SQL queries were implemented to separate user
input from SQL commands.

This prevents malicious input from changing the structure
of database queries.

### 2. Cross-Site Scripting (XSS)

Cross-site scripting occurs when malicious scripts are
inserted into web application content and executed
by a user's browser.

Potential risks included:

- Execution of unauthorized JavaScript
- Manipulation of webpage content
- Exposure of sensitive session information

**Security Fix:**

Input validation and HTML output encoding were used to
reduce XSS vulnerabilities.

Username validation restricts invalid characters, while
HTML encoding prevents untrusted markup from being
interpreted as executable code.

### 3. Authentication Vulnerabilities

Weak authentication mechanisms can allow unauthorized
users to access protected application resources.

**Security Fix:**

Password hashing and verification were implemented using
BCrypt.

User credentials are verified during authentication,
and plaintext passwords are not intended to be stored
in the database.

### 4. Authorization Vulnerabilities

Improper authorization can allow users to access
features outside their assigned permissions.

**Security Fix:**

Role-based access control (RBAC) was implemented using
ASP.NET Core authorization.

Two user roles were established:

- Admin
- User

Administrative functionality is restricted to users
with the Admin role.

## How Microsoft Copilot Assisted

Microsoft Copilot supported the development and debugging
process throughout the SafeVault project.

### Vulnerability Identification

Copilot helped review insecure coding patterns,
including unsafe SQL query construction and improper
handling of user-generated content.

### Code Improvements

Copilot assisted with generating:

- Parameterized SQL queries
- Input validation functions
- HTML encoding examples
- BCrypt password hashing
- Authentication services
- Role-based authorization controls

### Debugging Assistance

Copilot helped troubleshoot several development issues,
including:

- NUnit test discovery problems
- Missing namespaces
- Missing class references
- Project configuration errors
- AuthenticationService naming conflicts
- Test project dependency issues

### Automated Security Testing

Copilot assisted in generating NUnit tests to simulate:

- SQL injection attempts
- XSS payloads
- Invalid usernames
- Invalid email addresses
- Incorrect passwords
- Unauthorized access attempts
- Access restrictions based on user roles

These tests help verify that the implemented security
controls behave as expected.

## Project Structure

Module5Security/
|
|-- SecurityFinalProject/
|   |-- Controllers/
|   |-- Data/
|   |-- Models/
|   |-- Services/
|   |-- Views/
|   |-- Program.cs
|   |-- database.sql
|   |-- SecurityFinalProject.csproj
|
|-- SecurityFinalProject.Tests/
|   |-- TestAuthentication.cs
|   |-- TestAuthorization.cs
|   |-- TestInputValidation.cs
|   |-- UnitTest1.cs
|   |-- SecurityFinalProject.Tests.csproj
|
|-- .gitignore
|-- README.md

## Security Testing

Automated testing was performed using NUnit.

The tests were designed to evaluate:

1. Input validation
2. SQL injection prevention
3. XSS prevention
4. Password verification
5. Authentication behavior
6. Role-based authorization

### Verified Test Results

During development, an NUnit test execution produced
the following results:

- Tests discovered: 7
- Tests passed: 7
- Tests failed: 0
- Tests skipped: 0

All seven tests in that execution completed successfully.

Additional authentication and authorization tests were
developed afterward and require a new test execution
to confirm their results.

Passing unit tests do not guarantee that the entire
application is free from security vulnerabilities.

## Running the Project

### Prerequisites

- .NET 10 SDK
- Visual Studio Code
- A configured database
- Required NuGet packages

### Build the Application

Open a terminal in the SecurityFinalProject directory.

Run:

dotnet restore

dotnet build

### Start the Application

Run:

dotnet run

### Run Security Tests

Navigate to the SecurityFinalProject.Tests directory.

Run:

dotnet test

NUnit will execute the discovered tests and report
their results.

## Additional Security Recommendations

Further security improvements may include:

- Multifactor authentication
- Login attempt rate limiting
- Secure password recovery
- Additional database security testing
- HTTP integration testing
- Security logging and monitoring
- Regular dependency updates

## Conclusion

The SafeVault project demonstrates the importance of
incorporating security throughout the software
development lifecycle.

Microsoft Copilot assisted in identifying potential
vulnerabilities, generating secure coding solutions,
debugging development errors, and creating automated
security tests.

Parameterized SQL queries, input validation, HTML
encoding, password hashing, and role-based authorization
were used to strengthen the application's security.

The project highlights how AI-assisted development
can support secure coding practices while emphasizing
the importance of developer review and testing.

## Project Purpose

This application was developed for educational purposes
as part of a Coursera secure software development project.

It demonstrates secure coding techniques and automated
security testing using Microsoft Copilot.
