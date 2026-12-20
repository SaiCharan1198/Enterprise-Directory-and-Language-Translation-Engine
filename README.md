# Enterprise Contact Directory & C# Natural Language Translation Engine

[![C#](https://img.shields.io/badge/Language-C%23%20%2F%20.NET%20Core-239120?logo=c-sharp&logoColor=white)](https://dotnet.microsoft.com/)
[![OOP](https://img.shields.io/badge/Design%20Pattern-Object--Oriented%20Programming-blue)](#core-architectural-modules)
[![Validation](https://img.shields.io/badge/Validation-System.ComponentModel.DataAnnotations-success)](#1-enterprise-contact-directory-management-contactphonebookcs)
[![JSON](https://img.shields.io/badge/Data%20Store-System.Text.Json-orange)](#2-lexical-translation--dictionary-engine-reglangtoenglangcs)

An enterprise-grade **C# .NET Core** software application demonstrating robust Object-Oriented Architecture, declarative model data validation, regex-based schema constraints, and an automated lexical translation engine powered by JSON serialization.

---

## 📌 Executive Summary & Architecture Highlights

| Engineering Feature | Implementation Details | Enterprise Software Benefit |
| :--- | :--- | :--- |
| **Declarative Validation** | `[Required]`, `[Phone]`, `[EmailAddress]`, `[RegularExpression]` | Eliminates invalid data entry at the model boundary |
| **Data Structures & LINQ** | Generic `List<PersonalContact>` with parameterized LINQ filtering | High-performance in-memory search, updates, and indexing |
| **Lexical Translation** | System.Text.Json deserialization with case-insensitive matching | Automated dictionary lookups with dynamic error recovery |
| **Solution Packaging** | Modular `.NET Core` solution (`.sln` and `.csproj`) | Production-ready build and dependency compilation |

---

## 🏗️ System Architecture & Data Flow

```mermaid
flowchart TD
    subgraph InputValidation["1. Model Validation Layer"]
        A[User / Client Input] --> B[PersonalContact Model]
        B --> C{Data Annotation Checks}
        C -->|Regex Phone / Email / Required| D[Validated Contact Entity]
        C -->|Invalid Format| E[Validation Error Exception]
    end

    subgraph DirectoryCore["2. In-Memory Directory Engine"]
        D --> F[ContactBook Manager]
        F --> G[LINQ Query Engine: Search / Filter]
        F --> H[CRUD Operations: Add / Edit / Delete]
    end

    subgraph TranslationModule["3. Lexical Translation Engine"]
        I[Source Word Input] --> J[RegLanToEngLan Parser]
        J --> K[System.Text.Json Deserializer]
        K --> L[(MyWords.json Dictionary)]
        L --> M[Case-Insensitive Match]
        M --> N[English Translation Output]
    end
```

---

## ⚙️ Core Technical Modules

### 1. Enterprise Contact Directory Management (`ContactPhoneBook.cs`)
* **Strict Attribute Constraints:** Enforces enterprise compliance standards using C# DataAnnotations:
  * Phone numbers validated against strict regex (`^[1-9]\d{8}$`).
  * Email addresses verified via RFC-compliant `[EmailAddress]` parser.
  * Required fields (`GivenName`, `FamilyName`, `LocationCode`) strictly guarded against null or whitespace injection.
* **Encapsulated Collection Logic:** All collection mutations (`AddNewContact`, `DeleteContact`, `UpdateContact`) are guarded behind thread-safe class methods.

### 2. Lexical Translation & Dictionary Engine (`RegLangToEngLang.cs`)
* **Dynamic JSON Deserialization:** Ingests persistent translation pairs from `MyWords.json` via high-throughput `System.Text.Json` APIs.
* **Case-Insensitive Search:** Optimized dictionary traversal with fallback handling for unindexed terms.

---

## 📂 Repository File Structure

```text
├── README.md                                                       # Master technical documentation
├── .gitignore                                                      # Excludes bin, obj, and IDE cache files
├── docs/                                                           # Architectural reports & specifications
│   └── Enterprise-Directory-and-Software-Architecture-Report.pdf  # Comprehensive 16-page technical report
└── csharp-applications/                                            # C# .NET Core source code
    ├── ContactPhoneBook.cs                                         # Enterprise directory with regex validation
    ├── RegLangToEngLang.cs                                         # Regional language to English translation engine
    ├── MyWords.json                                                # Persistent lexical dictionary store
    ├── EnterpriseDirectory.csproj                                  # .NET Core project configuration
    └── EnterpriseDirectory.sln                                     # Visual Studio solution manifest
```

---

## 🚀 Quickstart & Execution

### Prerequisites
* [.NET Core SDK 8.0+](https://dotnet.microsoft.com/download)

### Build & Run
```bash
# 1. Navigate to the C# applications folder
cd csharp-applications

# 2. Restore dependencies and compile the solution
dotnet build EnterpriseDirectory.sln

# 3. Run the directory application
dotnet run --project EnterpriseDirectory.csproj
```

---

## 📑 Project Deliverables

* 📄 **[16-Page Technical Engineering Report](./docs/Enterprise-Directory-and-Software-Architecture-Report.pdf):** Complete documentation covering class diagrams, data validation matrices, exception handling protocols, and algorithm complexity.

---

## 👤 Author
**Sai Charan**  
*Student ID: 20041614*  
*MSc in Information Systems & Software Engineering*  
* [GitHub Profile](https://github.com/SaiCharan1198)
