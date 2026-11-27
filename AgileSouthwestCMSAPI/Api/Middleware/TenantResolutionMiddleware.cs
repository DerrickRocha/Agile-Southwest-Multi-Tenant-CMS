using System.Security.Claims;
using AgileSouthwestCMSAPI.Application.Interfaces;
using AgileSouthwestCMSAPI.Infrastructure.Persistence;
using Amazon.CognitoIdentityProvider.Model;

namespace AgileSouthwestCMSAPI.Api.Middleware;

using Microsoft.EntityFrameworkCore;

public class TenantResolutionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(
        HttpContext context,
        CmsDbContext db,
        ITenantContext tenantContext,
        IWebsiteTenantContext websiteTenantContext)
    {
        var endpoint = context.GetEndpoint();

        if (endpoint?.Metadata.GetMetadata<SkipTenantResolutionAttribute>() != null)
        {
            await next(context);
            return;
        }

        // Tenant header required
        if (!context.Request.Headers.TryGetValue(TenantHeaders.TenantId, out var tenantHeader))
        {
            throw new BadHttpRequestException("Missing X-Tenant-Id header");
        }

        if (!int.TryParse(tenantHeader, out var tenantId))
        {
            throw new BadHttpRequestException("Invalid tenant id");
        }

        if (endpoint?.Metadata.GetMetadata<SkipAuthenticationAttribute>() != null)
        {
            var tenant = await db.Tenants
                .FirstOrDefaultAsync(t => t.Id == tenantId);
            if (tenant == null)
            {
                throw new UnauthorizedAccessException("Tenant not found");
            }

            websiteTenantContext.TenantId = tenant.Id;
            await next(context);
            return;
        }

        // User must be authenticated at this point
        var user = context.User ?? throw new UnauthorizedAccessException("No user principal found");

        var sub = (user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? user.FindFirst("sub")?.Value);

        if (string.IsNullOrEmpty(sub))
        {
            throw new UnauthorizedAccessException("User not found");
        }

        var membership = await db.UserTenants
            .Where(ut => ut.TenantId == tenantId && ut.User.CognitoUserId == sub)
            .Select(ut => new
            {
                ut.User,
                ut.Tenant,
                ut
            })
            .SingleOrDefaultAsync();

        if (membership == null)
        {
            throw new ForbiddenException("User is not a member of this tenant");
        }

        tenantContext.Set(membership.User, membership.Tenant, membership.ut);

        await next(context);
    }
}