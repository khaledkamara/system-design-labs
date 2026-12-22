namespace ClinicHub.Identity.Contracts
{
    public interface ICurrentUser
    {
        string UserId { get; }
        int ChainId { get; }
        bool HasPermission(string permission);
    }
}

namespace ClinicHub.Identity.Internal
{
    public sealed class ClaimsCurrentUser : Contracts.ICurrentUser
    {
        public string UserId => "demo";
        public int ChainId => 1;
        public bool HasPermission(string permission) => true;
    }
}
