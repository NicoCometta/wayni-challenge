# api-dotnet-template

A minimal .NET REST API template oriented for microservices. This repository provides a small, configurable starting point for building HTTP APIs with best-practice defaults.

Features
- Minimal project layout for a microservice-style REST API
- Example configuration using appsettings.json
- Basic Dockerfile and health endpoints (if present)
- Unit test project scaffold

Prerequisites
- .NET SDK 8.0 or later (install from https://dotnet.microsoft.com/)
- Optional: Docker (for containerizing the service)

Getting started
1. Clone the repository:

   git clone https://github.com/NicoCometta/api-dotnet-template.git
   cd api-dotnet-template

2. Build and run:

   dotnet build
   dotnet run --project src/YourServiceProject

3. Run tests:

   dotnet test

Example request

After running the app locally (default Kestrel on http://localhost:5000), try:

   curl http://localhost:5000/health

Configuration
- appsettings.json is used for environment-specific settings. Use ASPNETCORE_ENVIRONMENT to switch environments.

Project layout (example)
- src/YourServiceProject/       - API project
- tests/YourService.Tests/      - Unit tests
- Dockerfile                    - Optional container image

Contributing
PRs and issues are welcome. Follow the repository coding style and add tests for new behavior.

License
Specify the license (e.g., MIT) in LICENSE file.

For more details see the project files and the source code.
