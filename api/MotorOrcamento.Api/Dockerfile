# Imagem da API para publicar no Render (ou qualquer serviço que rode Docker).
# Etapa 1: compila e publica
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY MotorOrcamento.Api.csproj ./
RUN dotnet restore
COPY . ./
RUN dotnet publish -c Release -o /app --no-restore

# Etapa 2: imagem final, só com o runtime (menor e mais segura)
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app ./
ENV ASPNETCORE_ENVIRONMENT=Production
# O Render informa a porta pela variável PORT (o Program.cs lê); 8080 é o padrão se ela não vier
ENV PORT=8080
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "MotorOrcamento.Api.dll"]
