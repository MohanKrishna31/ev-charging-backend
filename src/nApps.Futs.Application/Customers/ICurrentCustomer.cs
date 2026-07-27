using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace nApps.Futs.Customers;

public interface ICurrentCustomer
{
    Task<Customer> GetAsync();

    Task<Customer?> FindAsync();
}
