# 🐱 Cat Facts App

Aplicación fullstack que permite consultar datos curiosos sobre gatos, buscar un GIF relacionado vía la API de Giphy y guardar el historial de búsquedas en una base de datos. El proyecto está desarrollado con:

- Backend: ASP.NET Core 8
- Frontend: Angular 17 (standalone components)
- Base de datos: SQL Server

---

## Estructura del proyecto

```
CatFactsApp/
├── CatFactsApi/               # Backend en .NET
├── cat-facts-frontend/        # Frontend Angular
├── CatFactsApp.sln            # Solución de Visual Studio
└── .gitignore                 # Archivos a ignorar por Git
```

---

## Requisitos previos

### Globales

- [.NET SDK 8.0+](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)
- [Angular CLI](https://angular.io/cli):
  ```bash
  npm install -g @angular/cli
  ```

### Locales (para base de datos)

- [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- Herramienta de conexión (SQL Server Management Studio, Azure Data Studio o similar)

---

## Ejecución del Backend (.NET)

1. Ir a la carpeta del backend:

   ```bash
   cd CatFactsApi
   ```

2. Ejecutar las migraciones y crear la base de datos:

   ```bash
   dotnet ef database update
   ```

   Si presenta algun fallo al ejecutar la migracion ejecutar:

    ```bash
    dotnet tool install --global dotnet-ef
     ```

3. Ejecutar la aplicación:

   ```bash
   dotnet run
   ```

   Estará disponible en: `http://localhost:5201`

> Asegúrate de que la cadena de conexión a SQL Server esté correctamente configurada en `appsettings.json`.

---

## Ejecución del Frontend (Angular)

1. Ir a la carpeta del frontend:

   ```bash
   cd cat-facts-frontend
   ```

2. Instalar dependencias:

   ```bash
   npm install
   ```

3. Ejecutar el servidor de desarrollo:

   ```bash
   ng serve
   ```

   La app se abrirá en `http://localhost:4200`

> Verifica que el frontend esté apuntando al backend en `api.service.ts`, usualmente `http://localhost:5201/api`

---

## Funcionalidades

- Consulta aleatoria de cat facts desde una API externa
- Búsqueda de un GIF relacionado con el fact usando Giphy
- Visualización del fact + GIF
- Historial de búsquedas con persistencia en base de datos SQL Server
- Interfaz tabulada con Angular standalone components

---

## Tecnologías usadas

- **Backend:** ASP.NET Core 8, EF Core, SQL Server
- **Frontend:** Angular 17, Vite, Standalone Components
- **APIs externas:**
  - [https://catfact.ninja/fact](https://catfact.ninja/fact)
  - [https://developers.giphy.com/](https://developers.giphy.com/)

---


