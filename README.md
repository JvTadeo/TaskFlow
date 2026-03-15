# TaskFlow 📋

A full-stack task management application built with **ASP.NET Core** and **Angular**, featuring real-time notifications powered by **RabbitMQ** and **WebSockets**.

---

## 🚀 Tech Stack

### Back-end
- **C# / ASP.NET Core** — Web API
- **PostgreSQL** — Database
- **Entity Framework Core** — ORM
- **JWT** — Authentication
- **RabbitMQ** — Message queue
- **WebSocket** — Real-time notifications
- **BCrypt** — Password hashing

### Front-end
- **Angular 20** — SPA Framework
- **Angular Material** — UI Components
- **RxJS** — Reactive programming
- **SCSS** — Styling

---

## ✨ Features

- 🔐 User registration and login with JWT authentication
- ✅ Full task CRUD (Create, Read, Update, Delete)
- 🔔 Real-time notifications when a task is created (RabbitMQ + WebSocket)
- 🛡️ Route protection with Angular Guards
- 🔄 Automatic JWT injection with Angular Interceptors
- 📊 Task summary dashboard (total, pending, completed)

---

## 🏗️ Architecture

```
Angular App (port 4200)
      │
      │ HTTP / WebSocket
      ▼
ASP.NET Core API (port 5182)
      │
      ├── PostgreSQL (port 5432)
      │
      ├── RabbitMQ Publisher ──► RabbitMQ (port 5672)
      │                                │
      └── RabbitMQ Consumer ◄──────────┘
                │
                ├── Saves notification to PostgreSQL
                │
                └── WebSocket ──► Angular (real-time 🔔)
```

---

## 📁 Project Structure

```
TaskFlow/
├── Back-End/
│   └── TaskFlow.Api/
│       ├── Controllers/       # API endpoints
│       ├── Data/              # DbContext
│       ├── DTOs/              # Data Transfer Objects
│       ├── Messaging/         # RabbitMQ Publisher & Consumer
│       ├── Models/            # Database entities
│       ├── Services/          # Business logic
│       └── WebSockets/        # WebSocket handler
│
└── FrontEnd/
    └── src/app/
        ├── core/
        │   ├── guards/        # Route protection
        │   ├── interceptors/  # JWT injection
        │   ├── models/        # TypeScript interfaces
        │   └── services/      # API communication
        └── pages/
            ├── login/
            ├── register/
            └── dashboard/
```

---

## ⚙️ Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org) (v18+)
- [Angular CLI](https://angular.io/cli)
- [PostgreSQL](https://www.postgresql.org)
- [Docker](https://www.docker.com) (for RabbitMQ)

---

## 🛠️ Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/JvTadeo/TaskFlow.git
cd TaskFlow
```

### 2. Start RabbitMQ with Docker

```bash
docker run -d \
  --name rabbitmq \
  -p 5672:5672 \
  -p 15672:15672 \
  rabbitmq:3-management
```

### 3. Configure the Back-end

Navigate to `Back-End/TaskFlow.Api` and update `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=taskflowDb;Username=postgres;Password=yourpassword"
  },
  "JwtSettings": {
    "SecretKey": "your-secret-key-at-least-32-characters",
    "Issuer": "TaskFlow.Api",
    "Audience": "TaskFlow.App",
    "ExpiresInHours": 8
  },
  "RabbitMQ": {
    "Host": "localhost",
    "Port": 5672,
    "Username": "guest",
    "Password": "guest",
    "QueueName": "task-notifications"
  }
}
```

Run migrations and start the API:

```bash
cd Back-End/TaskFlow.Api
dotnet ef database update
dotnet run
```

### 4. Configure the Front-end

```bash
cd FrontEnd
npm install
ng serve
```

### 5. Access the application

| Service | URL |
|---|---|
| Angular App | http://localhost:4200 |
| API | http://localhost:5182 |
| API Docs (Scalar) | http://localhost:5182/scalar/v1 |
| RabbitMQ Dashboard | http://localhost:15672 |

---

## 📡 API Endpoints

### Auth
| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/login` | Login and receive JWT token |

### Tasks
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/task` | Get all tasks for authenticated user |
| GET | `/api/task/{id}` | Get a specific task |
| POST | `/api/task` | Create a new task |
| PUT | `/api/task/{id}` | Update a task |
| DELETE | `/api/task/{id}` | Delete a task |

### WebSocket
| Endpoint | Description |
|---|---|
| `ws://localhost:5182/ws?access_token={jwt}` | Connect for real-time notifications |

---

## 🔁 Real-time Notification Flow

```
1. User creates a task       → POST /api/task
2. API saves to database     → PostgreSQL
3. API publishes message     → RabbitMQ queue
4. Consumer reads message    → Saves notification to DB
5. WebSocket broadcasts      → Angular receives 🔔
6. Notification bell rings   → User sees in real-time!
```

---

## 📄 License

This project is open source and available under the [MIT License](LICENSE).