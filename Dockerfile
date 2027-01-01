# Build and publish the application.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY DailyToDo.PersistandDB/DailyToDo.PersistandDB.csproj DailyToDo.PersistandDB/
COPY DailyToDo.Web/DailyToDo.Web.csproj DailyToDo.Web/
RUN dotnet restore DailyToDo.Web/DailyToDo.Web.csproj
COPY DailyToDo.PersistandDB/ DailyToDo.PersistandDB/
COPY DailyToDo.Web/ DailyToDo.Web/
RUN dotnet publish DailyToDo.Web/DailyToDo.Web.csproj -c Release -o /app/publish --no-restore

# Run the published application in the smaller ASP.NET runtime image.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
RUN mkdir -p /app/logs
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DailyToDo.Web.dll"]
