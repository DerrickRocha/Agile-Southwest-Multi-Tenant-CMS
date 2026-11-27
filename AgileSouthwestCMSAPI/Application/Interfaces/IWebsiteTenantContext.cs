namespace AgileSouthwestCMSAPI.Application.Interfaces;

public interface IWebsiteTenantContext
{
    public int TenantId { get; set; } 
}

public class WebsiteTenantContext() : IWebsiteTenantContext
{
    public int TenantId { get; set; }
}