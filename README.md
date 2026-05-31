# Hospital Appointment & Patient Management System

## Introduction

The Hospital Appointment & Patient Management System is a RESTful Web API application developed using ASP.NET Core Web API, ADO.NET, and Microsoft SQL Server.

The system is designed to manage patient records, doctor information, appointment scheduling, and reporting functionalities. It provides a centralized platform for maintaining hospital data while ensuring data integrity, validation, and secure database operations through stored procedures.

The application follows a layered architecture consisting of Controllers, Services, Repositories, and Database layers. All database operations are performed using Stored Procedures and ADO.NET.

The system supports patient registration, doctor management, appointment booking and cancellation, appointment tracking, and reporting features such as revenue analysis and appointment statistics.

---

## Objectives

* Manage patient information efficiently.
* Maintain doctor profiles and availability.
* Schedule appointments between patients and doctors.
* Prevent invalid appointment bookings.
* Generate appointment and revenue reports.
* Implement a layered architecture using ASP.NET Core Web API.
* Perform all database operations using ADO.NET and Stored Procedures.
* Demonstrate concepts such as Dependency Injection, Middleware, Repository Pattern, and Exception Handling.

---

## Technology Stack

### Backend Framework

* ASP.NET Core Web API

### Programming Language

* C#

### Database

* Microsoft SQL Server

### Data Access

* ADO.NET

### API Testing

* Swagger
* Postman

### Architecture

* Layered Architecture
* Repository Pattern
* Dependency Injection

### Version Control

* Git & GitHub

---

## System Architecture

```text
Client
   ↓
Controller
   ↓
Service
   ↓
Repository
   ↓
Stored Procedures
   ↓
SQL Server Database
```

### Architecture Description

* **Controller** handles incoming HTTP requests and returns responses.
* **Service Layer** contains business logic and validation rules.
* **Repository Layer** performs database operations using ADO.NET.
* **Stored Procedures** handle all database interactions.
* **SQL Server** stores and manages application data.

---

## Database Design

### Tables Used

1. Patients
2. Doctors
3. Appointments

### Patients

| Column Name    | Description               |
| -------------- | ------------------------- |
| PatientId (PK) | Unique patient identifier |
| PatientCode    | Patient reference code    |
| FullName       | Patient name              |
| DOB            | Date of birth             |
| Gender         | Gender                    |
| Phone          | Contact number            |
| Email          | Email address             |
| IsActive       | Soft delete flag          |

### Doctors

| Column Name     | Description              |
| --------------- | ------------------------ |
| DoctorId (PK)   | Unique doctor identifier |
| DoctorCode      | Doctor reference code    |
| FullName        | Doctor name              |
| Specialization  | Medical specialization   |
| Phone           | Contact number           |
| ConsultationFee | Consultation fee         |
| IsAvailable     | Availability status      |

### Appointments

| Column Name        | Description                        |
| ------------------ | ---------------------------------- |
| AppointmentId (PK) | Unique appointment identifier      |
| PatientId (FK)     | References Patients table          |
| DoctorId (FK)      | References Doctors table           |
| AppointmentDate    | Appointment date and time          |
| Status             | Appointment status                 |
| CancellationTime   | Appointment cancellation timestamp |

---

## Functional Modules

### Patient Management

* Register Patient
* Update Patient
* Deactivate Patient
* View Active Patients

### Doctor Management

* Add Doctor
* Search Doctors by Specialization
* Check Availability

### Appointment Management

* Book Appointment
* Cancel Appointment
* View Upcoming Appointments
* View Doctor Appointments

### Reporting

* Appointment Report
* Revenue Report
* Doctor Appointment Count
* Duplicate Booking Report

---

## API Endpoints

| Method | Endpoint                            |
| ------ | ----------------------------------- |
| POST   | /api/patients                       |
| PUT    | /api/patients/{id}                  |
| DELETE | /api/patients/{id}                  |
| GET    | /api/patients                       |
| POST   | /api/doctors                        |
| GET    | /api/doctors/search                 |
| POST   | /api/appointments                   |
| PUT    | /api/appointments/cancel/{id}       |
| GET    | /api/appointments/upcoming          |
| GET    | /api/appointments/doctor/{doctorId} |
| GET    | /api/reports/appointments           |
| GET    | /api/reports/revenue                |
| GET    | /api/reports/doctor-count           |
| GET    | /api/reports/duplicate-bookings     |

---

## Key Features Implemented

* Stored Procedures for all database operations.
* Transaction handling during appointment booking.
* Rollback mechanism for failed bookings.
* Soft delete implementation for patients.
* Middleware-based request logging.
* Global exception handling.
* Dependency Injection.
* Repository Pattern.
* DTO-based request validation.
* Domain-level age calculation.
* Swagger integration for API testing.
* Validation for duplicate phone numbers and email addresses.
* Appointment status management using Enums.

---

## Project Structure

```text
HospitalManagementAPI
│
├── Controllers
├── Models
├── DTOs
├── Repositories
├── Services
├── Middleware
├── Exceptions
├── Data
├── appsettings.json
├── Program.cs
└── README.md
```

---

## Testing

The APIs are tested using:

* Swagger UI
* Postman

Request logging middleware is used to monitor API execution time and response status codes.

---

## Conclusion

The Hospital Appointment & Patient Management System successfully implements patient management, doctor management, appointment scheduling, and reporting functionalities using ASP.NET Core Web API, ADO.NET, and SQL Server.

The project follows industry-standard practices such as Layered Architecture, Dependency Injection, Middleware, Repository Pattern, and Stored Procedure-based database access. The system ensures data consistency, maintainability, scalability, and secure database operations while meeting all specified functional and technical requirements.
