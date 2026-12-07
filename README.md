<div align="center">

<sub>IntroToCSharp_Zarate · Prelim Activity 01</sub>

# Codac Logistics Delivery & Fuel Auditor

Console-based fuel expense and delivery efficiency auditing for Codac Logistics.

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)
![Console App](https://img.shields.io/badge/Console%20App-1F2937?style=for-the-badge&logo=windowsterminal&logoColor=white)

**Kurt Russel B. Zarate** · BSIT 3.2

[Overview](#overview) · [Objectives](#objectives) · [Technical Requirements](#technical-requirements) · [Program Flow](#program-flow) · [Rating Logic](#efficiency-rating-logic) · [Input Rules](#input-rules) · [Structure](#project-structure) · [How to Run](#how-to-run)

</div>

## Overview

This project was developed for **Codac Logistics** to monitor the daily fuel expenses and delivery performance of a single vehicle over a 5-day work week.

It simulates a real-world logistics tracking tool used by delivery drivers and accounting departments to evaluate operational efficiency and budget compliance.

## Objectives

- **Collect** driver profile information
- **Validate** every input (name, budget, distance and daily expenses)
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
| | `TryParse` | Converts typed text to numbers without crashing on invalid input |
| | String interpolation `$""` | Formats console output |
| **Validation** | `while` loop | Asks again until each value is valid, including a total distance between **1.0** and **5000.0** km, so invalid data is never processed |
| **Data Structure** | `decimal[]` | One-dimensional array storing fuel expenses for 5 working days |
| **Control Flow** | `for` loop | Processes the daily expenses |
| | `if` / `else` | Determines the fuel efficiency rating and budget status |

## Program Flow

```mermaid
flowchart TD
    A([Start]) --> B[/"Enter driver's full name"/]
    B --> B2[/"Enter weekly fuel budget (PHP)"/]
    B2 --> C[/"Enter total distance traveled (km)"/]
    C --> D{"Distance between<br/>1.0 and 5000.0 km?"}
    D -- No --> C
    D -- Yes --> E[/"Enter fuel expense<br/>for each of the 5 days"/]
    E --> F["Compute total and average fuel spent"]
    F --> F2{"Total fuel<br/>greater than 0?"}
    F2 -- No --> O["Not Rated"]
    F2 -- Yes --> G["Efficiency = Distance ÷ Total Fuel"]
    G --> H{"Efficiency rating"}
    H -- "Above 15" --> I["High Efficiency"]
    H -- "10 to 15" --> J["Standard Efficiency"]
    H -- "Below 10" --> K["Low Efficiency / Maintenance Required"]
    I --> L["Compare total fuel vs weekly budget"]
    J --> L
    K --> L
    O --> L
    L --> M[/"Display audit report"/]
    M --> N([End])

    classDef good fill:#dcfce7,stroke:#16a34a,color:#14532d
    classDef mid fill:#fef9c3,stroke:#ca8a04,color:#713f12
    classDef bad fill:#fee2e2,stroke:#dc2626,color:#7f1d1d
    class I good
    class J mid
    class O mid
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
| 🟡 **Not Rated / No Fuel Expenses Recorded** | Total fuel spent is `0`, so efficiency cannot be computed (no division by zero) |

> [!NOTE]
> Efficiency is measured in **kilometers per peso spent**, as specified for this activity.

### Budget Evaluation

The program compares **Total Fuel Spent** against the **Weekly Fuel Budget** and stores the outcome in a `bool`.

| Result | Meaning | Report shows |
| :-- | :-- | :-- |
| `true` | Total fuel spent stayed within the weekly budget (spending exactly the budget counts as within) | 🟢 **Within Budget** and the amount remaining |
| `false` | Total fuel spent exceeded the weekly budget | 🔴 **Over Budget** and the amount over |

The report also shows what percentage of the weekly budget was used.

## Input Rules

Every value is checked as it is typed. Invalid input shows a short error and the same question is asked again, so the program never crashes on bad input.

| Field | Accepted values |
| :-- | :-- |
| Driver full name | Required, up to 60 characters, must contain letters. Extra spaces are removed. |
| Weekly fuel budget | PHP 0.01 to PHP 1,000,000.00, up to 2 decimal places |
| Total distance traveled | 1 to 5,000 km |
| Daily fuel expense | PHP 0.00 to PHP 1,000,000.00, up to 2 decimal places (use `0` for a day without refueling) |

- Numbers use a **period** for decimals. Commas are optional thousands separators: `1,250.50` and `1250.50` are both accepted.
- Ambiguous input such as `100,50` is rejected instead of being read as `10050`. The same rules apply on every PC, whatever its region settings.
- If the input stream is closed early (<kbd>Ctrl</kbd> + <kbd>Z</kbd> on Windows, <kbd>Ctrl</kbd> + <kbd>D</kbd> on macOS/Linux), the program stops with a message instead of crashing.

### Console Display

- Results are color-coded (green, amber, red) and always labeled in text, so color is never the only signal.
- Colors turn off automatically when output is redirected to a file, or when the `NO_COLOR` environment variable is set.

## Project Structure

```text
CodacLogistics.Delivery&FuelAuditor
├── Program.cs                # User interaction and output
├── Models
│   ├── DriverProfile.cs      # Driver data storage
│   └── EfficiencyRating.cs   # Possible efficiency results
├── Services
│   ├── FuelService.cs        # Calculations and business logic
│   └── InputParser.cs        # Safe, region-independent number parsing
└── UI
    └── ConsoleStyle.cs       # Colors, layout and bar chart
```

> [!NOTE]
> The project follows the **Separation of Concerns** principle. Data storage, business logic, input parsing, and console styling live in separate classes for better maintainability and scalability.

## How to Run

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

### Visual Studio

1. Open `CodacLogistics.Delivery&FuelAuditor.slnx` in **Visual Studio**.
2. Build the solution with <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>B</kbd>.
3. Run the program with <kbd>Ctrl</kbd> + <kbd>F5</kbd>.

> [!TIP]
> <kbd>Ctrl</kbd> + <kbd>F5</kbd> runs without debugging, which keeps the console window open after the audit report is shown.

### .NET CLI

```bash
cd "CodacLogistics.Delivery&FuelAuditor"
dotnet build "CodacLogistics.Delivery&FuelAuditor.slnx"
dotnet run --project "CodacLogistics.Delivery&FuelAuditor/CodacLogistics.Delivery&FuelAuditor.csproj"
```

> [!TIP]
> The box-drawing and bar-chart characters display best in **Windows Terminal**, the default terminal on Windows 11. Older console windows that use raster fonts may show some of them as `?`.

## Learning Outcomes

- Proper use of primitive data types in C#
- Loop-based input validation with `TryParse`
- Array processing techniques
- Financial computation using `decimal`
- Clean code organization using object-oriented principles
- Structured console output
