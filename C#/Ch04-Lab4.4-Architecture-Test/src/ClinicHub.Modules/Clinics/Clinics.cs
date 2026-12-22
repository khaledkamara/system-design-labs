using ClinicHub.Identity.Contracts;

namespace ClinicHub.Clinics.Internal
{
    /// <summary>The rooms settings screen. Needs to know who is signed in.</summary>
    public sealed class RoomsPage(ICurrentUser user)
    {
        private readonly ICurrentUser _user = user;

        public bool CanEdit => _user.HasPermission("rooms.edit");
    }
}
