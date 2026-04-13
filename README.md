# CV Task - Document Browser

## 📖 Overview
This is a desktop application built with WPF and .NET 8. It allows users to import documents and their respective items from CSV files,
stores them securely in a local SQLite database, and displays them in a user-friendly interface using the MVVM architectural pattern.

## ✨ Features
* **CSV Import:** Parses and imports structured data from `Documents.csv` and `DocumentItems.csv`.
* **Relational Database:** Stores data in a local SQLite database using Entity Framework Core (Code-First approach).
* **Master-Detail View:** Clicking on a document automatically displays its associated items.
* **Live Filtering:** Dynamic, real-time search functionality to filter documents by Type, Last Name, or City without querying the database.
* **Auto-Migration:** The database file is automatically generated and migrated upon the first launch.

## 🛠️ Tech Stack
* **Framework:** .NET 8.0 / WPF
* **Architecture:** MVVM (Model-View-ViewModel) via `CommunityToolkit.Mvvm`
* **Database & ORM:** SQLite + Entity Framework Core
* **CSV Parser:** `CsvHelper`

## 🚀 Getting Started

### Prerequisites
* [.NET 8.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) or later.
* Visual Studio 2022 (recommended).

### Installation & Running
1. Clone the repository:
   ```bash
   git clone [https://github.com/K-Korniak/profisys-cv-task.git](https://github.com/K-Korniak/profisys-cv-task.git)

2. **First Time May Require Second load**
