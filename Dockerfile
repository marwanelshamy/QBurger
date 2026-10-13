# ---------- build ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first, as its own layer, so edits to source don't re-download packages.
COPY QBurger/QBurger.csproj QBurger/
RUN dotnet restore QBurger/QBurger.csproj

COPY . .
RUN dotnet publish QBurger/QBurger.csproj \
        -c Release \
        -o /app/publish \
        /p:UseAppHost=false

# ---------- runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Offer.IsCurrentlyValid evaluates recurring windows ("Friday 18:00-23:00") with
# DateTime.Now, which is correct only in the restaurant's own time zone. Containers
# default to UTC, which would fire happy-hour offers 2-3 hours early in Cairo.
ENV TZ=Africa/Cairo
RUN apt-get update \
 && apt-get install -y --no-install-recommends tzdata \
 && ln -snf /usr/share/zoneinfo/$TZ /etc/localtime \
 && echo $TZ > /etc/timezone \
 && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

# Run as the non-root user that the aspnet image already provides, so a compromise
# inside the container doesn't start as root.
USER $APP_UID

# PORT is supplied by the host platform; Program.cs binds Kestrel to it.
# 8080 is only the fallback for `docker run` without PORT set.
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

ENTRYPOINT ["dotnet", "QBurger.dll"]
