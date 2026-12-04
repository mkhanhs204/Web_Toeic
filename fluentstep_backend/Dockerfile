FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY FluentStep/FluentStep.csproj FluentStep/
COPY FluentStep.BLL/FluentStep.BLL.csproj FluentStep.BLL/
COPY FluentStep.DAL/FluentStep.DAL.csproj FluentStep.DAL/
COPY FluentStep.Shared/FluentStep.Shared.csproj FluentStep.Shared/
RUN dotnet restore FluentStep/FluentStep.csproj

COPY . .
RUN dotnet publish FluentStep/FluentStep.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "FluentStep.dll"]
