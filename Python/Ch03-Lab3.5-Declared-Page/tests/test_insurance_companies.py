"""The book's example screen. These pass from the start: read them to see what the engine does for you."""


def test_names_are_unique_within_a_chain_but_not_across_chains(settings):
    assert settings.as_("manager", 1)("POST", "/api/crud/insurance-companies", {"name": "Allianz Egypt"}).status == 201
    assert settings.as_("manager", 1)("POST", "/api/crud/insurance-companies", {"name": "Allianz Egypt"}).status == 400
    assert settings.as_("manager", 2)("POST", "/api/crud/insurance-companies", {"name": "Allianz Egypt"}).status == 201


def test_a_posted_chain_id_is_ignored(settings):
    # Over-posting: Rahma tries to create a row inside Nile Care.
    assert settings.as_("manager", 2)("POST", "/api/crud/insurance-companies",
                                      {"name": "Sneaky Insurer", "chainId": 1}).status == 201
    found = settings.as_("manager", 1)("GET", "/api/crud/insurance-companies?f.name=Sneaky").json()
    assert found["total"] == 0


def test_a_receptionist_may_look_but_not_change(settings):
    assert settings.as_("receptionist")("GET", "/api/crud/insurance-companies").status == 200
    assert settings.as_("receptionist")("POST", "/api/crud/insurance-companies", {"name": "Nope"}).status == 403
