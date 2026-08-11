# 🏥 Clinic Management System

A professional, enterprise-grade Clinic Management System built with **.NET 10**. Designed with a focus on maintainability and scalability, the system utilizes advanced design patterns and a strictly layered architecture to manage complex healthcare workflows.

## 🛠 Advanced Tech Stack & Architecture
*   **Backend**: .NET 8, ASP.NET Core MVC.
*   **Architecture**: Layered Architecture (BLL, DAL, PL), Dependency Injection, Repository & Unit of Work Patterns.
*   **Design Patterns**: 
    *   **Specification Pattern**: Implemented to encapsulate complex query logic and promote cleaner service layers.
    *   **Generic Repository**: For decoupled and reusable data access.
*   **Database**: SQL Server with Entity Framework Core (Code-First).
*   **Identity & Security**: ASP.NET Identity with Role-Based Access Control and modular Area routing.
*   **Data Mapping**: AutoMapper for efficient DTO/ViewModel transformations.

## ✨ Key Technical Features
*   **Modular Area Architecture**: The system is segmented into distinct Areas (`Admin`, `Doctor`, `Patient`, `Guest`), allowing for tailored user experiences and secure routing.
*   **Clean Specification Pattern**: Decouples business rules from data retrieval, enabling highly dynamic and testable database queries.
*   **Professional Workflow**: Comprehensive management of appointments, medical records, and prescriptions with a focus on data consistency and integrity.
*   **Robust Service Layer**: Business logic is isolated within the BLL using dedicated services, promoting loose coupling and clean code principles.

## 🏗 System Structure
The project is structured to adhere to clean code principles:
*   **DAL**: Persistence layer containing `DbContext`, Generic Repositories, and Specification implementations.
*   **BLL**: Core logic layer containing `Services` and AutoMapper profiles.
*   **PL**: Presentation Layer, utilizing Areas, Controllers, and Views with integrated Identity.

## 👨‍💻 Developed By
**Ahmed Farag**  
*Software Engineer | CS Graduate (First Class Honours)*

---
*Built with passion and adherence to clean code standards.*
