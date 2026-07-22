# wayni-challenge

GitHub Copilot

Overview
--------
This repository contains a small microservices sample implemented with three .NET solutions (FileService, FinancialService, NotificationsService). The intended runtime flow is:

- FileService: receives a .txt file, uploads it to S3 and posts a domain event to SQS.
- FinancialService: reads the SQS event, downloads the file from S3, processes debtors, persists to PostgreSQL, and emits a "file processed" event to SQS.
- NotificationsService: consumes the "file processed" event and sends an email via SES.

All AWS services are provided by LocalStack in Docker for local development.

Architecture (high level)
-------------------------
- Docker Compose network with services:
  - localstack (S3, SQS, SES)
  - postgres (PostgreSQL DB)
  - files-service (FilesManager API)
  - financial-service (Financial API)
  - notifications-service (Notifications API)
  - localstack-init (helper container that creates required buckets/queues/SES identity)
- Each .NET service has a multi-stage Dockerfile (build with dotnet SDK, publish to aspnet runtime).
- Environment variables are used to configure AWS endpoints and database connection strings so the same images work against LocalStack or real AWS.

Files of interest
-----------------
- FilesService/FilesManager.Infrastructure.API/Dockerfile
- FinancialService/Financial.Infrastructure.API/Dockerfile
- NotificationsService/Notifications.Infrastructure.API/Dockerfile
- docker-compose.yml
- .env (default environment variables used by compose)
- scripts/localstack-init.sh

Prerequisites
-------------
- Docker (Desktop) installed and running
- docker-compose (or Docker Compose v2 included in Docker Desktop)

Running locally with LocalStack
------------------------------
1. Review and edit .env at repository root to adjust names, credentials or ports as needed.
2. Build and start everything:

   docker-compose up --build

3. The compose setup will start LocalStack and Postgres, then build and run the three .NET services. The localstack-init step creates the S3 bucket, SQS queues and verifies the SES identity automatically.

Notes about accessing the services
---------------------------------
- By default the API service containers are started without external port mappings. If you need to call an API from your host machine, add a ports section to the appropriate service in docker-compose.yml, for example:

  files-service:
	ports:
	  - "5001:80"

- Logs: follow runtime logs with docker-compose logs -f
- Stop everything with docker-compose down

Environment variables (explanation)
----------------------------------
The repository includes a .env file with sensible defaults. Key variables and their purpose:

- AWS_REGION: AWS region used by LocalStack (default: us-east-1)
- AWS_ACCESS_KEY_ID / AWS_SECRET_ACCESS_KEY: credentials (LocalStack ignores real auth but values must exist)
- AWS_ENDPOINT: LocalStack edge URL (http://localstack:4566) — set in compose so services can connect to LocalStack
- S3_FORCE_PATH_STYLE: when using LocalStack set to true so S3 requests use path-style addressing
- S3_BUCKET: S3 bucket name used by FileService/FinancialService
- SQS_QUEUE_FILE_EVENTS: SQS queue name where FileService posts file-upload events
- SQS_QUEUE_FILE_PROCESSED: SQS queue name where FinancialService posts processed events
- SES_EMAIL: email used as SES identity for notifications
- POSTGRES_DB / POSTGRES_USER / POSTGRES_PASSWORD / POSTGRES_HOST / POSTGRES_PORT: database connection used by FinancialService

Using environment variables inside .NET apps
-----------------------------------------
- The docker-compose file supplies the env vars to each service. In ASP.NET Core you can override appsettings values with environment variables. Two common options:
  - Use hierarchical names and double-underscore mapping: e.g. AWS__Endpoint to override configuration section AWS:Endpoint
  - Or read environment variables directly via IConfiguration or Environment.GetEnvironmentVariable in startup code

Important implementation notes
------------------------------
- Ensure S3 clients are configured with the ServiceURL (AWS_ENDPOINT) and ForcePathStyle=true when targeting LocalStack. Example AmazonS3Config: ServiceURL = configuration["AWS:Endpoint"], ForcePathStyle = true.
- If your services currently hardcode AWS endpoints or credentials in appsettings, change them to read from environment variables so the Docker environment works correctly.
- The init container uses awslocal (LocalStack CLI) to create the S3 bucket, SQS queues, and verify SES email identity. If you prefer these resources to be created in code, you can add startup bootstrap logic in each service.

Troubleshooting
---------------
- If a service cannot reach LocalStack, check that the compose service name in AWS_ENDPOINT (http://localstack:4566) matches the value in .env and that the service depends_on localstack.
- If DB migrations are required, run them against the postgres container or add migration steps during service startup.
- Use docker-compose logs -f <service-name> to view container logs.

Further help
------------
If you want, I can:
- Add port mappings for each API so you can call endpoints from your host machine
- Add small code snippets to each service to read and apply AWS_ENDPOINT and S3_FORCE_PATH_STYLE automatically
- Add healthchecks and wait-for scripts so services retry until LocalStack/Postgres is ready
