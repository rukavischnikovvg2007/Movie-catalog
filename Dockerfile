FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY MyWebApp/MyWebApp.csproj MyWebApp/
RUN dotnet restore MyWebApp/MyWebApp.csproj

COPY . .
WORKDIR /src/MyWebApp
RUN dotnet publish MyWebApp.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

ENTRYPOINT ["dotnet", "MyWebApp.dll"]