# Library Management System

A cloud-based Library Management System built with Azure Functions, .NET 8.0, and SQL Server. This system provides REST APIs for managing books, members, and book borrowing operations in a library.

## Table of Contents

- [Features](#features)
- [Architecture](#architecture)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Configuration](#configuration)
- [API Endpoints](#api-endpoints)
- [Project Structure](#project-structure)
- [Dependencies](#dependencies)
- [Security](#security)
- [Deployment](#deployment)

## Features

- **Book Management**: Add, retrieve, and check availability of books
- **Member Management**: Register and manage library members
- **Book Borrowing**: Issue books to members with inventory tracking
- **Book Returns**: Process returned books and update availability
- **Queue Processing**: Asynchronous operations via Azure Storage Queues
- **Key Vault Integration**: Secure storage of sensitive configuration
- **Application Insights**: Monitoring and diagnostics

## Architecture

This project follows a layered architecture pattern:

```
┌─────────────────────────────────────────┐
│     Azure Functions (HTTP Triggers)     │
│  (API Endpoints for Book & Member Mgmt)│
└────────────────┬────────────────────────┘
                 │
┌────────────────▼────────────────────────┐
│          Services Layer                 │
│   (BookService, MemberService)          │
└────────────────┬────────────────────────┘
                 │
┌────────────────▼────────────────────────┐
│       Repository Layer                  │
│  (BookRepository, MemberRepository)     │
└────────────────┬────────────────────────┘
                 │
┌────────────────▼────────────────────────┐
│      SQL Server Database                │
└─────────────────────────────────────────┘
```

### Components

- **Functions**: HTTP-triggered Azure Functions that handle API requests
- **Services**: Business logic layer containing validation and business rules
- **Repositories**: Data access layer for database operations
- **Models**: Data models representing domain entities (Book, Member, etc.)
- **Infrastructure**: Security and configuration management

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Azure Functions Core Tools](https://learn.microsoft.com/en-us/azure/azure-functions/functions-run-local)
- [SQL Server](https://www.microsoft.com/sql-server/) or Azure SQL Database
- [Azure Storage Account](https://azure.microsoft.com/services/storage/) (for queue support)
- [Azure Key Vault](https://azure.microsoft.com/services/key-vault/) (for production)
- Visual Studio Code or Visual Studio 2022

## Installation

### 1. Clone the Repository

```bash
git clone <repository-url>
cd LibraryManagement
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Build the Project

```bash
dotnet build
```

### 4. Verify Build

```bash
dotnet build --configuration Release
```

## Configuration

### Local Development Setup

1. **Configure Local Settings**

   Update `local.settings.json` with your local development credentials:

   ```json
   {
     "IsEncrypted": false,
     "Values": {
       "AzureWebJobsStorage": "UseDevelopmentStorage=true",
       "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
       "SqlConnectionString": "Server=your_server;Database=your_db;User Id=your_user;Password=your_password;",
       "QueueConnectionString": "DefaultEndpointsProtocol=https;AccountName=your_account;AccountKey=your_key;",
       "returnconnectionstring": "DefaultEndpointsProtocol=https;AccountName=your_account;AccountKey=your_key;"
     }
   }
   ```

2. **Database Setup**

   - Create a SQL Server database named `Librarydb`
   - Create the required tables (ensure schema matches the model classes)
   - Update the connection string in `local.settings.json`

3. **Azure Storage**

   - Create an Azure Storage Account for queue operations
   - Update `QueueConnectionString` and `returnconnectionstring` in settings

### Running Locally

```bash
func start
```

The Functions will be available at `http://localhost:7071`

### Environment Variables

| Variable | Description | Required |
|----------|-------------|----------|
| `SqlConnectionString` | SQL Server connection string | Yes |
| `QueueConnectionString` | Azure Storage Queue connection string | Yes |
| `returnconnectionstring` | Return queue connection string | Yes |
| `AzureWebJobsStorage` | Storage for function runtime | Yes |
| `FUNCTIONS_WORKER_RUNTIME` | Set to `dotnet-isolated` | Yes |

## API Endpoints

### Books

#### Add Book
- **Method**: `POST`
- **Route**: `/api/books`
- **Request Body**:
  ```json
  {
    "title": "The Great Gatsby",
    "author": "F. Scott Fitzgerald",
    "availableCopies": 5
  }
  ```
- **Response**: 
  ```json
  {
    "message": "Book added successfully",
    "bookId": 1
  }
  ```

#### Get Book
- **Method**: `GET`
- **Route**: `/api/books/{bookId}`
- **Response**:
  ```json
  {
    "id": 1,
    "title": "The Great Gatsby",
    "author": "F. Scott Fitzgerald",
    "availableCopies": 5
  }
  ```

#### Check Book Availability
- **Method**: `GET`
- **Route**: `/api/books/{bookId}/availability`
- **Response**:
  ```json
  {
    "available": true,
    "availableCopies": 5
  }
  ```

### Members

#### Add Member
- **Method**: `POST`
- **Route**: `/api/members`
- **Request Body**:
  ```json
  {
    "fullName": "John Doe",
    "email": "john@example.com"
  }
  ```
- **Response**:
  ```json
  {
    "message": "Member added successfully",
    "memberId": 1
  }
  ```

#### Get Member
- **Method**: `GET`
- **Route**: `/api/members/{memberId}`
- **Response**:
  ```json
  {
    "id": 1,
    "fullName": "John Doe",
    "email": "john@example.com"
  }
  ```

### Borrowing Operations

#### Issue Book
- **Method**: `POST`
- **Route**: `/api/books/issue`
- **Request Body**:
  ```json
  {
    "memberId": 1,
    "bookId": 1
  }
  ```
- **Response**:
  ```json
  {
    "message": "Book issued successfully"
  }
  ```

#### Return Book
- **Method**: `POST`
- **Route**: `/api/books/return`
- **Request Body**:
  ```json
  {
    "memberId": 1,
    "bookId": 1
  }
  ```
- **Response**:
  ```json
  {
    "message": "Book returned successfully"
  }
  ```

## Project Structure

```
LibraryManagement/
├── Functions/                      # Azure Functions (HTTP Triggers)
│   ├── AddBookFunction.cs
│   ├── AddMemberFunction.cs
│   ├── BookAvailabilityFunction.cs
│   ├── GetBookFunction.cs
│   ├── GetMemberFunction.cs
│   ├── IssueBookFunction.cs
│   └── ReturnFunction.cs
│
├── Services/                       # Business Logic Layer
│   ├── BookService.cs
│   └── MemberService.cs
│
├── Repository/                     # Data Access Layer
│   ├── BookRepository.cs
│   ├── MemberRepository.cs
│   └── BorrowRepository.cs
│
├── Models/                         # Domain Models
│   ├── Book.cs
│   ├── Member.cs
│   ├── BorrowRecord.cs
│   ├── IssueBookRequest.cs
│   └── ReturnBookRequest.cs
│
├── Infrastructure/                 # Infrastructure & Security
│   └── security/
│       └── secret.cs
│
├── Program.cs                      # Application Entry Point & DI Configuration
├── TimerFunction.cs                # Timer-based Function
├── host.json                       # Functions Host Configuration
├── local.settings.json             # Local Development Settings
└── LibraryManagement.csproj        # Project File

```

## Dependencies

Key NuGet packages:

- **Microsoft.Azure.Functions.Worker** (2.52.0): Core Azure Functions runtime
- **Microsoft.Azure.Functions.Worker.Sdk** (2.0.7): Functions SDK
- **Microsoft.Azure.Functions.Worker.Extensions.Http** (3.3.0): HTTP trigger support
- **Microsoft.Azure.Functions.Worker.Extensions.Timer** (4.3.1): Timer trigger support
- **Azure.Identity** (1.21.0): Azure authentication
- **Azure.Security.KeyVault.Secrets** (4.11.0): Key Vault integration
- **Azure.Storage.Queues** (12.25.0): Queue storage
- **System.Data.SqlClient** (4.9.1): SQL Server connectivity
- **Microsoft.ApplicationInsights.WorkerService** (2.23.0): Application monitoring

## Security

### Key Vault Integration

The project includes Azure Key Vault integration via the `KeyVaultService` in the Infrastructure layer:

```csharp
services.AddSingleton<KeyVaultService>();
```

**Best Practices**:
- Store connection strings and secrets in Key Vault
- Never commit sensitive data to version control
- Use Managed Identity for authentication in production
- Rotate credentials regularly

### Connection String Security

- Local development: Use `local.settings.json` (excluded from version control)
- Production: Store credentials in Azure Key Vault
- Use Azure SQL Database with managed identity authentication when possible

## Deployment

### Deploy to Azure

1. **Create an Azure Function App**

   ```bash
   az functionapp create --resource-group <group> --consumption-plan-location <region> \
     --runtime dotnet-isolated --runtime-version 8.0 --functions-version 4 \
     --name <function-app-name>
   ```

2. **Publish the Project**

   ```bash
   func azure functionapp publish <function-app-name>
   ```

3. **Configure Application Settings**

   Use Azure Portal or CLI to set environment variables:

   ```bash
   az functionapp config appsettings set --name <function-app-name> \
     --resource-group <group> --settings \
     SqlConnectionString="<connection-string>" \
     QueueConnectionString="<queue-connection-string>" \
     returnconnectionstring="<return-queue-connection-string>"
   ```

4. **Monitor with Application Insights**

   Application Insights is configured in the project and will automatically track function executions, performance, and errors.

## Development Workflow

### Running Tests

```bash
dotnet test
```

### Building for Release

```bash
dotnet publish --configuration Release --output ./publish
```

### Local Debugging

Set breakpoints in Visual Studio Code and press F5 to start debugging:

```bash
func start
```

## Troubleshooting

### Common Issues

1. **Database Connection Failed**
   - Verify SQL Server is running
   - Check connection string in `local.settings.json`
   - Ensure database exists and schema matches models

2. **Storage Queue Connection Failed**
   - Verify Azure Storage account credentials
   - Check storage connection strings in settings

3. **Key Vault Access Denied**
   - Ensure Azure identity has access policies configured
   - Verify Key Vault URI is correct

4. **Function Not Starting**
   - Check `host.json` configuration
   - Review function metadata in `bin/Debug/net8.0/functions.metadata`
   - Run `func start` with verbose logging

## Contributing

1. Create a feature branch
2. Make your changes
3. Test thoroughly
4. Submit a pull request

## License

[Specify your license here]

## Support

For issues and questions, please open an issue in the repository.

---

**Last Updated**: August 2026
**Framework Version**: .NET 8.0
**Azure Functions Version**: v4
