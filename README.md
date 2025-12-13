# Как тестировать через Swagger (ВАЖНО)
В проекте настроена JWT-авторизация в Swagger:
Выполни POST /api/auth/login
Скопируй JWT из ответа
Нажми кнопку Authorize (справа сверху)
Вставь токен СТРОГО в формате:
Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Нажми Authorize
После этого все защищённые endpoints будут работать.

# PaymentApi – Test Task  
C# / .NET 8 / PostgreSQL / Docker

# Технологический стек

- .NET 8 Web API  
- PostgreSQL  
- Entity Framework Core  
- JWT авторизация  
- BCrypt хеширование паролей  
- Docker + Docker Compose  
- Swagger (OpenAPI)

---

# Seeded пользователь баланс
username: testuser
password: password123
Стартовый баланс: **8.00 USD**

---

## API Endpoints
# POST /api/auth/login
Авторизация пользователя, возвращает JWT.
{
  "username": "testuser",
  "password": "password123"
}
{
  "token": "eyJhbGciOi..."
}

# POST /api/auth/logout
Деактивирует текущий JWT токен (invalidate session)
Authorization: Bearer <token>

# POST /api/payment
Authorization: Bearer <token>
Request body (опционально)
{
  "amount": 1.10
}
Response
{
  "paymentId": 1,
  "newBalance": 6.9
}

# Запуск проекта
docker-compose up --build
Открыть в Visual stedio запустить проект