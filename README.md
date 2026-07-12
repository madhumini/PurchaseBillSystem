# Purchase Bill System

A full-stack Purchase Bill Management System developed using Angular, ASP.NET Core Web API, SQL Server, and Dapper following Clean Architecture principles.

The application allows users to authenticate, manage locations, and create purchase bills with multiple purchase items.

---

## Technologies Used

### Frontend
- Angular 22
- TypeScript
- Bootstrap
- Reactive Forms
- Angular Router
- HTTP Client
- JWT Authentication

### Backend
- ASP.NET Core Web API (.NET 8)
- Clean Architecture
- Dapper ORM
- Repository Pattern
- JWT Authentication
- Dependency Injection

### Database
- Microsoft SQL Server
- Stored Procedures
- OPENJSON for JSON data processing

---

# Features

## Authentication
- User login using external authentication API
- JWT token generation
- Protected API routes using JWT authorization
- Token-based communication between Angular and API

## Location Management
- Save user available locations after successful login
- Retrieve locations for purchase creation
- Stored procedure based data access

## Purchase Bill Management
- Create purchase bills
- Select purchase location
- Add multiple purchase items
- Calculate purchase totals
- Save purchase header and details separately

---

# Project Structure
