# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src

COPY BudgetBloom.Web/BudgetBloom.Web.csproj BudgetBloom.Web/
COPY BudgetBloom.Application/BudgetBloom.Application.csproj BudgetBloom.Application/
COPY BudgetBloom.Infrastructure/BudgetBloom.Infrastructure.csproj BudgetBloom.Infrastructure/
COPY BudgetBloom.Domain/BudgetBloom.Domain.csproj BudgetBloom.Domain/

RUN dotnet restore BudgetBloom.Web/BudgetBloom.Web.csproj

COPY . .
RUN dotnet publish BudgetBloom.Web/BudgetBloom.Web.csproj -c Release -o /app/publish --no-restore

# Run stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "BudgetBloom.Web.dll"]
