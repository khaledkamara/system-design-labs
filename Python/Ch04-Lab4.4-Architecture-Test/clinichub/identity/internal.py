class ClaimsCurrentUser:
    user_id = "demo"
    chain_id = 1

    def has_permission(self, permission: str) -> bool:
        return True
