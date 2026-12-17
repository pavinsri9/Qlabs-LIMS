namespace Qlabs.Models.Enums
{
    public enum LogoutType
    {
        Manual,         // User clicked Sign Out or closed browser tab
        SessionExpired  // Frontend 15-minute inactivity auto-logout or session expiry
    }
}
