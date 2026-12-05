# 🏥 Clinic System — Demo Version

> A demo Windows Forms clinic management system built with **C#**, **.NET Framework 4.8** and **SQL Server**.

[C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)
[.NET Framework](https://img.shields.io/badge/.NET_Framework-4.8-512BD4?style=flat&logo=dotnet&logoColor=white)
[WinForms](https://img.shields.io/badge/UI-Windows_Forms-0078D4?style=flat)
[SQL Server](https://img.shields.io/badge/Database-SQL_Server-CC2927?style=flat&logo=microsoftsqlserver&logoColor=white)
[Architecture](https://img.shields.io/badge/Architecture-3--Layer-orange?style=flat)
[Status](https://img.shields.io/badge/Status-Demo_Only-yellow?style=flat)

---

## 📖 About

This project was written in **late 2025**, as a learning / portfolio project. It is just a **demo version** and it is **unfinished**.

> Just a small note: it has some bugs and it is not secure, so please don't use it as a real production healthcare system.

### Feel free to take it and continue it

If you like this project, feel free to take it and continue developing it in your own way. It is shared as-is, as a starting point for anyone who wants to learn from it or build on top of it.

---

## ✨ What Is In The Demo

### 👨‍⚕️ Doctors
- Add / edit doctor records
- Link doctor to person information
- View and search doctors

### 🧑‍🤝‍🧑 Patients
- Add / edit patient records
- Link patient to person information
- Search patient records

### 📅 Appointments
- Create new appointments
- Edit appointments
- Manage appointment status (e.g. booked / completed / cancelled)
- View appointments for a specific doctor / patient

### 📋 Medical Records
- Create medical records for patients
- Edit / view medical records
- Link records to patient, doctor and appointment

### 🔍 Search & UI
- Separate input forms for each entity
- Search result controls
- Main dashboard

---

## 🛠️ Tech Stack

| Technology | Usage |
| :--- | :--- |
| **C#** | Main programming language |
| **.NET Framework 4.8** | Framework |
| **Windows Forms (WinForms)** | User interface |
| **SQL Server** | Database |
| **ADO.NET** | Data access |
| **3-Layer Architecture** | Separation of UI / Business / Data |
| **Guna UI2, MaterialSkin, MetroFramework, ReaLTaiizor, Siticone** | UI libraries |

---

## 📁 Project Structure

```
ClinicSystem_DemoVersion/
│
├── Clinic_System_App/        # UI Layer - Windows Forms
│   ├── Main Dashboard
│   ├── Patient Add/Edit Forms
│   ├── Doctor Add/Edit Forms
│   ├── Appointment Add/Edit Forms
│   ├── Medical Record Forms
│   ├── Search Result Controls
│   └── Resources
│
├── Clinic_Business_Layer/    # Business Layer
│   ├── clsPerson.cs
│   ├── clsPatient.cs
│   ├── clsDoctor.cs
│   ├── clsAppointment.cs
│   ├── clsMedicalRecord.cs
│   └── Enums (Save, Delete, Appointment Status...)
│
├── Clinic_Data_Layer/        # Data Layer (ADO.NET)
│   ├── clsPersonData.cs
│   ├── clsPatientData.cs
│   ├── clsDoctorData.cs
│   ├── clsAppointmentData.cs
│   ├── clsMedicalRecordData.cs
│   └── clsClinicDataSettings.cs
│
└── .gitignore
```

### How The Layers Work

```
UI (WinForms)  →  Business Layer (clsPatient, clsDoctor...)  →  Data Layer (ADO.NET)  →  SQL Server
```

- **UI:** Only displays data and receives user input, no business logic.
- **Business Layer:** Domain classes, enums and business rules (Save / Delete / Validation).
- **Data Layer:** ADO.NET classes responsible for database operations.

---

## ⚙️ Requirements

- Windows OS
- Visual Studio 2017 or later (2019 / 2022 recommended)
- .NET Framework 4.8
- SQL Server
- SQL Server Management Studio (SSMS) — optional but recommended

---

## 🚀 Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/ahmedhicazi/ClinicSystem_DemoVersion.git
cd ClinicSystem_DemoVersion
```

### 2. Open the solution in Visual Studio

Open:
```
Clinic_System_App/Clinic_System_App.sln
```

### 3. Restore packages / references

This project uses external UI libraries like Guna UI2, MaterialSkin and others.
If Visual Studio shows `unresolved reference` errors:

- Run `Restore NuGet Packages`
- Or reinstall the missing packages from NuGet Package Manager

### 4. Build & Run

- Set `Clinic_System_App` as the **Startup Project**
- Press `F5` or `Start` in Visual Studio

---

## 💡 What You Can Develop In It

If you take this project and want to continue it, here are some friendly ideas:

- Add a login system and roles (Admin / Doctor / Receptionist)
- Move connection settings to `App.config` instead of a hardcoded string
- Improve search and filtering in tables
- Add reports and printing (e.g. today's appointments report)
- Add stronger validation in input forms
- Fix the vulnerabilities and make it more secure
- Migrate the project to .NET 8 + WPF / MAUI (a modern version)

Take it and build it the way you like. This is just a starting point, a demo version only.

---

## 📄 License

No license has been added to this repository yet. No reuse or distribution rights should be assumed until a license is specified.

---

## 👨‍💻 Author

**Ahmed Hicazi**

Full Stack Desktop Developer

- Website: https://ahmedhicazi.github.io/
- GitHub: [@ahmedhicazi](https://github.com/ahmedhicazi)
- Project: [ClinicSystem_DemoVersion](https://github.com/ahmedhicazi/ClinicSystem_DemoVersion)
