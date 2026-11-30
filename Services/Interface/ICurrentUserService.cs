namespace Qlabs.Services.Interface
{
    public interface ICurrentUserService
    {
        int UserBioId { get; }
        string? UserName { get; }
    }
}
