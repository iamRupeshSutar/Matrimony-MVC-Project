# Ansh Vivah – Matrimony Management System

A full-stack matrimony web application built using ASP.NET MVC, C#, ADO.NET and Microsoft SQL Server. The application provides separate user and administrative workflows for profile management, matchmaking, verification, subscriptions, transactions and user activity management.

## Overview

Ansh Vivah is a database-driven matrimony platform designed to manage the complete user journey from profile creation and partner search to communication, membership and subscription management.

The application includes dedicated user and admin workflows. Users can manage their profiles, search for suitable matches, interact with other users and manage membership plans, while administrators can manage users, verify profiles and documents, monitor activity and manage subscriptions and transactions.

## Key Features

### User Features

- User registration and authentication
- Profile creation and profile management
- Profile and photo management
- Basic and advanced partner search
- Match discovery and recommendations
- Interest/request management
- User activity tracking
- Messaging and communication
- Membership and subscription plans
- Profile views and match tracking
- Success stories

### Admin Features

- Admin dashboard with application statistics
- User management
- Profile verification
- Photo verification
- Document verification
- User activity monitoring
- Membership plan management
- Subscription management
- Transaction management
- Transaction receipt generation
- Search, filtering and pagination
- Database-driven dashboards and management modules

## Technology Stack

| Category | Technologies |
|---|---|
| Language | C# |
| Framework | ASP.NET MVC |
| Data Access | ADO.NET |
| Database | Microsoft SQL Server |
| Frontend | HTML5, CSS3, JavaScript, jQuery, Bootstrap |
| Architecture | MVC Pattern |
| IDE | Visual Studio |

## Application Modules

### User Module

The user module handles the complete profile and matchmaking workflow.

- Registration and login
- Profile management
- Photo and gallery management
- Partner preferences
- Basic search
- Advanced search
- Match discovery
- Interest management
- Messaging
- Activity tracking
- Membership plans
- Profile views

### Admin Module

The admin module provides centralized control over application data and user activities.

- Dashboard
- User management
- Profile verification
- Photo verification
- Document verification
- User activity monitoring
- Plan management
- Transaction management
- Subscription management

## Application Workflow

### User Workflow

```text
Registration / Login
        ↓
Profile Creation
        ↓
Profile & Preferences
        ↓
Partner Search
        ↓
Match Discovery
        ↓
Interest / Communication
        ↓
Membership & Subscription
        ↓
User Activity
```

### Admin Workflow

```text
Admin Login
     ↓
Dashboard
     ↓
User Management
     ↓
Profile Verification
     ↓
Photo / Document Verification
     ↓
Plan Management
     ↓
Transaction Management
     ↓
Activity Monitoring
```

## Screenshots

### User Dashboard

![User Dashboard](./Screenshots/user-dashboard.png)

### Partner Search

![Partner Search](./Screenshots/Search.png)

### Matches

![Matches](./Screenshots/Matches.png)

### User Activity

![User Activity](./Screenshots/Activity.png)

### Admin Dashboard

![Admin Dashboard](./Screenshots/admin%20dashboard.png)

### User Management

![User Management](./Screenshots/admin%20User_management.png)

### Profile Verification

![Profile Verification](./Screenshots/admin%20profile%20verification.png)

### Plan Management

![Plan Management](./Screenshots/admin%20plan%20activity.png)

## Project Highlights

- Developed user and administrative workflows using ASP.NET MVC.
- Implemented database-driven functionality using C#, ADO.NET and SQL Server.
- Developed profile search and filtering functionality for matchmaking.
- Implemented profile, photo and document verification workflows.
- Developed user management functionality with filtering, search and pagination.
- Implemented membership plan and subscription management.
- Developed transaction management and receipt generation functionality.
- Built dashboard modules to display application statistics and database-driven information.
- Implemented validation and business workflows across user and administrative modules.

## Project Structure

```text
AnshVivah
│
├── App_Start
├── Content
├── Controllers
├── Helpers
├── Models
├── Properties
├── Scripts
├── Services
├── ViewModels
├── Views
│
├── Global.asax
├── Global.asax.cs
├── Web.config
├── packages.config
└── AnshVivah.csproj
```

## Database

The application uses Microsoft SQL Server as the primary database.

The database supports application areas including:

- User profiles
- Partner preferences
- Profile verification
- Membership plans
- User subscriptions
- Transactions
- User activity
- Match and interest data
- Messaging-related data

## Running the Project Locally

### Prerequisites

- Visual Studio
- .NET Framework compatible with the project
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

### Setup

1. Clone the repository.
2. Open the solution/project in Visual Studio.
3. Configure the SQL Server connection string in `Web.config`.
4. Restore the required NuGet packages.
5. Configure the required database and tables.
6. Build the solution.
7. Run the application using Visual Studio / IIS Express.

The application requires a compatible ASP.NET MVC and .NET Framework environment along with SQL Server.

## Live Application

[View Live Application](https://ssvs.techsumtechnology.com/)

## Repository

The complete source code and project structure are available in this repository.

## Technologies

`C#` `ASP.NET MVC` `ADO.NET` `SQL Server` `JavaScript` `jQuery` `Bootstrap` `HTML5` `CSS3`
