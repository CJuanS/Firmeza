# Proyecto Firmeza

Sistema de gestión desarrollado con ASP.NET Core (.NET 8) aplicando Clean Architecture.

## Descripción
Firmeza es un sistema que permite la gestión de productos y clientes, incorporando
autenticación y autorización mediante Identity y JWT, con roles diferenciados.

## Tecnologías
- .NET 8
- ASP.NET Core
- Entity Framework Core
- Identity
- JWT
- PostgreSQL
- Docker
- Razor Pages
- Bootstrap

## Proyectos
- Firmeza.API
- Firmeza.Admin
- Firmeza.Client
- Firmeza.Domain
- Firmeza.Application
- Firmeza.Infrastructure

## Usuarios por defecto
- Admin  
  Email: admin@firmeza.com  
  Password: Admin123*

- User  
  Email: user@firmeza.com  
  Password: User123*

## Ejecución con Docker
Requiere Docker Desktop.

```bash
docker compose up --build


Author: Juan Cabrera, Github: CJuanS