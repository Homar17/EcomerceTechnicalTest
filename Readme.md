```
E-commerce Platform - Technical Challenge
```

```
Solución Full Stack orientada a la arquitectura de microservicios (monolito
modular) diseñada bajo principios SOLID, Clean Architecture y patrones de diseño
orientados a la resiliencia y escalabilidad.
```

```
Arquitectura del Sistema
```

```
La solución sigue un enfoque de capas con desacoplamiento total, permitiendo la
evolución independiente de la lógica de negocio y la infraestructura.
```

```
Tecnologías Implementadas
Backend
Framework: .NET 9 (C#).
```

```
Patrones: CQRS (mediante MediatR), Clean Architecture.
```

```
Seguridad: Secure SDLC, OWASP Top 10 compliance, Global Exception Middleware.
Persistencia: PostgreSQL con Entity Framework Core.
```

```
Validación: FluentValidation en el pipeline de MediatR.
```

```
Frontend
Framework: React con Vite.
```

```
Estilizado: Tailwind CSS v4.
```

```
Enrutamiento: React Router.
```

```
Configuración y Ejecución
Requisitos previos
Docker y Docker Compose instalados.
```

```
.NET 9 SDK.
```

```
Node.js v20+.
```

```
Pasos para levantar el entorno
Base de Datos:
```

```
Bash
docker-compose up -d
Backend:
```

```
Bash
cd backend
dotnet run --project TechnicalTest.WebApi
Frontend:
```

```
Bash
cd frontend
npm install
npm run dev
Pruebas Automatizadas
La solución cuenta con un proyecto de pruebas unitarias
(TechnicalTest.UnitTests) que asegura la integridad de la lógica de negocio.
```

```
Ejecución: dotnet test
```

```
🤖 Registro de Uso de IA
Este proyecto se desarrolló bajo la metodología de AI-Assisted Engineering. La
IA fue utilizada para:
```

```
Generación: Estructuración inicial de boilerplates (CQRS handlers, Middleware
global).
```

```
Modificación: Refactorización de componentes React a Tailwind CSS v4 y
resolución de conflictos de resolución de módulos.
```

```
Descarte: Se descartaron enfoques de autenticación basados en librerías externas
complejas para priorizar la funcionalidad del núcleo solicitado, manteniendo la
autenticación delegada al diseño de la prueba.
```

