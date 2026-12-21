using Abp.Application.Services;
using Abp.Authorization;
using Abp.IdentityFramework;
using Abp.Runtime.Session;
using TOEIC.Authorization.Roles;
using TOEIC.Authorization.Users;
using TOEIC.MultiTenancy;
using Microsoft.AspNetCore.Identity;
using System;
using System.Threading.Tasks;

namespace TOEIC;

/// <summary>
/// Derive your application services from this class.
/// </summary>
public abstract class TOEICAppServiceBase : ApplicationService
{
    public TenantManager TenantManager { get; set; }

    public UserManager UserManager { get; set; }

    protected TOEICAppServiceBase()
    {
        LocalizationSourceName = TOEICConsts.LocalizationSourceName;
    }

    protected virtual async Task<User> GetCurrentUserAsync()
    {
        var user = await UserManager.FindByIdAsync(AbpSession.GetUserId().ToString());
        if (user == null)
        {
            throw new Exception("There is no current user!");
        }

        return user;
    }

    protected async Task EnsureLecturerAccessAsync()
    {
        var user = await GetCurrentUserAsync();
        if (!await UserManager.IsInRoleAsync(user, StaticRoleNames.Tenants.Admin))
        {
            throw new AbpAuthorizationException("Tài khoản không có quyền truy cập chức năng giảng viên.");
        }
    }

    protected virtual Task<Tenant> GetCurrentTenantAsync()
    {
        return TenantManager.GetByIdAsync(AbpSession.GetTenantId());
    }

    protected virtual void CheckErrors(IdentityResult identityResult)
    {
        identityResult.CheckErrors(LocalizationManager);
    }
}
