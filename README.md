# 🛒 Ecommerce Management System

### A Full-Stack E-Commerce Web Application Built with ASP.NET Core MVC

\<p align="center">   A web-based e-commerce management system designed to provide a smooth online shopping experience for customers and an organized management environment for administrators. \</p>

\<p align="center">   \<a href="[http://mahafuz-shop.runasp.net](http://mahafuz-shop.runasp.net)">🌐 Live Website\</a> •   \<a href="[https://github.com/jmmahafuz-stack/E-commarce_management](https://github.com/jmmahafuz-stack/E-commarce_management)">📂 GitHub Repository\</a> \</p>

---

## 📌 About The Project

**Ecommerce Management System** is a full-stack web application developed using ASP.NET Core MVC and Microsoft SQL Server.

The main goal of this project is to build a practical online shopping platform where customers can explore products, manage their shopping activities, and place orders. At the same time, administrators can manage products, categories, orders, and other store-related information through a separate admin area.

The application follows the Model-View-Controller (MVC) architecture and uses Entity Framework Core for database operations.

## 🌐 Live Demo

\<details>
\<summary>\<strong>Visit the deployed application\</strong>\</summary>

**Live Website:**
[http://mahafuz-shop.runasp.net](http://mahafuz-shop.runasp.net)

The application is deployed on MonsterASP.NET hosting.

\</details>

## ✨ Key Features

### 👤 User Section

- User registration and login
- User account authentication
- Browse available products
- View product details
- Explore product categories
- Place and manage orders
- View order-related information
- Submit product reviews

### 🛠️ Admin Section

- Separate administrator access
- Manage product information
- Add and manage product categories
- Manage customer orders
- Access order and payment information
- Manage store-related data
- Monitor product and review information

### 🗄️ Database Management

- SQL Server database integration
- Entity Framework Core ORM
- Code-first database migrations
- Relational data management
- Structured database entities

## 🧰 Technology Stack

| Technology            | Purpose                   |
| --------------------- | ------------------------- |
| C#                    | Main programming language |
| ASP.NET Core MVC      | Web application framework |
| .NET 8                | Application platform      |
| Entity Framework Core | Database ORM              |
| Microsoft SQL Server  | Relational database       |
| HTML5                 | Web page structure        |
| CSS3                  | Styling                   |
| JavaScript            | Client-side functionality |
| Bootstrap             | Responsive UI components  |
| Visual Studio         | Development environment   |
| Git & GitHub          | Version control           |
| MonsterASP.NET        | Web hosting               |

## 🏗️ Application Architecture

The project follows the MVC (Model-View-Controller) design pattern.

**Model:** Handles application data, database entities, and business-related data structures.

**View:** Provides the user interface using Razor Views, HTML, CSS, Bootstrap, and JavaScript.

**Controller:** Handles incoming requests, application logic, and communication between models and views.

**Database:** SQL Server stores application information and Entity Framework Core manages database interactions.

## 🗃️ Database Design

The application uses Microsoft SQL Server as its primary database.

The main database tables include:

| Table                   | Description                           |
| ----------------------- | ------------------------------------- |
| Users                   | Stores user account information       |
| Products                | Stores product details                |
| Categories              | Stores product categories             |
| Orders                  | Stores customer order information     |
| OrderItems              | Stores individual items within orders |
| Payments                | Stores payment-related information    |
| Reviews                 | Stores product reviews                |
| \_\_EFMigrationsHistory | Tracks database migrations            |

Entity Framework Core is used to manage relationships and database operations.

## 📁 Project Structure

The application is organized using the ASP.NET Core MVC project structure.

```text
EcommerceMVC/
│
├── Controllers/
│   ├── AccountController.cs
│   ├── AdminController.cs
│   ├── ProductController.cs
│   ├── OrderController.cs
│   └── ...
│
├── Models/
│   ├── User.cs
│   ├── Product.cs
│   ├── Category.cs
│   ├── Order.cs
│   ├── OrderItem.cs
│   ├── Payment.cs
│   └── Review.cs
│
├── Views/
│   ├── Account/
│   ├── Admin/
│   ├── Product/
│   ├── Order/
│   └── Shared/
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── Migrations/
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   ├── images/
│   └── lib/
│
├── Program.cs
├── appsettings.json
├── EcommerceMVC.csproj
└── EcommerceMVC.sln
```

*Note: The structure above illustrates the main MVC components; individual file and folder names may vary in the source project.*

## ⚙️ Installation & Setup

Follow these instructions to run the project on your local machine.

### Prerequisites

Make sure you have installed:

- .NET 8 SDK
- Visual Studio 2022 or later
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- Git

### Step 1: Clone the Repository

Open your terminal and run:

```bash
git clone https://github.com/jmmahafuz-stack/E-commarce_management.git
```

### Step 2: Open the Project

Navigate to the project directory:

```bash
cd E-commarce_management
```

Open `EcommerceMVC.sln` using Visual Studio.

### Step 3: Configure the Database

Create a SQL Server database and configure your connection string.

Update the `DefaultConnection` setting in your local configuration:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_LOCAL_SQL_SERVER_CONNECTION_STRING"
  }
}
```

Replace the placeholder with your own SQL Server connection string.

**Important:** Never publish database passwords or private connection strings to GitHub.

### Step 4: Apply Database Migrations

Open Package Manager Console in Visual Studio and execute:

```powershell
Update-Database
```

Alternatively, use the .NET CLI:

```bash
dotnet ef database update
```

### Step 5: Restore Dependencies

```bash
dotnet restore
```

### Step 6: Build the Application

```bash
dotnet build
```

### Step 7: Run the Application

```bash
dotnet run
```

The application will start on the local development URL shown in the terminal.

## 🚀 Deployment

The application is deployed using **MonsterASP.NET** hosting.

Deployment process:

1. Push the project source code to GitHub.
2. Connect the GitHub repository with MonsterASP.NET.
3. Configure the production database connection string.
4. Set the production environment.
5. Build and publish the application.
6. Access the deployed website through the live URL.

**Live Application:** [http://mahafuz-shop.runasp.net](http://mahafuz-shop.runasp.net)

## 🔐 Security Notes

- Keep database credentials private.
- Do not upload passwords, API keys, or other secrets to GitHub.
- Use environment variables for production configuration.
- Protect administrator functionality with appropriate authorization.
- Use HTTPS for secure communication when SSL is enabled.

## 🎯 Project Objectives

This project was developed to gain practical experience with:

- ASP.NET Core MVC application development
- C# programming
- Entity Framework Core
- SQL Server database design
- CRUD operations
- User authentication and authorization
- Role-based application functionality
- Git and GitHub
- Real-world web application deployment

## 🔮 Future Improvements

Some features that can be considered for future development:

- Online payment gateway integration
- Advanced product search and filtering
- Shopping cart improvements
- Product stock management
- Email notifications
- Sales reports and analytics
- Enhanced dashboard statistics

## 👨‍💻 Author

**Mahafuz Islam**

- GitHub: [@jmmahafuz-stack](https://github.com/jmmahafuz-stack)
- Project Repository: [Ecommerce Management System](https://github.com/jmmahafuz-stack/E-commarce_management)
- Live Website: [Visit Application](http://mahafuz-shop.runasp.net)

---

\<p align="center">
&#x20; \<strong>Developed with ASP.NET Core MVC and Microsoft SQL Server.\</strong>
\</p>

\<p align="center">
&#x20; Thank you for visiting this repository! ⭐
\</p>
