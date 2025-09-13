<p align="center">
  <img src="public/logo-scudo.png" width="120" alt="SoftSlave by John Rivas" style="margin-right: 10px;" />
<img src="https://upload.wikimedia.org/wikipedia/commons/e/ee/.NET_Core_Logo.svg" width="120" alt=".NET Core Logo" style="margin-left: 10px;" />
</p>

## Description
This is a .NET API project that demonstrates the use of the Repository Pattern for managing users and products. It includes JWT authentication and is built with best practices in mind.

# .NET API - Getting Started Guide

This project is an API developed with .NET. Follow the steps below to run the project locally.

## Requirements

- [.NET SDK](https://dotnet.microsoft.com/download) installed (recommended version: 6.0 or higher)
- Code editor (Visual Studio, VS Code, etc.)

## Steps to Run the Project

1. **Clone the repository**
    ```bash
    git clone <repository-URL>
    cd <project-name>
    ```

2. **Restore dependencies**
    ```bash
    dotnet restore
    ```

3. **Build the project**
    ```bash
    dotnet build
    ```

4. **Run the API**
    ```bash
    dotnet run
    ```

5. **Access the API**
    - By default, the configuration is in `/properties/launchSettings.json`

## Notes

- You can modify the configuration in the `appsettings.json` file.
- To run tests, use:
  ```bash
  dotnet test
  ```

## Resources

- [Official .NET Documentation](https://docs.microsoft.com/dotnet/)
- [ASP.NET Core Guide](https://docs.microsoft.com/aspnet/core/)
