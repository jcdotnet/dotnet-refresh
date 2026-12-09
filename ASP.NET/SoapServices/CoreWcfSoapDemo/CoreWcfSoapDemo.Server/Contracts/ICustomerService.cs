using CoreWCF;
using CoreWcfSoapDemo.Server.Models;

namespace CoreWcfSoapDemo.Server.Contracts;

[ServiceContract]
public interface ICustomerService
{
    [OperationContract]
    Customer GetCustomer(int id);
}
