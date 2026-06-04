# Mini E-Commerce Microservices

Hệ thống Microservices mẫu cho mục tiêu phỏng vấn .NET Backend, tập trung vào các công nghệ: gRPC, YARP, MediatR, RabbitMQ (MassTransit), JWT, PostgreSQL, Redis, và Docker.

## 🏗 Kiến trúc (Architecture)

- **API Gateway**: Sử dụng YARP làm cửa ngõ duy nhất.
- **Auth Service**: Quản lý User (Identity), JWT Auth và gRPC CheckUser.
- **Product Service**: Quản lý sản phẩm, tồn kho và gRPC CheckStock.
- **Cart Service**: Quản lý giỏ hàng sử dụng Redis.
- **Order Service**: Quản lý đơn hàng, sử dụng MediatR (CQRS) và gRPC client để validate.
- **Notification Service**: Consumer nhận sự kiện `OrderCreatedEvent` qua RabbitMQ.

## 🚀 Cách chạy dự án (How to run)

1. **Yêu cầu**: Docker & Docker Compose.
2. **Chạy Infrastructure & Services**:
   ```bash
   cd MiniCommerce
   docker-compose up --build
   ```

## 🛒 Luồng hoạt động (Core Flow)

1. **Client** gọi `POST /api/auth/register` qua Gateway (Port 5000).
2. **Client** gọi `POST /api/auth/login` để lấy JWT Token.
3. **Client** gọi `POST /api/products` để tạo sản phẩm mẫu.
4. **Client** gọi `POST /api/orders` để tạo đơn hàng.
   - **Order Service** gọi gRPC sang **Auth Service** để check user.
   - **Order Service** gọi gRPC sang **Product Service** để check stock.
   - **Order Service** lưu DB và Publish `OrderCreatedEvent` lên RabbitMQ.
5. **Notification Service** consume event và log thông tin (giả lập gửi Email).

## 🛠 Tech Stack Details

- **.NET 9**
- **YARP** (API Gateway)
- **MassTransit** (RabbitMQ abstraction)
- **gRPC** (Internal communication)
- **MediatR** (CQRS pattern)
- **Entity Framework Core** (PostgreSQL)
- **StackExchange.Redis** (Caching)
- **JWT** (Authentication)
