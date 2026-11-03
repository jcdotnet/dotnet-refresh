# Facade Pattern — Design Notes

## Principle Overview

The Facade pattern provides a simplified interface to a complex subsystem. It hides the subsystem's internal complexity and provides clients with a single entry point to interact with multiple components.

## Exercise 1 — Report Generation System

### Initial Design

The client code was responsible for instantiating and coordinating four independent subsystems:

- `DataRetriever`: retrieves report data.
- `DataValidator`: validates the retrieved data.
- `PdfReportGenerator`: generates the PDF report.
- `EmailSender`: sends the report by email.

### Identified Design Problem

The client was tightly coupled to all four subsystems and had to know their individual responsibilities and execution order.

This made the workflow harder to reuse and maintain. Other parts of the application would need to duplicate the same coordination logic.

### Refactoring Goal

Introduce a `ReportFacade` that provides a single entry point through `GenerateAndSendReport()`.

The facade coordinates the existing subsystems and hides their interaction details from the client.

Each subsystem retains its own responsibility, while the facade centralizes the workflow.