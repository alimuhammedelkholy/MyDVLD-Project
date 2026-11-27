# DVLD - Driving & Vehicle License Department System

A desktop management system built with C# and .NET to streamline the operations of a Driving & Vehicle License Department, including applicant registration, driving license issuance, renewals, replacements, test scheduling, and fee processing.

## Features

- **People Management:** Add, update, delete, and search personal records with national ID validation and photo attachments.
- **User & Role Management:** Secure login authentication, password management, and user permission controls.
- **License Applications:**
  - New Local Driving License applications (Class 1 to Class 7)
  - International Driving License issuance
  - License Renewal & Replacement (Lost or Damaged)
  - Release Detained Licenses
- **Testing & Scheduling:** Manage Vision, Written (Theory), and Street (Practical) test appointments and results.
- **Detain & Release Management:** Track detained licenses, fines, and release workflows.

## Architecture & Technologies

- **Language:** C#
- **Framework:** .NET Framework / Windows Forms (WinForms)
- **Database:** Microsoft SQL Server (ADO.NET)
- **Architecture:** 3-Tier Architecture (Presentation Layer, Business Logic Layer, Data Access Layer)

## Getting Started

### Prerequisites

- Visual Studio 2019 or later (with the *.NET desktop development* workload)
- Microsoft SQL Server & SQL Server Management Studio (SSMS)

### Installation

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/your-username/MyDVLD-Project.git](https://github.com/your-username/MyDVLD-Project.git)
   cd MyDVLD-Project