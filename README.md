<div align="center">

<sub>IntroToCSharp_Zarate · Prelim Activity 01</sub>

# Codac Logistics Delivery & Fuel Auditor

Console-based fuel expense and delivery efficiency auditing for Codac Logistics.

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)
![Console App](https://img.shields.io/badge/Console%20App-1F2937?style=for-the-badge&logo=windowsterminal&logoColor=white)

**Kurt Russel B. Zarate** · BSIT 3.2

[Overview](#overview) · [Objectives](#objectives) · [Technical Requirements](#technical-requirements) · [Program Flow](#program-flow) · [Rating Logic](#efficiency-rating-logic) · [Structure](#project-structure) · [How to Run](#how-to-run)

</div>

## Overview

This project was developed for **Codac Logistics** to monitor the daily fuel expenses and delivery performance of a single vehicle over a 5-day work week.

It simulates a real-world logistics tracking tool used by delivery drivers and accounting departments to evaluate operational efficiency and budget compliance.

## Objectives

- **Collect** driver profile information
- **Validate** the weekly travel distance input
- **Record** daily fuel expenses using a 1D array
- **Calculate** total and average fuel consumption
- **Determine** the fuel efficiency rating
- **Compare** total fuel expenses against the weekly budget
- **Generate** an audit report

## Technical Requirements

This application demonstrates the following C# concepts:

| Category | Concept | Usage |
| :-- | :-- | :-- |
| **Data Types** | `string` | Driver's full name |
| | `double` | Total distance traveled |
| | `decimal` | Fuel budget and expenses, for financial accuracy |
| | `bool` | Budget status result |
| **Input / Output** | `Console.ReadLine()` | Reads user input |
| | String interpolation `$""` | Formats console output |
| **Validation** | `while` loop | Ensures total distance is between **1.0** and **5000.0** km, preventing invalid data from being processed |
| **Data Structure** | `decimal[]` | One-dimensional array storing fuel expenses for 5 working days |
| **Control Flow** | `for` loop | Processes the daily expenses |
| | `if` / `else` | Determines the fuel efficiency rating |

## Program Flow

```mermaid
flowchart TD
    A([Start]) --> B[/"Enter driver's full name"/]
    B --> C[/"Enter total distance traveled (km)"/]
    C --> D{"Distance between<br/>1.0 and 5000.0 km?"}
    D -- No --> C
    D -- Yes --> E[/"Enter fuel expense<br/>for each of the 5 days"/]
    E --> F["Compute total and average fuel spent"]
    F --> G["Efficiency = Distance ÷ Total Fuel"]
    G --> H{"Efficiency rating"}
    H -- "Above 15" --> I["High Efficiency"]
    H -- "10 to 15" --> J["Standard Efficiency"]
    H -- "Below 10" --> K["Low Efficiency / Maintenance Required"]
    I --> L["Compare total fuel vs weekly budget"]
    J --> L
    K --> L
    L --> M[/"Display audit report"/]
    M --> N([End])

    classDef good fill:#dcfce7,stroke:#16a34a,color:#14532d
    classDef mid fill:#fef9c3,stroke:#ca8a04,color:#713f12
    classDef bad fill:#fee2e2,stroke:#dc2626,color:#7f1d1d
    class I good
    class J mid
    class K bad
```

## Efficiency Rating Logic

Fuel efficiency is computed as:

$$
\text{Efficiency} = \frac{\text{Total Distance}}{\text{Total Fuel Spent}}
$$

| Rating | Condition |
| :-- | :-- |
| 🟢 **High Efficiency** | Efficiency `> 15` |
| 🟡 **Standard Efficiency** | Efficiency `≥ 10` and `≤ 15` |
| 🔴 **Low Efficiency / Maintenance Required** | Efficiency `< 10` |

### Budget Evaluation

The program compares **Total Fuel Spent** against the **Weekly Fuel Budget** and stores the outcome in a `bool`.

| Result | Meaning |
| :-- | :-- |
| `true` | Total fuel spent stayed within the weekly budget |
| `false` | Total fuel spent exceeded the weekly budget |

## Project Structure

```text
CodacLogistics.Delivery&FuelAuditor
├── Program.cs              # User interaction and output
├── Models
│   └── DriverProfile.cs    # Driver data storage
└── Services
    └── FuelService.cs      # Calculations and business logic
```

> [!NOTE]
> The project follows the **Separation of Concerns** principle. Data storage, business logic, and user interaction live in separate classes for better maintainability and scalability.

## How to Run

1. Open `CodacLogistics.Delivery&FuelAuditor.slnx` in **Visual Studio**.
2. Build the solution with <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>B</kbd>.
3. Run the program with <kbd>Ctrl</kbd> + <kbd>F5</kbd>.

> [!TIP]
> <kbd>Ctrl</kbd> + <kbd>F5</kbd> runs without debugging, which keeps the console window open after the audit report is shown.

## Learning Outcomes

- Proper use of primitive data types in C#
- Loop-based input validation
- Array processing techniques
- Financial computation using `decimal`
- Clean code organization using object-oriented principles
- Structured console output