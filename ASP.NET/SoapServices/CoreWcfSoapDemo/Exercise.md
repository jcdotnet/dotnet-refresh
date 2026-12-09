
# CoreWcfSoapDemo

## Overview

This exercise explores how to implement and consume SOAP web services using CoreWCF and modern .NET.

The goal is to understand how SOAP services are hosted in ASP.NET Core, how service contracts are defined, 
how WSDL is used to generate client proxies, and how XML serialization works in .NET.

## Objectives

- Understand how CoreWCF integrates with ASP.NET Core.
- Define and implement SOAP service contracts.
- Configure SOAP endpoints and bindings.
- Publish and inspect WSDL metadata.
- Generate a .NET client proxy from WSDL.
- Consume SOAP operations asynchronously.
- Work with XML serialization using `XmlSerializer`.
- Control XML representation using serialization attributes.
- Understand the relationship between XML serialization and SOAP messages.

---

## Exercise 1 — Create a SOAP Service with CoreWCF

Create a SOAP service hosted in ASP.NET Core using CoreWCF.

### Tasks

- Add the required CoreWCF packages (= unlike WCF on .NET Framework, CoreWCF requires additional packages)
- Configure CoreWCF in the ASP.NET Core application.
- Define a service contract using `[ServiceContract]`.
- Define service operations using `[OperationContract]`.
- Implement a service class that provides the operations.
- Configure the service endpoint.

### Expected result

A running SOAP service hosted by an ASP.NET Core application.

---

## Exercise 2 — Configure SOAP Bindings and WSDL

Configure the service communication settings and expose its WSDL metadata.

### Tasks

- Configure a `BasicHttpBinding` endpoint.
- Enable WSDL metadata publication.
- Access the WSDL document through the service metadata endpoint.
- Inspect the generated WSDL.
- Identify the service operations, messages, data types and endpoint information.

### Expected result

A SOAP service exposing its WSDL contract and ready to be consumed by external clients.

---

## Exercise 3 — Generate and Use a SOAP Client

Create a .NET client application that consumes the SOAP service.

### Tasks

- Generate a client proxy from the service WSDL using `dotnet-svcutil`.
- Inspect the generated proxy classes and service operations.
- Configure the client endpoint.
- Instantiate the generated SOAP client.
- Invoke the service operations.
- Use asynchronous methods where available.
- Handle communication errors and close the client appropriately.

```powershell
# tools
dotnet tool list --global 
dotnet tool install --global dotnet-svcutil
# from client directory with the server running
dotnet-svcutil https://localhost:7130/CustomerService?wsdl
```

### Expected result

A console application capable of consuming the SOAP service through its generated client proxy.

---

## Exercise 4 — XML Serialization with XmlSerializer

Explore XML serialization and deserialization using `System.Xml.Serialization.XmlSerializer`.

### Tasks

- Create a model class representing a customer.
- Serialize an object into XML.
- Deserialize XML into a .NET object.
- Control the XML structure using `[XmlRoot]`, `[XmlElement]` and `[XmlAttribute]`.
- Inspect the resulting XML and understand how serialization attributes affect its structure.

### Expected result

A working example of XML serialization and deserialization with a customized XML representation.

### Note Why This Exercise (and exercise 5) Is Not Implemented in This Project

This exercise is intentionally not implemented as part of `CoreWcfSoapDemo`.

- **Why not implement it here?** CoreWCF already handles SOAP message serialization and deserialization automatically. 
Adding a separate `XmlSerializer` exercise would duplicate functionality that is already covered by CoreWCF.

- **Why not add a `CreateCustomer` operation?** Adding this operation could be a useful extension of the service. 
However, the SOAP contract already accepts a `Customer` object, 
and CoreWCF automatically deserializes the incoming SOAP message into that object. 
We would not need to manually deserialize XML using `XmlSerializer`.

**Decision:** Keep `CoreWcfSoapDemo` focused on SOAP services, contracts, WSDL, bindings and client communication. 

---

## Exercise 5 — XML Serialization in SOAP Contracts

Explore how XML serialization can be used in SOAP service contracts.

### Tasks

- Investigate the default serialization behavior of CoreWCF.
- Explore the use of `[XmlSerializerFormat]` on a service contract.
- Configure a SOAP operation to use XML serialization where supported.
- Inspect the XML representation of the exchanged data.
- Compare the resulting XML with the default serialization behavior.

### Expected result

An understanding of how XML serialization relates to SOAP contracts and how `XmlSerializer` can be used in CoreWCF.

---

## Exercise 6 — Final Review

Review the complete implementation and verify the communication flow between the client and the SOAP service.

### Tasks

- Run the server and client applications.
- Verify that all service operations work correctly.
- Inspect the WSDL and SOAP messages.
- Review the generated client proxy.
- Review the XML serialization examples.
- Document any relevant implementation details or limitations encountered.

### Expected result

A complete working example of a SOAP service implemented with CoreWCF and consumed by a modern .NET client.
