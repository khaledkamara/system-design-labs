from clinichub.identity.contracts import CurrentUser


class RoomsPage:
    """The rooms settings screen. Needs to know who is signed in."""

    def __init__(self, user: CurrentUser) -> None:
        self._user = user

    @property
    def can_edit(self) -> bool:
        return self._user.has_permission("rooms.edit")
