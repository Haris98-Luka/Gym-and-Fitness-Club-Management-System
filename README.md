# 🏋️ Gym & Fitness Club Management System

<p align="center">
  <strong>A Desktop-Based Gym Management Solution</strong>
  <br>
  Manage members, trainers, memberships, payments, attendance, and gym operations in one place.
</p>

<p align="center">
  ![C#](https://img.shields.io/badge/C%23-68217A?style=for-the-badge&logo=csharp&logoColor=white)
  ![.NET](https://img.shields.io/badge/.NET-Windows_Forms-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
  ![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
  ![Platform](https://img.shields.io/badge/Platform-Windows-0078D4?style=for-the-badge&logo=windows&logoColor=white)
</p>

---

## 📌 About The Project

The **Gym & Fitness Club Management System** is a desktop application developed to simplify and organize everyday gym operations.

It provides a centralized system for managing gym members, trainers, membership plans, fee records, attendance, equipment, and fitness classes.

Built using **C# Windows Forms** with **Microsoft SQL Server**, the application combines an interactive graphical interface with a relational database to make gym administration more efficient and organized.
## 📸 Screenshots

### Login Page
![Login Page](login.png)

### Dashboard
![Dashboard](dashboard.png)
## ✨ Key Features

- **Login System** – Secure entry point to the application.
- **Dashboard** – Centralized interface for navigating gym management operations.
- **Member Management** – Maintain and manage gym member records.
- **Membership Plans** – Organize membership packages, durations, and prices.
- **Trainer Management** – Maintain trainer information and specializations.
- **Fee Management** – Keep track of member payments and fee records.
- **Attendance Management** – Maintain member attendance records.
- **Equipment Management** – Organize gym equipment and related information.
- **Fitness Classes** – Manage gym classes and their schedules.
- **Database Integration** – Store and retrieve information using SQL Server.

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application development |
| Windows Forms | Graphical User Interface |
| Microsoft SQL Server | Database management |
| ADO.NET | Database connectivity |
| Visual Studio | Development environment |

## 🗄️ Database Structure

The project uses a relational database named `GymDB`.

It contains the following main tables:

| Table | Description |
|---|---|
| MembershipPlans | Stores membership packages and pricing |
| Trainers | Stores trainer information |
| Members | Stores gym member records |
| Fees | Maintains payment information |
| Equipment | Stores equipment details |
| Attendance | Records member attendance |
| GymClasses | Maintains fitness class schedules |

**Database Relationships:** Primary keys and foreign keys are used to maintain relationships between related records and preserve data consistency.

## 📂 Project Structure

```text
Gym-and-Fitness-Club-Management-System/
│
├── Images/
│
├── Properties/
│
├── Program.cs
├── Db.cs
├── AutoZoom.cs
│
├── LoginForm.cs
├── HomePage.cs
├── MemberForm.cs
├── MembersPage.cs
├── RecordForm.cs
├── TablePage.cs
│
├── GymDB.sql
├── SQLQuery1.sql
├── App.config
│
├── Form1.cs
├── Form1.Designer.cs
│
└── Gym and Fitness Club Management System 1.slnx
```

## ⚙️ Installation & Setup

Follow these steps to run the project locally.

### 1. Clone the Repository

```bash
git clone https://github.com/Haris98-Luka/Gym-and-Fitness-Club-Management-System.git
```

### 2. Open the Project

- Open the downloaded project folder.
- Open the `.slnx` solution file in Visual Studio.
- Wait for the project to load.

### 3. Configure the Database

- Open Microsoft SQL Server Management Studio (SSMS).
- Open the `GymDB.sql` file.
- Execute the script by pressing `F5`.
- The script will create the `GymDB` database and its tables.

### 4. Configure Database Connection

Open `Db.cs` and locate the connection string:

```csharp
public static string ConnStr =
    @"Server=(localdb)\MSSQLLocalDB;Database=GymDB;Trusted_Connection=True;";
```

If you are using a different SQL Server instance, update the server name accordingly.

### 5. Run the Application

- Return to Visual Studio.
- Build the solution.
- Select the appropriate startup configuration.
- Press `F5` to run the application.

## 🎯 Project Objectives

- Simplify gym administration.
- Reduce manual record-keeping.
- Organize member and trainer information.
- Maintain membership and payment records.
- Improve data organization through relational database design.
- Provide an easy-to-use desktop interface.

## 🔮 Future Improvements

- Automated membership expiry notifications.
- Advanced reporting and analytics.
- Improved payment tracking.
- Member performance tracking.
- Enhanced authentication and role-based access.
- Dashboard statistics and visual reports.

## 👨‍💻 Developer

**Haris98-Luka**

GitHub: [@Haris98-Luka](https://github.com/Haris98-Luka)

## 📄 License

This project is developed for educational and learning purposes.

---

<p align="center">
  <strong>GYM & FITNESS CLUB MANAGEMENT SYSTEM</strong>
  <br>
  <sub>Organizing Gym Operations Through Technology.</sub>
</p>
