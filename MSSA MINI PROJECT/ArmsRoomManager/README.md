# ArmsRoom Manager

## Project Overview

ArmsRoom Manager is a desktop equipment accountability
application developed using C#, .NET, and Windows Forms.

The project was inspired by my experience as a Unit
Supply Specialist in the United States Army and developed
as part of the Microsoft Software & Systems Academy
(MSSA) Cloud Applications Development program.

## Objectives

- Simplify equipment inventory management.
- Track equipment availability and status.
- Maintain transaction history.
- Demonstrate object oriented programming principles.
- Provide a user friendly graphical interface.

## Features

- Add, update, delete, and search equipment records.
- Prevent duplicate asset IDs.
- Display inventory through a DataGridView.
- Monitor inventory using dashboard counters.
- Track available, issued, and maintenance statuses.
- Record inventory transaction history.
- Store equipment and transaction data using JSON.
- Display a customized Windows Forms interface.

## Technologies Used

- C#
- .NET 10
- Windows Forms
- Visual Studio
- Git and GitHub

## Object-Oriented Programming

This project demonstrates:

- Classes and objects
- Constructors and properties
- Abstraction
- Encapsulation
- Inheritance
- Polymorphism
- Method overriding
- Collections
- Enumerations
- Exception handling

## System Architecture

The application separates the user interface,
business logic, data models, and local storage.

- Presentation Layer: Windows Forms
- Business Logic: InventoryManager
- Model Layer: Equipment and Transaction classes

```mermaid
flowchart TD
    A[Windows Forms Interface] --> B[InventoryManager]
    B --> C[Equipment Models]
    B --> D[Transaction History]
    C --> E[JSON Storage]
    D --> E
```


## Installation

1. Clone or download the repository.
2. Open the project in Visual Studio.
3. Install the required .NET SDK if necessary.
4. Build the solution.
5. Press F5 to run the application.

## Future Enhancements

- Microsoft Graph API integration
- Microsoft Entra ID authentication
- SQL Server database integration
- QR code sign-out demonstration
- Cloud deployment

## Author

Sinedje Takoumbo Landry
<<<<<<< HEAD

=======
>>>>>>> 07c079c5a7c4806266ceb2d811d3a336203096f3
