# Volunteer Call Management System

A Windows desktop application for managing volunteers and service calls. The system supports administrator and volunteer workflows, tracks call assignments from opening through completion, and maintains volunteer, call, and assignment data through a configurable data-access layer.

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Architecture](#architecture)
- [Technology Stack](#technology-stack)
- [Repository Structure](#repository-structure)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Data Storage and Configuration](#data-storage-and-configuration)
- [Running the Application](#running-the-application)
- [Domain Model](#domain-model)

## Overview

The application is designed to coordinate volunteers who respond to community service requests. Administrators can manage volunteers and calls, monitor assignments and their statuses, and control system-time and simulation settings. Volunteers can sign in to view and manage their own details and handle assigned calls.

The project is implemented as a layered .NET solution with a WPF desktop interface, a business-logic layer, and interchangeable data-access implementations.

## Features

### Administrator workflow

- Authenticate users and distinguish between administrator and volunteer roles.
- Manage volunteer records and review volunteer activity.
- Create and manage service calls.
- Monitor calls, assignments, and call statuses.
- Track call deadlines and identify calls that are approaching their time limits.
- Use the system clock and simulator functionality to advance and simulate system activity.

### Volunteer workflow

- Sign in using a volunteer ID and password.
- View and update volunteer details.
- View available service calls and their details.
- Handle an active assignment, including completing or canceling a call.
- Configure a maximum service distance and a distance-calculation preference.

### Call and assignment tracking

The system models a call's lifecycle, including open, in-treatment, completed, and expired states. Assignment records connect volunteers to calls and preserve the assignment start time, end time, and termination status.

Supported service-call categories include meal preparation, companionship, technological assistance, home maintenance, and laundry preparation.

## Architecture

The solution follows a layered architecture:

| Layer | Project(s) | Responsibility |
|---|---|---|
| Presentation Layer (PL) | `PL` | WPF desktop application, login, administrator and volunteer user interfaces. |
| Business Logic Layer (BL) | `BL` | Application rules, validation, volunteer and call workflows, assignment handling, status calculation, and simulation helpers. |
| Data Access Layer | `DalFacade`, `DalList`, `DalXml` | Data-access contracts and interchangeable storage implementations. |
| Data Access Tests / Initialization | `DalTest`, `BlTest` | Data-access initialization and executable test projects. |
| Initial stage project | `Stage0` | Separate introductory project included in the solution. |

The data-access facade exposes operations for volunteers, calls, assignments, and configuration. The selected implementation is resolved through a factory using `xml/dal-config.xml`.

The repository includes two data-access implementations:

- **DalXml** — XML-file-based persistence.
- **DalList** — in-memory list-based storage.

The business-logic layer accesses the selected implementation through the shared DAL interfaces rather than depending directly on a specific storage implementation.

## Technology Stack

- **C#**
- **.NET 8**
- **WPF (Windows Presentation Foundation)** for the desktop user interface
- **XAML** for UI layouts and data binding
- **XML** for configuration and file-based data storage
- **NuGet** for dependency management

Packages explicitly referenced by the project files include:

- Microsoft.EntityFrameworkCore 9.0.1
- Newtonsoft.Json 13.0.3
- RestSharp 112.1.0
- System.Diagnostics.DiagnosticSource 9.0.1
- System.Net.Http 4.3.4

## Repository Structure

```text
.
├── dotNet5785_0512_4482.sln
├── Stage0/
│   └── Stage0.csproj
├── DalFacade/
│   ├── DalFacade.csproj
│   ├── DalApi/
│   └── DO/
├── DalList/
│   └── DalList.csproj
├── DalXml/
│   └── DalXml.csproj
├── DalTest/
│   └── DalTest.csproj
├── BL/
│   └── BL.csproj
├── BlTest/
│   └── BlTest.csproj
├── PL/
│   ├── PL.csproj
│   ├── App.xaml
│   └── Volunteer/
├── xml/
│   ├── dal-config.xml
│   ├── data-config.xml
│   ├── volunteers.xml
│   ├── calls.xml
│   └── assignments.xml
└── README.md
```

## Prerequisites

- Windows (the presentation project targets `net8.0-windows` and uses WPF).
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
- [Visual Studio 2022](https://visualstudio.microsoft.com/) with the **.NET desktop development** workload, or another compatible .NET development environment with Windows Desktop support.

## Getting Started

1. Clone the repository:

   ```bash
   git clone https://github.com/tamarklein05/dotNet5785_0512_4482.git
   ```

2. Open the solution in Visual Studio:

   ```text
   dotNet5785_0512_4482.sln
   ```

3. Restore NuGet dependencies. From the repository root, run:

   ```bash
   dotnet restore dotNet5785_0512_4482.sln
   ```

4. Build the solution:

   ```bash
   dotnet build dotNet5785_0512_4482.sln
   ```

5. Set `PL` as the startup project in Visual Studio to launch the desktop application.

## Data Storage and Configuration

The data-access implementation is selected in `xml/dal-config.xml`:

```xml
<?xml version="1.0" encoding="utf-8"?>
<config>
  <dal>xml</dal>
  <dal-packages>
    <list>DalList</list>
    <xml>DalXml</xml>
  </dal-packages>
</config>
```

The current configuration selects **DalXml**. The repository also contains a **DalList** implementation for in-memory storage. The factory uses the configured implementation name and the package mapping to load the corresponding DAL implementation.

The `xml` directory contains the XML data files for volunteers, calls, assignments, and system configuration. The system configuration includes values such as the next entity IDs, the application clock, and the risk-range duration.

> **Note:** Keep the XML files and configuration files in the locations expected by the application. If you move the project or change the startup configuration, verify that the application can still locate these files.

## Running the Application

The main desktop application is the `PL` WPF project. In Visual Studio:

1. Open `dotNet5785_0512_4482.sln`.
2. In Solution Explorer, right-click `PL`.
3. Select **Set as Startup Project**.
4. Run the solution with **F5** or **Start Without Debugging**.

The application opens with the login window. After successful authentication, the interface shown depends on the user's role.

You can also try launching the WPF project from a Windows terminal:

```bash
dotnet run --project PL/PL.csproj
```

## Domain Model

The core domain entities are:

- **Volunteer** — identity and contact information, role, active status, location coordinates, and service-distance preferences.
- **Call** — service type, description, address and coordinates, opening time, and optional deadline.
- **Assignment** — the relationship between a volunteer and a call, including start and end times and the reason the assignment ended.

Call types include:

- Meal preparation
- Providing companionship
- Technological help
- Home maintenance
- Laundry preparation

Assignment termination statuses include treated, self-canceled, manager-canceled, and expired.

---

This project was developed as part of the .NET coursework for the 5785 academic year.
