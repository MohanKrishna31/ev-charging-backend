using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Services;
using Volo.Abp.Guids;

namespace nApps.Futs.Customers;

public class CustomerManager : DomainService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IGuidGenerator _guidGenerator;

    public CustomerManager(ICustomerRepository customerRepository,IGuidGenerator guidGenerator)
    {
        _customerRepository = customerRepository;
        _guidGenerator = guidGenerator;
    }

    public async Task<Customer> FindOrCreateAsync(Guid identityUserId,string mobileNumber)
    {
        var customer = await _customerRepository.FindByIdentityUserIdAsync(identityUserId);

        if (customer != null)
        {
            customer.UpdateLastLogin();

            await _customerRepository.UpdateAsync(customer);

            return customer;
        }

        customer = new Customer(_guidGenerator.Create(),identityUserId,mobileNumber);

        customer.UpdateLastLogin();

        await _customerRepository.InsertAsync(customer);

        return customer;
    }
    public async Task<Customer> GetAsync(Guid identityUserId)
    {
        var customer = await _customerRepository.FindByIdentityUserIdAsync(identityUserId);

        if (customer == null)
        {
            throw new BusinessException("Customer.NotFound");
        }

        return customer;
    }
    public async Task<Customer?> FindAsync(Guid identityUserId)
    {
        return await _customerRepository.FindByIdentityUserIdAsync(identityUserId);
    }
    public async Task<Customer> GetByMobileAsync(string mobile)
    {
        var customer =await _customerRepository.FindByMobileAsync(mobile);

        if (customer == null)
        {
            throw new BusinessException("Customer.NotFound");
        }

        return customer;
    }
    public async Task<bool> ExistsAsync(Guid identityUserId)
    {
        return await _customerRepository.FindByIdentityUserIdAsync(identityUserId) != null;
    }
}
