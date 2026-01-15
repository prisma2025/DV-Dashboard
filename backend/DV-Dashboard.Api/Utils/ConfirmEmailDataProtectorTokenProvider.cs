using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace DvDashboard.Api.Utils;

public class ConfirmEmailDataProtectorTokenProvider<TUser>: DataProtectorTokenProvider<TUser> where TUser:class
{
    public ConfirmEmailDataProtectorTokenProvider(IDataProtectionProvider dataProtectionProvider, IOptions<ConfirmEmailDataProtectorTokenProviderOptions> options, 
        ILogger<DataProtectorTokenProvider<TUser>> logger): base(dataProtectionProvider, options,logger)
    {    
    }
}

public class ConfirmEmailDataProtectorTokenProviderOptions: DataProtectionTokenProviderOptions { }
