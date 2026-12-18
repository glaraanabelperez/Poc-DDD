
DESARROLLO Y POC EN PROCESO

📘  ## POC – .NET Core | DDD + CQRS  + EF Core




✨ ## Descripción del Proyecto

![Diagrama DDD](docs/ddd.jpg)

Este proyecto es una prueba de concepto (POC) orientada a demostrar una arquitectura limpia y escalable usando:

Domain-Driven Design (DDD)

CQRS con MediatR


Persistencia con Entity Framework Core

.NET 8

Se simula un flujo simple de creación de productos.

🏛 Arquitectura General

El proyecto sigue una arquitectura basada en capas limpias:

Dependencias: 

 Api -> Aplication

 Application → Domain

 Infrastructure → Domain 

  Infrastructure → Application 

 

📦 # Tecnologías Principales

🟣 .NET 8

Framework principal del proyecto.

🟢 CQRS, MediatR

Separación entre comandos y consultas.

Handlers independientes para cada operación.

Registra eventos de dominio y distribuye handlers independientes.

🔵 DDD

Entidades de contexto.

Eventos de Dominio.

Value Objects.





🟡 Entity Framework Core

DbContext aislado en Infrastructure.

🔄 Flujo de Ejecución
📌 1. API recibe el comando

El controller recibe un POST /products.

📌 2. Application ejecuta un Command Handler

El Handler:

Valida reglas

Crea el agregado Pedido.

Persiste con Repository.

📌 3. Se dispara un Domain Event

Se notifica al servicio descontar Stock
