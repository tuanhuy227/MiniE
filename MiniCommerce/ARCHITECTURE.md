# Kiến trúc hệ thống MiniCommerce

Tài liệu này mô tả chi tiết cấu trúc thư mục và kiến trúc logic của hệ thống Microservices MiniCommerce.

## 1. Cấu trúc thư mục (Folder Structure)

```text
MiniCommerce/
├── Gateway/                      # API Gateway (YARP)
│   ├── Program.cs                # Cấu hình Reverse Proxy
│   └── appsettings.json          # Định nghĩa Routes & Clusters
├── Services/                     # Danh sách các Microservices
│   ├── AuthService/              # Identity, JWT, gRPC Server (CheckUser)
│   ├── ProductService/           # Catalog, Stock, gRPC Server (CheckStock)
│   ├── CartService/              # Giỏ hàng (Redis Cache)
│   ├── OrderService/             # Xử lý Order (MediatR, gRPC Client, RabbitMQ Publisher)
│   └── NotificationService/      # Worker nhận Event từ RabbitMQ (Consumer)
├── BuildingBlocks/               # Các thành phần dùng chung
│   ├── Contracts/                # gRPC Protos (.proto) & Message Events (.cs)
│   └── Shared/                   # Các thư viện shared logic (nếu có)
├── docker-compose.yml            # Điều phối toàn bộ hệ thống & Hạ tầng (DB, MQ, Redis)
├── Dockerfile                    # Docker build multi-stage cho các service
└── MiniCommerce.sln              # Solution file quản lý toàn bộ project
```

## 2. Sơ đồ kiến trúc (Architectural Diagram)

```mermaid
graph TD
    Client[Client: Postman/Vue] -- HTTP --> GW[API Gateway: YARP]

    subgraph "Microservices Layer"
        GW -- /api/auth --> Auth[Auth Service]
        GW -- /api/products --> Prod[Product Service]
        GW -- /api/cart --> Cart[Cart Service]
        GW -- /api/orders --> Order[Order Service]
        
        Notify[Notification Service]
    end

    subgraph "Internal Communication"
        Order -- "gRPC: CheckUser" --> Auth
        Order -- "gRPC: CheckStock" --> Prod
        Order -- "Publish: OrderCreatedEvent" --> RMQ[RabbitMQ]
        RMQ -- "Consume" --> Notify
    end

    subgraph "Infrastructure"
        Auth -- DB --> PG[(PostgreSQL)]
        Prod -- DB --> PG
        Order -- DB --> PG
        Cart -- Cache --> Redis[(Redis)]
    end
```

## 3. Luồng hoạt động chính (Core Flow) - Create Order

Đây là luồng quan trọng nhất để giải thích khả năng xử lý của hệ thống Microservices:

1.  **Gateway (YARP)**: Nhận request từ Client và điều hướng vào Order Service.
2.  **Order Service**:
    *   Sử dụng **MediatR** để xử lý Command.
    *   Gọi **gRPC** (Synchronous) sang Auth Service để validate User.
    *   Gọi **gRPC** (Synchronous) sang Product Service để check Stock & Price.
    *   Lưu Order vào Database (PostgreSQL).
    *   Publish `OrderCreatedEvent` (Asynchronous) qua **RabbitMQ** (sử dụng MassTransit).
3.  **Notification Service**:
    *   Lắng nghe Queue trên RabbitMQ.
    *   Khi có message, thực hiện logic gửi thông báo cho khách hàng.

## 4. Đặc điểm kỹ thuật (Technical Highlights)

- **Communication**: Kết hợp gRPC (cho các tác vụ cần dữ liệu ngay lập tức) và Message Broker (cho các tác vụ có thể xử lý sau, tăng tính chịu lỗi).
- **Service Discovery**: Trong môi trường Docker, các service gọi nhau thông qua Service Name được định nghĩa trong `docker-compose.yml`.
- **Scalability**: Mỗi service có thể được scale độc lập tùy theo tải trọng.
- **Data Isolation**: Mỗi service quản lý dữ liệu riêng của mình, đảm bảo tính đóng gói (Encapsulation).
