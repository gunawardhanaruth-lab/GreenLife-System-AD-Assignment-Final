GreenLife Organic Store Management System
Project Overview
The GreenLife Organic Store Management System is a desktop-based application developed using C# (.NET Windows Forms) and SQL Server.
The system is designed to manage the daily operations of an organic store by supporting two main user roles:
Administrator
Customer
It provides functionalities such as product management, customer management, order processing, reporting, and stock monitoring.

Objectives
The main objective of this system is to:
Digitize store management processes
Improve order tracking and reporting
Maintain accurate product stock levels
Provide a structured and user-friendly interface
Apply Object-Oriented Programming (OOP) concepts in a real-world application

Technologies Used
Programming Language: C#
Framework: .NET Framework (Windows Forms)
Database: Microsoft SQL Server
IDE: Visual Studio 2022
Database Tool: SQL Server Management Studio (SSMS)
Version Control: Git & GitHub

User Roles and Features
Admin Features
Secure login authentication
Add, update, and delete products
Manage product categories
View customer details
Update order status (Pending / Shipped / Delivered)
Generate sales and stock reports
View dashboard statistics
Low-stock notifications

Customer Features
Register and login
Search products (by name, category, price range)
Add items to shopping cart
Place orders
Track order status
Manage profile information

System Design
The system is designed using:
Wireframes
UML Class Diagrams
ER Diagram (ERD)
Sequence Diagrams
Activity Diagrams
Flowcharts
The architecture follows a layered structure:
Presentation Layer (Windows Forms)
Business Logic Layer (Classes & Services)
Data Access Layer (Database operations)
The system implements core Object-Oriented Programming (OOP) principles such as:
Inheritance
Encapsulation
Class-based object management

Search Implementation
The system uses:
Iterative Linear Search (manual filtering)
LINQ-based in-memory search
SQL LIKE operator for database-level filtering
This hybrid approach improves efficiency and scalability.

Database
The system uses SQL Server with:
Primary Keys
Foreign Key relationships
Structured relational tables
Data validation through constraints
The database script is included in this repository.

How to Run the Project
Clone the repository
Open the .sln file in Visual Studio 2022
Restore NuGet packages (if required)
Execute the database script in SQL Server Management Studio
Update connection string in App.config (if needed)
Build and run the application

Academic Purpose
This project was developed as part of an academic assignment to demonstrate:
Software architecture planning
Object-Oriented Programming implementation
Database integration
Search algorithm application
Version control using GitHub

Author

Ruth Gunaeardhana
Undergraduate – Software Developer
