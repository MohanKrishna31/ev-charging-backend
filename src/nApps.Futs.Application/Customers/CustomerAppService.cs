using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Users;

namespace nApps.Futs.Customers;

[Authorize]
public class CustomerAppService : FutsAppService, ICustomerAppService
{
    private readonly ICurrentCustomer _currentCustomer;

    private readonly ICustomerRepository _customerRepository;

    public CustomerAppService(ICurrentCustomer currentCustomer, ICustomerRepository customerRepository)
    {
        _currentCustomer = currentCustomer;
        _customerRepository = customerRepository;
    }
    public virtual async Task<CustomerProfileDto> GetProfileAsync()
    {
        var customer = await _currentCustomer.GetAsync();

        return ObjectMapper.Map<Customer, CustomerProfileDto>(customer);
    }
    public virtual async Task<CustomerProfileDto> UpdateProfileAsync(UpdateCustomerDto input)
    {
        var customer = await _currentCustomer.GetAsync();

        customer.UpdateProfile(
            input.FullName,
            input.Email,
            input.DateOfBirth,
            input.Gender,
            input.PreferredLanguage);

        await _customerRepository.UpdateAsync(customer);

        return ObjectMapper.Map<Customer, CustomerProfileDto>(customer);
    }
    public virtual async Task DeleteAccountAsync()
    {
        var customer = await _currentCustomer.GetAsync();

        customer.DeleteAccount();

        await _customerRepository.UpdateAsync(customer);

        // In a later phase we can also:
        // - Disable the IdentityUser
        // - Revoke refresh tokens
        // - Publish a distributed event
        // - Schedule data cleanup according to retention policies
    }
}