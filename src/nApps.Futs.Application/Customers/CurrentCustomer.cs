using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Users;

namespace nApps.Futs.Customers;

public class CurrentCustomer : ICurrentCustomer, ITransientDependency
{
    private readonly ICurrentUser _currentUser;
    private readonly CustomerManager _customerManager;

    public CurrentCustomer(ICurrentUser currentUser,CustomerManager customerManager)
    {
        _currentUser = currentUser;
        _customerManager = customerManager;
    }

    public async Task<Customer> GetAsync()
    {
        return await _customerManager.GetAsync(_currentUser.GetId());
    }

    public async Task<Customer?> FindAsync()
    {
        return await _customerManager.FindAsync(_currentUser.GetId());
    }
}
