# 🏍️ MotorBike Rental

Motorcycle rental management system, including registration of delivery drivers, motorcycles, rental plans, and operations control.

## ✨ Features

- **Deliveryman Management**: Register, update, and manage delivery drivers and their licenses.
- **Motorcycle Management**: Add, update, and manage motorcycles, including plate and CNH validation.
- **Rental Plans**: Create and manage rental plans for motorcycles.
- **Rental Operations**: Control and track motorcycle rentals and returns.
- **RESTful API**: Expose endpoints for all core operations using ASP.NET Core.
- **Swagger Documentation**: Interactive API documentation and testing via Swagger UI.
- **PostgreSQL Integration**: Persistent data storage using PostgreSQL.
- **RabbitMQ Messaging**: Event-driven communication for business operations.
- **Seq Logging**: Centralized log management and visualization with Seq.
- **Docker Compose Support**: Easily run all services locally with Docker Compose.

## 📚 Resources

- [.NET 9](https://dotnet.microsoft.com/pt-br/)
- [Docker](https://www.docker.com/)
- [Seq](https://datalust.co/)
- [Postgres](https://www.postgresql.org/)
- [RabbitMQ](https://www.rabbitmq.com/)
- [Serilog](https://serilog.net/)

<br>

<img 
    align="left" 
    alt="C#" 
    title="C#"
    width="30px" 
    style="padding-right: 10px;" 
    src="https://cdn.jsdelivr.net/gh/devicons/devicon@latest/icons/csharp/csharp-plain.svg"
/>
<img 
    align="left" 
    alt=".Net Core" 
    title=".Net Core"
    width="30px" 
    style="padding-right: 10px;" 
    src="https://cdn.jsdelivr.net/gh/devicons/devicon@latest/icons/dotnetcore/dotnetcore-original.svg"
/>
<img 
    align="left" 
    alt="Docker" 
    title="Docker"
    width="30px" 
    style="padding-right: 10px;" 
    src="https://cdn.jsdelivr.net/gh/devicons/devicon@latest/icons/docker/docker-plain-wordmark.svg"
/>
<img align="left" 
    alt="RabbitMQ" 
    title="RabbitMQ"
    width="30px" 
    style="padding-right: 10px;" 
    src="https://cdn.jsdelivr.net/gh/devicons/devicon@latest/icons/rabbitmq/rabbitmq-original.svg" />
<img align="left" 
    alt="Postgres" 
    title="Postgres"
    width="30px" 
    style="padding-right: 10px;" 
    src="https://cdn.jsdelivr.net/gh/devicons/devicon@latest/icons/postgresql/postgresql-original.svg" />

<br>

## 🚀 Installation

Clone the repository:

```bash
git clone https://github.com/ganascimento/motorbike-rental.git
cd motorbike-rental
```

Install:

```cmd
dotnet restore
```

## 🧪 Test/Run Project

Open project:

```cmd
dotnet run
```

#### or

To run this project you need docker installed on your machine, see the docker documentation [here](https://www.docker.com/).

Having all the resources installed, run the command in a terminal from the root folder of the project and wait some seconds to build project image and download the resources:
`docker compose up -d`

In terminal show this:

```console
[+] Running 6/6
✔ api                                                Built                0.0s
✔ Network motorbike-rental_motorbike_rental_network  Created              0.1s
✔ Container rabbitmq                                 Started              0.4s
✔ Container seq                                      Started              0.3s
✔ Container motorbike-db                             Started              0.4s
✔ Container dotnet_serilog                           Started              0.6s
```

After this, access the link below:

- Swagger project [click here](http://localhost:5000)
- Seq [click here](http://localhost:8081)

## ⚙️ Acesses SEQ

Login with credentials:

```
User: admin
Password: passwordAdmin
```
