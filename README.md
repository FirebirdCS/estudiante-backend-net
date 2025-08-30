# API de Estudiantes

API REST para gestión de estudiantes desarrollada en ASP.NET Core 6.0 con Entity Framework Core.

## Base de Datos

La API utiliza la base de datos `APIEstudiante` con la tabla `Estudiante` que contiene:

- EstudianteID (VARCHAR(128), PRIMARY KEY)
- Nombre (VARCHAR(128))
- Carrera (VARCHAR(128))

## Endpoints

- `GET /v1/EstudianteManagement/Estudiante` - Obtener todos los estudiantes
- `GET /v1/EstudianteManagement/Estudiante/{id}` - Obtener un estudiante por ID
- `POST /v1/EstudianteManagement/Estudiante` - Crear un nuevo estudiante
- `PUT /v1/EstudianteManagement/Estudiante/{id}` - Actualizar un estudiante
- `DELETE /v1/EstudianteManagement/Estudiante/{id}` - Eliminar un estudiante

## Tecnologías

- ASP.NET Core 6.0
- Entity Framework Core
- SQL Server
- Swagger/OpenAPI
