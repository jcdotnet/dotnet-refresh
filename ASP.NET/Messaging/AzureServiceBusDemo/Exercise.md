# Exercise 1 — Set up Azure Service Bus Emulator

## Goal

Set up the Azure Service Bus Emulator locally using Docker Compose and become familiar with its container lifecycle, configuration and basic health checks.

## Tasks

1. Create an `emulator` directory in the solution root.
2. Create a `Config.json` file inside the `emulator` directory.
3. Configure the default emulator namespace (`sbemulatorns`), leaving queues and topics empty for now.
4. Create a `.env` file in the solution root to define the environment variables required by Docker Compose:
   - `CONFIG_PATH`: path to the emulator configuration file.
   - `ACCEPT_EULA`: acceptance of the emulator and SQL Server license terms.
   - `MSSQL_SA_PASSWORD`: SQL Server administrator password.
   - `EMULATOR_HTTP_PORT`: emulator management and health-check port.
   - `SQL_WAIT_INTERVAL`: time to wait for SQL Server initialization.
5. Create a `.env.example` template without actual credentials.
6. Add `.env` to `.gitignore` to prevent committing local credentials.
7. Create a `compose.yaml` file in the solution root.
8. Configure the SQL Server 2022 container required by the emulator.
9. Configure the Azure Service Bus Emulator container using the official Microsoft image.
10. Configure the emulator to use the SQL Server container through the Docker Compose network.
11. Mount `emulator/Config.json` into the emulator container.
12. Configure port mappings:
    - Host port `5673` → container port `5672` (AMQP).
    - Host port `5300` → container port `5300` (management and health-check API).
13. Configure both containers to use the same Docker network.
14. Validate the Docker Compose configuration.
15. Start the containers using Docker Compose.

## Testing

- Validate the configuration using `docker compose config`.
- Start the environment using `docker compose up -d`.
- Check container status using `docker compose ps`.
- Inspect emulator logs using `docker compose logs emulator`.
- Inspect SQL Server logs using `docker compose logs mssql`.
- Verify that both containers are running.
- Check the emulator health endpoint at `http://localhost:5300/health`.
- Stop and restart the environment using Docker Compose.
- Verify that the emulator becomes available again after restarting.

## Constraints

- Use Docker Compose.
- Use the official Microsoft Azure Service Bus Emulator image.
- Use SQL Server 2022 as the emulator's dependency.
- Do not use an Azure subscription or deploy resources to Azure.
- Do not reuse the existing Windows SQL Server installation.
- Do not install SQL Server or Service Bus directly on Windows.
- Keep the SQL Server container accessible only through the internal Docker network.
- Use host port `5673` to avoid conflicts with RabbitMQ, which uses host port `5672`.
- Do not install Azure Service Bus SDK packages yet.
- Do not implement Producer or Consumer functionality.
- Keep the initial namespace empty; queues and topics will be introduced in subsequent exercises.

## Expected result

A working local Azure Service Bus Emulator environment managed through Docker Compose, with its SQL Server dependency, a valid configuration file and a successful health check.

# Exercise 2 — Queue Messaging: Producer and Consumer

## Goal

Implement asynchronous message communication between a Producer and a Consumer using an Azure Service Bus Queue.

Understand how to send, receive and settle messages using the Azure Service Bus .NET SDK.

## Tasks

1. Configure a Queue named `orders-queue` in the emulator's `Config.json`.
2. Restart the emulator to apply the new Queue configuration.
3. Install the `Azure.Messaging.ServiceBus` NuGet package in Producer and Consumer.
4. Configure the Service Bus connection string and Queue name in both applications.
5. Define a shared message contract in `AzureServiceBusDemo.Contracts`.
6. Configure the Producer to create a `ServiceBusClient` and a `ServiceBusSender`.
7. Implement an HTTP endpoint in the Producer to publish messages to `orders-queue`.
8. Serialize the message contract and send it using `ServiceBusMessage`.
9. Configure the Consumer to create a `ServiceBusProcessor` for `orders-queue`.
10. Configure the Consumer to listen for incoming messages and handle processing errors.
11. Deserialize incoming messages and process their content.
12. Complete messages after successful processing using `CompleteMessageAsync()`.

## Testing

- Start the Azure Service Bus Emulator using Docker Compose.
- Verify that the emulator is healthy.
- Start the Producer and Consumer applications.
- Send a message through the Producer API using Swagger or an `.http` file.
- Verify that the Consumer receives and processes the message.
- Publish several messages and verify that they are consumed.
- Stop the Consumer while the emulator and Producer remain running.
- Publish additional messages and verify that they remain pending in the Queue.
- Restart the Consumer and verify that it processes the pending messages.
- Verify that successfully completed messages are not delivered again.
- Verify that the Consumer handles message processing errors.

## Constraints

- Continue using the existing `AzureServiceBusDemo` solution.
- Keep the existing Producer / Consumer / Contracts architecture.
- Use the Azure Service Bus Emulator.
- Use a single Queue.
- Use the `Azure.Messaging.ServiceBus` SDK.
- Use `ServiceBusProcessor` for message consumption.
- Use Peek-Lock mode and manual message completion.
- Do not introduce Topics or Subscriptions yet.
- Do not implement message filters yet.
- Do not implement retries or advanced Dead-Letter Queue handling yet.
- Do not use an Azure subscription or deploy resources to Azure.
- Do not introduce database persistence.
- Keep the focus on Queue-based messaging.

## Expected result

A working asynchronous messaging implementation using Azure Service Bus, with an independent Producer and Consumer communicating through a Queue.

Messages must be sent, received, processed and explicitly completed using the Azure Service Bus .NET SDK.

# References

- [Azure Service Bus Emulator — Overview (Microsoft Learn)](https://learn.microsoft.com/en-us/azure/service-bus-messaging/overview-emulator)
  Official documentation covering features, limitations and capabilities of the emulator.

- [Azure Service Bus .NET client library (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/api/overview/azure/messaging.servicebus-readme)
  Official .NET SDK documentation covering clients, senders, receivers and message processing.

- [Test locally using the Azure Service Bus Emulator (Microsoft Learn)](https://learn.microsoft.com/en-us/azure/service-bus-messaging/test-locally-with-service-bus-emulator)
  Setup instructions, Docker configuration, connection strings and health checks.

- [Azure Service Bus Emulator — Docker Hub](https://hub.docker.com/r/microsoft/azure-messaging-servicebus-emulator)
  Official Microsoft container image reference, usage instructions, environment variables and configuration examples.

- [Azure Service Bus Emulator Installer (GitHub)](https://github.com/Azure/azure-service-bus-emulator-installer/)
  Official repository containing installation scripts, Docker Compose examples and configuration files.