# Clinic System Demo

A demonstration Windows Forms clinic management application built with C# and SQL Server. This project was originally written about a year ago and is shared as a demo version.

## Overview

The application provides a layered structure for managing the main operations of a small clinic:

- Patient records
- Doctor records
- Appointments
- Medical records
- Person and contact information
- Search and data entry interfaces

## Features

- Add and edit patients
- Add and edit doctors
- Schedule and update appointments
- Manage appointment status
- Create and maintain medical records
- Search through clinic records
- Separate UI, business logic, and data access layers

## Technology Stack

- **Language:** C#
- **Framework:** .NET Framework 4.8
- **UI:** Windows Forms
- **Database:** SQL Server
- **Data Access:** ADO.NET
- **Architecture:** 3-layer architecture
- **UI Libraries:** Guna UI2, MaterialSkin, MetroFramework, ReaLTaiizor, and Siticone

## Project Structure

```text
ClinicSystem_DemoVersion/
├── Clinic_System_App/       # Windows Forms user interface
├── Clinic_Business_Layer/   # Business entities and rules
├── Clinic_Data_Layer/       # Database access classes
└── .gitignore
```

### Application Layer

Contains the WinForms interface, including:

- Main dashboard
- Patient add/edit forms
- Doctor add/edit forms
- Appointment add/edit forms
- Medical record forms
- Search result controls
- Application resources

### Business Layer

Contains the domain classes and shared enums:

- `clsPerson`
- `clsPatient`
- `clsDoctor`
- `clsAppointment`
- `clsMedicalRecord`
- Save, delete, and appointment status enums

### Data Layer

Contains ADO.NET classes responsible for database operations:

- `clsPersonData`
- `clsPatientData`
- `clsDoctorData`
- `clsAppointmentData`
- `clsMedicalRecordData`
- Database connection settings

## Requirements

- Windows operating system
- Visual Studio 2017 or later
- .NET Framework 4.8
- SQL Server
- SQL Server Management Studio, optionally

## Setup

### 1. Clone the repository

```bash
git clone https://github.com/ahmedhicazi/ClinicSystem_DemoVersion.git
cd ClinicSystem_DemoVersion
```

### 2. Open the solution

Open:

```text
Clinic_System_App/Clinic_System_App.sln
```

### 3. Restore references

Make sure the required UI and framework references are available. The project currently references several local NuGet or third-party library paths, so restore or reinstall missing dependencies if Visual Studio reports unresolved references.

### 4. Configure the database

Open:

```text
Clinic_Data_Layer/clsClinicDataSettings.cs
```

Replace the placeholder connection string with a valid SQL Server connection string:

```csharp
public static readonly string connetionString =
    @"Server=YOUR_SERVER;Database=YOUR_DATABASE;Trusted_Connection=True;";
```

Create the required SQL Server database objects, tables, and stored procedures according to the queries used by the data-layer classes.

### 5. Build and run

Set `Clinic_System_App` as the startup project, then build and run the application in Visual Studio.

## Demo Notes

This repository is a demo version created by the author as a learning and portfolio project. It is not intended to be used as a production healthcare system. The database connection in the source is only a placeholder and must be configured before use.

## Security Notice

Do not use real patient or medical data with this demo unless appropriate security, privacy, authentication, and regulatory requirements are implemented.

## Contributing

Contributions, suggestions, and improvements are welcome. Please open an issue or submit a pull request.

## License

No license has been added to this repository yet. No reuse or distribution rights should be assumed until a license is specified.

## Author

Created by [Ahmed Hicazi](https://github.com/ahmedhicazi)
