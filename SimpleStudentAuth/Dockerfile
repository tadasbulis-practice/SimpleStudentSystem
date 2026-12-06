FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish ./
# The RSA signing key is kept here – docker-compose.yml mounts a volume, so tokens stay valid after a rebuild
RUN mkdir -p /app/keys
EXPOSE 8080
ENTRYPOINT ["dotnet", "SimpleStudentAuth.dll"]
