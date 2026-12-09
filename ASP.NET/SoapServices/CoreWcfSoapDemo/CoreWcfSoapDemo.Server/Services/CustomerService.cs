using CoreWCF;
using CoreWcfSoapDemo.Server.Contracts;
using CoreWcfSoapDemo.Server.Models;

namespace CoreWcfSoapDemo.Server.Services;

public class CustomerService : ICustomerService
{
    private readonly List<Customer> _customers =
    [
        new Customer
        {
            Id = 1,
            Name = "John Doe",
            Email = "john.doe@example.com"
        },
        new Customer
        {
            Id = 2,
            Name = "Jane Doe",
            Email = "jane.doe@example.com"
        }
    ];

    public Customer GetCustomer(int id)
    {
        // Throwing a SOAP exception instead of a server exception (InvalidOperationException) if not found
        return _customers.FirstOrDefault(c => c.Id == id) ?? throw new FaultException("Customer not found");
    }

}
