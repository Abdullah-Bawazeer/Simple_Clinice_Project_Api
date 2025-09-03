namespace SimpleClinic.Services.IServices
{
    public interface ICurrentUserService
    {
          string? UserId { get;}
          string? UserName { get;}
          string? Role { get;}
          bool IsInRole (string role);
          bool IsAuthenticated { get; }
    }
}
