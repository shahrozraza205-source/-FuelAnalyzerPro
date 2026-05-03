# ⛽ FuelAnalyzer Pro

> A **Fuel Consumption Analyzer** desktop application built with **C# WinForms** and **MySQL** database backend. Features a fully animated dark-mode UI with real-time dashboard, charts, and multi-vehicle tracking.

---

## 🖥️ Preview

| Dashboard | Fuel Records | Analytics |
|-----------|-------------|-----------|
| Live stat cards | Refuel log with costs | Monthly bar + line chart |

---

## ✨ Features

- 🚗 **Vehicle Management** — Add, update, delete vehicles (Petrol / Diesel / CNG / Electric)
- ⛽ **Fuel Records** — Log every refuel: date, litres, PKR/litre, odometer
- 🗺️ **Trip Log** — Record trips, auto-calculate distance & km/L efficiency
- 📊 **Dashboard** — Live cards: Total Fuel, Total Spent, Vehicle Count, Avg Km/L
- 📈 **Analytics** — Monthly fuel & cost charts per vehicle per year
- 🌙 **Animated Dark UI** — Custom painted sidebar, hover effects, accent cards

---

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-----------|
| Language | C# (.NET 6) |
| UI Framework | Windows Forms (WinForms) |
| Database | MySQL 8.x |
| DB Connector | MySql.Data (NuGet) |
| Architecture | 3-Layer: BL / DL / UI |
| Charts | System.Windows.Forms.DataVisualization |
| IDE | Visual Studio 2022 |

---

## 📁 Project Structure

```
FuelAnalyzerPro/
├── Program.cs                  ← Entry point (DB connection check)
├── FuelAnalyzer.csproj         ← Project + NuGet config
├── UI/
│   └── MainForm.cs             ← Full animated WinForms dashboard
├── BL/
│   └── BusinessLogic.cs        ← Models + validation + analytics
├── DL/
│   ├── DatabaseHelper.cs       ← MySQL connection & query helpers
│   └── DataOperations.cs       ← VehicleDL, FuelRecordDL, TripDL
└── Database/
    └── FuelAnalyzer_DB.sql     ← Complete MySQL schema + sample data
```

---

## 🚀 Setup & Installation

### Prerequisites
- [Visual Studio 2022](https://visualstudio.microsoft.com/) with **.NET Desktop** workload
- [XAMPP](https://www.apachefriends.org/) or MySQL Server 8.x
- MySQL Connector — auto-installed via NuGet

### Step 1 — Create Database
1. Start XAMPP → Start **MySQL**
2. Open **phpMyAdmin** → `http://localhost/phpmyadmin`
3. Click **SQL** tab → paste contents of `Database/FuelAnalyzer_DB.sql` → **Go**

### Step 2 — Open in Visual Studio
```bash
# Clone the repo
git clone https://github.com/YOUR_USERNAME/FuelAnalyzerPro.git

# Open in Visual Studio
# File → Open → Project → FuelAnalyzer.csproj
```

### Step 3 — Configure Connection
In `DL/DatabaseHelper.cs` line 13, update your MySQL password:
```csharp
private static string connectionString =
    "Server=localhost;Database=FuelAnalyzerDB;Uid=root;Pwd=YOUR_PASSWORD;";
```
> Default XAMPP has no password — leave `Pwd=` empty.

### Step 4 — Run
Press **F5** in Visual Studio. The app tests the DB connection on startup and shows a helpful error if it can't connect.

---

## 📦 Build .EXE (Standalone)

```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

Output: `bin/Release/net6.0-windows/win-x64/publish/FuelAnalyzerPro.exe`

Share this single `.exe` file — no installation needed on target machine!

---

## 🗄️ Database Schema

### Tables
| Table | Description |
|-------|-------------|
| `Vehicles` | Vehicle name, owner, fuel type, tank capacity |
| `FuelRecords` | Every refuel event with cost calculation |
| `Trips` | Trip log with auto-computed distance & efficiency |

### Views
| View | Description |
|------|-------------|
| `vw_VehicleSummary` | Aggregated stats per vehicle |
| `vw_TripMileage` | Km/L computed per trip |

### Stored Procedures
| Procedure | Description |
|-----------|-------------|
| `sp_AddFuelRecord` | Insert refuel with auto total cost |
| `sp_MonthlyReport` | Monthly fuel & spend summary |

---

## 👨‍💻 Author

**Muhammad Shahroz Raza **
- 🎓 Data Science Student — University of Engineering & Technology (UET) Lahore
- 📧 GitHub: [@shahrozraza205-source](https://github.com/shahrozraza205-source)

---

## 📄 License

This project is open-source under the [MIT License](LICENSE).

---

> ⭐ If you found this useful, give it a star!
