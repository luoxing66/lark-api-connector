FROM node:20-slim AS frontend-build
WORKDIR /src
COPY /web .
RUN npm install -g pnpm
RUN pnpm config set registry https://registry.npmmirror.com
RUN pnpm install
RUN pnpm build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend-build
WORKDIR /src
COPY /api .
COPY --from=frontend-build /src/dist wwwroot
RUN dotnet publish  -c Release -o /src/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=backend-build /src/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "LarkDataSync.dll"]
