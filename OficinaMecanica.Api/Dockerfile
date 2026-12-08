# Imagem da API para o Render (contexto do build = raiz do repositório)

# ---------- build ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restaura primeiro só com os .csproj (camada em cache enquanto os pacotes não mudam)
COPY OficinaMecanica.Domain/OficinaMecanica.Domain.csproj OficinaMecanica.Domain/
COPY OficinaMecanica.Infrastructure/OficinaMecanica.Infrastructure.csproj OficinaMecanica.Infrastructure/
COPY OficinaMecanica.Application/OficinaMecanica.Application.csproj OficinaMecanica.Application/
COPY OficinaMecanica.Api/OficinaMecanica.Api.csproj OficinaMecanica.Api/
RUN dotnet restore OficinaMecanica.Api/OficinaMecanica.Api.csproj

COPY OficinaMecanica.Domain/ OficinaMecanica.Domain/
COPY OficinaMecanica.Infrastructure/ OficinaMecanica.Infrastructure/
COPY OficinaMecanica.Application/ OficinaMecanica.Application/
COPY OficinaMecanica.Api/ OficinaMecanica.Api/
RUN dotnet publish OficinaMecanica.Api/OficinaMecanica.Api.csproj \
    -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ---------- runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

# Fontes para o PDF da OS (Liberation Sans = mesmas medidas da Arial)
RUN apt-get update \
    && apt-get install -y --no-install-recommends fonts-liberation fontconfig \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

USER $APP_UID
ENTRYPOINT ["dotnet", "OficinaMecanica.Api.dll"]
