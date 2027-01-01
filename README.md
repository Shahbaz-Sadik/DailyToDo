# DailyToDo solution

A .NET 10 MVC todo app with a browser interface, JSON API, MongoDB persistence, and log4net logging. MongoDB access is isolated in the `DailyToDo.PersistandDB` project. Todo items stay in the database across app restarts.

## Run the app and MongoDB with Docker

From this folder, pull the latest published app image and start it with MongoDB:

```sh
docker compose up -d
```

Open `http://localhost:8080/`. MongoDB is also available on `mongodb://localhost:27017` for local tools such as MongoDB Compass. The app uses the `DailyToDoDb` database and `Todos` collection. Compose stores database files in the `mongodb_data` volume, rolling application logs in the `logs_data` volume, and ASP.NET Data Protection keys in the `data_protection_keys` volume. Logs also appear in Docker Desktop container output; follow them with `docker compose logs -f`.

Stop the services with `docker compose down`. The named volume remains so your todos persist. To also delete the database data, run `docker compose down --volumes`.

To build and run your current local source instead of the published image, use the development override:

```sh
docker compose -f compose.yaml -f compose.dev.yaml up -d --build
```

This builds the web image as `dailytodo-local:dev` and starts it with the same MongoDB service. Use `docker compose down` to stop both services.

This MongoDB container is configured without authentication for local development. Do not expose it to an untrusted network.

## Run the app directly

Start MongoDB first, then run:

```sh
dotnet restore
dotnet run --project DailyToDo.Web
```

The default connection string is `mongodb://localhost:27017`. Override it with the `MongoDb__ConnectionString` environment variable if needed. Local rolling logs are written under `DailyToDo.Web/bin/<configuration>/net10.0/logs/`. Local ASP.NET Data Protection keys are stored under `DailyToDo.Web/data-protection-keys/`.

## API

- `GET /api/todos` — list todos
- `GET /api/todos/{id}` — get a todo by its string ID
- `POST /api/todos` — add a todo (JSON: `{ "title": "Try the API" }`)

## Projects

- `DailyToDo.Web` — MVC frontend and JSON API
- `DailyToDo.PersistandDB` — MongoDB models, store, and dependency registration
- `DailyToDo.Tests` — unit tests

## Run unit tests

```sh
dotnet test DailyToDo.sln
```
