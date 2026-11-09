# CSV Import with BackgroundService

## Goal

Build an ASP.NET Core Web API that processes CSV files asynchronously using a BackgroundService.

## Requirements

1. Create an endpoint that accepts CSV file uploads.
2. Save the uploaded file so it can be processed later.
3. Implement a background job queue using `Channel<T>` to communicate between the Controller and the BackgroundService.
4. Enqueue each uploaded file instead of processing it directly in the Controller.
5. Return HTTP `202 Accepted` once the job has been queued.
6. Implement a BackgroundService that continuously reads pending jobs from the queue.
7. Process each CSV file asynchronously, reading and processing its records.
8. Handle cancellation and processing errors

## Constraints

- Use the built-in .NET dependency injection container.
- Register the BackgroundService using `AddHostedService<T>()`.
- Use an in-memory `Channel<T>` for the job queue.
- Do not use RabbitMQ, Kafka or external message brokers.

# JC
1. Testing de API
```bash
curl.exe -i -X POST "https://localhost:7175/api/CsvImport" -F "file=@sample.csv"
```
```
HTTP/1.1 200 OK
Content-Type: text/plain; charset=utf-8
Date: Mon, 09 Nov 2026 17:11:01 GMT
Server: Kestrel
Transfer-Encoding: chunked

CSV file is valid.
```

2. File saved to the Uploads folder
```
HTTP/1.1 200 OK
Content-Type: text/plain; charset=utf-8
Date: Mon, 09 Nov 2026 17:33:06 GMT
Server: Kestrel
Transfer-Encoding: chunked

CSV saved successfully.
```

3. Added the CsvImportQueue class to the service folder
4-5.
```
HTTP/1.1 202 Accepted
Content-Length: 0
Date: Mon, 09 Nov 2026 18:52:02 GMT
Server: Kestrel

{"message":"CSV uploaded successfully. Processing has been queued."}
```

## AI REVIEW

Review the implementation for:

- Correctness and separation of responsibilities.
- Dependency injection and service registration.
- Asynchronous processing.
- Cancellation handling.
- Error handling and resource management.