FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

COPY ["FCG_Users.csproj", "./"]
RUN dotnet restore "FCG_Users.csproj"

COPY . ./
RUN dotnet publish "FCG_Users.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:80

COPY --from=build /app/publish . 

EXPOSE 80

ENTRYPOINT ["dotnet", "FCG_Users.dll"] 
