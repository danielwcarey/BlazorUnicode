# docker build --tag blazorunicode -f Dockerfile .
# docker run --rm --name blazorunicode -p 8080:8080 blazorunicode
#
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY global.json .
COPY src ./src
RUN dotnet workload install wasm-tools --skip-manifest-update
WORKDIR "/src/src/BlazorUnicodeServer"
RUN dotnet publish "BlazorUnicodeServer.csproj" -c Release -o /app/publish 

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
LABEL com.azure.containerizationassist.createdby="containerization-assist"
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_ENVIRONMENT=Production
COPY --from=build /app/publish .
USER $APP_UID
# Probe HTTP externally; the runtime image does not include curl or wget.
HEALTHCHECK NONE
ENTRYPOINT ["dotnet", "BlazorUnicodeServer.dll"]
