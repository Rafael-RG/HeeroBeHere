# Heero - Business Management App

## Overview
Heero is a comprehensive business management web application designed to help entrepreneurs and businesses manage their operations efficiently. It provides tools for appointment scheduling, customer management, payment processing, and automated notifications, all integrated into a single platform.

## Project Structure
The project is divided into two main parts: the frontend and the backend.

### Frontend
The frontend is built using React and TypeScript. It includes the following components:

- **Admin Section**
  - `HeeroAdminDashboard.tsx`: Main dashboard providing comprehensive business management tools
  - `BusinessProfileManager.tsx`: Business profile creation and management
  - `BusinessSettingsManager.tsx`: Advanced business configuration (hours, payments, notifications)
  - `CustomerManager.tsx`: Customer database and relationship management
  - `PaymentManager.tsx`: Payment processing, invoices, and financial reporting
  - `NotificationManager.tsx`: Template-based notification system with multi-channel support
  
- **User Section**
  - `AppointmentBooking.tsx`: Enables users to book appointments for services.
  - `UserDashboard.tsx`: Displays user-specific information and scheduled appointments.
  
- **Authentication**
  - `Login.tsx`: Handles user authentication.
  - `Register.tsx`: Allows new users to create an account.
  
- **Shared Components**
  - `Header.tsx`: Displays the navigation bar for the application.
  - `Footer.tsx`: Displays the footer information for the application.

### Pages
- `AdminPage.tsx`: Main page for administrators.
- `UserPage.tsx`: Main page for users.
- `HomePage.tsx`: Landing page for the application.

### Services
The frontend includes services for making API calls related to authentication and subscriptions.

### Configuration
- `package.json`: Configuration file for npm, listing dependencies and scripts.
- `tsconfig.json`: TypeScript configuration file.

### Backend
The backend is built using Azure Functions and C# with Entity Framework Core. It includes:

- **Azure Functions (62 endpoints total)**
  - `AuthFunctions.cs`: User authentication and authorization
  - `BusinessProfileFunctions.cs`: Business profile management
  - `CustomerProfileFunctions.cs`: Customer data management  
  - `AppointmentFunctions.cs`: Appointment scheduling and management
  - `PaymentFunctions.cs`: Payment processing and invoicing
  - `NotificationFunctions.cs`: Multi-channel notification system
  - `AdminFunctions.cs`: Administrative operations
  - `ServiceCategoryFunctions.cs`: Service categorization

- **Models**
  - `User.cs`: User authentication and profiles
  - `BusinessProfile.cs`: Business information and settings
  - `CustomerProfile.cs`: Customer data and preferences
  - `Appointment.cs`: Appointment scheduling data
  - `Payment.cs`: Payment transactions and invoicing
  - `NotificationTemplate.cs`: Notification templates and logs
  - `Service.cs`: Business services and offerings
  - `ServiceCategory.cs`: Service organization

- **Services**
  - `AuthService.cs`: Authentication and security logic
  - `BusinessProfileService.cs`: Business management operations
  - `CustomerProfileService.cs`: Customer relationship management
  - `AppointmentService.cs`: Scheduling and calendar management
  - `PaymentService.cs`: Financial transaction processing
  - `NotificationService.cs`: Multi-channel communication
  - `SubscriptionService.cs`: Business subscription management

### Database
- **Entity Framework Core**: ORM for data persistence
- **SQL Server**: Production database with full schema migrations
- **AppDbContext.cs**: Database context with all entities configured

## Key Features

### Business Management
- **Complete Business Profiles**: Logo, contact info, working hours, service catalogs
- **Advanced Settings**: Payment gateways, notification preferences, regional settings
- **Customer Database**: Comprehensive customer relationship management
- **Financial Management**: Payment processing, invoicing, revenue tracking
- **Communication System**: Email, SMS, and WhatsApp notifications

### Technical Features
- **Responsive Design**: Mobile-first approach with CSS Grid and Flexbox
- **TypeScript**: Full type safety across the application
- **Component Architecture**: Modular, reusable React components
- **Azure Integration**: Serverless backend with Azure Functions
- **Real-time Features**: Live updates and notifications
  - `ServiceService.cs`: Manages services.
  - `AppointmentService.cs`: Manages appointments.
  - `SubscriptionService.cs`: Manages subscriptions.

### Shared Types
- `shared-types.ts`: Exports shared types and interfaces used across both frontend and backend.

## Getting Started
1. Clone the repository.
2. Navigate to the `frontend` directory and run `npm install` to install dependencies.
3. Navigate to the `backend` directory and set up the Azure Functions environment.
4. Start the frontend and backend servers to begin using the application.

## License
This project is licensed under the MIT License.