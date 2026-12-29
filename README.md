# Microservicios .NET 10 - eCommerce

Monorepo del sistema eCommerce basado en microservicios con .NET 10.

## Proyectos

| Carpeta | Descripción |
| --- | --- |
| `eCommerce.UsersService` | Microservicio de usuarios (PostgreSQL, JWT) |
| `eCommerce.ProductsService` | Microservicio de productos (MySQL, RabbitMQ) |
| `eCommerce.OrdersService` | Microservicio de órdenes (MongoDB, Redis, RabbitMQ) y API Gateway |
| `DemoWebApplication2` | Aplicación web de demostración |
| `mongodb` | Imagen e inicialización de MongoDB |
| `mysql` | Imagen e inicialización de MySQL |
| `postgres` | Imagen e inicialización de PostgreSQL |
| `aks` | Manifiestos de Kubernetes / Azure Kubernetes Service |

## Orquestación local

```bash
docker compose -f docker-compose.build.yml up --build
```

Servicios principales:

- API Gateway: `http://localhost:5000`
- RabbitMQ Management: `http://localhost:15672`
- Redis: `localhost:6379`
- MongoDB: `localhost:27017`
- MySQL: `localhost:3306`
- PostgreSQL: `localhost:5432`
