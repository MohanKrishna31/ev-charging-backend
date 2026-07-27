using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace nApps.Futs.Customers;

public interface ICustomerAppService : IApplicationService
{
    Task<CustomerProfileDto> GetProfileAsync();

    Task<CustomerProfileDto> UpdateProfileAsync(UpdateCustomerDto input);

    Task DeleteAccountAsync();
}
