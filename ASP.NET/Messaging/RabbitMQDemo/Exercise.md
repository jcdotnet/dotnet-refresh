# Exercise 1 — Set up RabbitMQ

## Goal

Set up a RabbitMQ instance locally using Docker Compose and become familiar with its management interface and basic container operations.

## Tasks

1. Create a `compose.yaml` file in the root directory of the solution.
2. Configure a RabbitMQ service using the official Docker image with the Management Plugin enabled.
3. Configure port mapping for:
   - `5672`: AMQP protocol (client connections).
   - `15672`: RabbitMQ Management UI.
4. Configure default credentials using environment variables.
5. Configure persistent storage using a Docker named volume.
6. Start RabbitMQ using Docker Compose.
7. Access the RabbitMQ Management UI.
8. Stop and restart RabbitMQ using Docker Compose.
9. Inspect the container status and logs.
10. Verify that RabbitMQ starts successfully and is accessible.

## Testing

- Start RabbitMQ using `docker compose up -d`.
- Check the container status using `docker compose ps`.
- Inspect container logs using `docker compose logs`.
- Open the Management UI at `http://localhost:15672`.
- Log in using the configured credentials.
- Verify that RabbitMQ is running and its node is operational.
- Stop and restart the service.
- Verify that RabbitMQ becomes available again after restarting.


## Expected result

A working RabbitMQ instance managed through Docker Compose, accessible through AMQP and the Management UI, with persistent storage and a basic understanding of its container lifecycle.

# Exercise 2 — First Message: Producer and Consumer

## Goal

Understand the basic messaging workflow by publishing messages from a Producer application and consuming them from a separate Consumer application through RabbitMQ.

## Tasks

1. Define a message contract in RabbitMQDemo.Contracts.
2. Install the RabbitMQ.Client NuGet package in Producer and Consumer.
3. Configure the RabbitMQ connection settings in both applications.
4. Define a queue name shared by Producer and Consumer.
5. Establish a connection and channel to RabbitMQ from the Producer.
6. Declare the queue before publishing messages.
7. Implement an HTTP endpoint in Producer to publish messages.
8. Publish messages to the queue using RabbitMQ's default exchange.
9. Establish a connection and channel to RabbitMQ from the Consumer.
10. Configure the Consumer to listen for incoming messages.
11. Deserialize incoming messages and process their content.
12. Acknowledge messages after successful processing.

## Testing

- Start RabbitMQ using Docker Compose.
- Start the Consumer application.
- Send a message through the Producer API using Swagger.
- Verify that the Consumer receives and processes the message.
- Publish several messages and verify that they are consumed.
- Stop the Consumer while RabbitMQ remains running.
- Publish additional messages and inspect the queue in RabbitMQ Management UI.
- Restart the Consumer and verify that it processes the pending messages.
- Verify that successfully acknowledged messages are removed from the queue.

## Constraints

- Keep Producer and Consumer as independent applications.
- Use RabbitMQ as the messaging broker.
- Use the default exchange for this exercise.
- Use a single queue.
- Do not introduce custom exchanges or routing configurations yet.
- Do not introduce retries or dead-letter queues yet.
- Do not use a database.
- Keep the implementation focused on basic message delivery and consumption.

## Expected result

A working asynchronous messaging flow in which the Producer publishes messages to RabbitMQ and the independent Consumer receives and processes them without direct communication between the two applications.

# Exercise 3 — Direct Exchange and Routing Keys

## Goal

Understand how custom exchanges, bindings and routing keys work in RabbitMQ by implementing message routing with a Direct Exchange.

Extend the existing Producer/Consumer implementation without replacing the basic messaging flow from Exercise 2.

## Tasks

1. Define the names of a custom Direct Exchange, two queues and their routing keys.
2. Declare a Direct Exchange named `orders.direct`.
3. Declare two queues:
   - `orders.created`
   - `orders.cancelled`
4. Create bindings between the exchange and the queues:
   - `order.created` → `orders.created`
   - `order.cancelled` → `orders.cancelled`
5. Add a new HTTP endpoint in the Producer to publish messages with a specified routing key.
6. Publish messages to `orders.direct` using the routing key supplied by the request.
7. Configure the Consumer to listen for messages from both queues.
8. Process received messages and log which queue received each message.

## Testing

- Start RabbitMQ using Docker Compose.
- Start the Producer and Consumer applications.
- Publish a message using the routing key `order.created`.
- Verify that the message is routed to `orders.created`.
- Publish another message using the routing key `order.cancelled`.
- Verify that the message is routed to `orders.cancelled`.
- Stop the Consumer temporarily and publish messages to both routing keys.
- Inspect the queues in RabbitMQ Management UI and verify that each message is in the expected queue.
- Restart the Consumer and verify that it receives and acknowledges the pending messages.
- Verify that messages published through the original Exercise 2 endpoint still work using the default exchange and `demo-queue`.

## Constraints

- Continue using the existing `RabbitMQDemo` solution.
- Keep the existing Producer/Consumer architecture.
- Preserve the original Exercise 2 messaging flow.
- Use a custom Direct Exchange.
- Use two queues and explicit bindings.
- Use routing keys to determine message destinations.
- Do not introduce Fanout or Topic Exchanges yet.
- Do not implement retries or Dead-Letter Queues yet.
- Do not introduce database persistence.
- Keep the focus on exchanges, bindings and routing.

## Expected result

A working Producer/Consumer implementation supporting both the original default exchange flow and a custom Direct Exchange with multiple queues and routing keys.