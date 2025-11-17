# CostY

Simple project to track expenses and income.

## What was used?
- .NET 9.0 (ASP .NET Core)
- MS SQL Server
- RabbitMQ + MassTransit
- Ollama
- Angular
- Docker

## What you can do?

- Project contains classic API with CRUD operations:
    - You can add, update, delete your operations, categories of operations and accounts.
- You can record your voice and transcribe it to text via Whisper.net.
- You can let AI recognize your operation from text (Ex. "I bought food for $250 with a card.")

## Setup instructions

1. Clone the repository and execute `docker-compose up` command. 
2. Open cmd and execute next command: `docker exec -it ollama ollama pull qwen3:4b` (qwen3:4b is default LLM model used in a project)
3. After model download will be finished, access the app via http://localhost:8080

