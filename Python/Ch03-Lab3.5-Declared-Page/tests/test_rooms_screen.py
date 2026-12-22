"""The Rooms screen as the lab describes it. These FAIL until you declare RoomModel (step 1).
They test behaviour through the HTTP API, so any declaration that behaves right passes."""


def test_a_manager_can_add_a_room(settings):
    response = settings.as_("manager")("POST", "/api/crud/rooms",
                                      {"clinicId": 1, "name": "Room 1", "floor": 0, "hasUltrasound": True})
    assert response.status == 201, response.text


def test_a_room_needs_a_name_of_at_most_50_characters(settings):
    manager = settings.as_("manager")
    assert manager("POST", "/api/crud/rooms", {"clinicId": 1, "floor": 1}).status == 400
    assert manager("POST", "/api/crud/rooms", {"clinicId": 1, "name": "x" * 51, "floor": 1}).status == 400


def test_two_rooms_in_one_clinic_cannot_share_a_name(settings):
    manager = settings.as_("manager")
    assert manager("POST", "/api/crud/rooms", {"clinicId": 2, "name": "Scan room", "floor": 2}).status == 201
    assert manager("POST", "/api/crud/rooms", {"clinicId": 2, "name": "Scan room", "floor": 3}).status == 400


def test_receptionists_search_by_name_and_sort_by_floor_but_cannot_edit(settings):
    for name, floor in (("Blue room", 3), ("Blue corner", 1), ("Red room", 0)):
        settings.as_("manager")("POST", "/api/crud/rooms", {"clinicId": 1, "name": name, "floor": floor})

    found = settings.as_("receptionist")("GET", "/api/crud/rooms?f.name=Blue&sort=floor:asc").json()
    assert [r["floor"] for r in found["items"]] == [1, 3]
    assert settings.as_("receptionist")("POST", "/api/crud/rooms", {"clinicId": 1, "name": "Mine", "floor": 1}).status == 403


def test_another_chain_never_sees_the_rooms(settings):
    settings.as_("manager", 1)("POST", "/api/crud/rooms", {"clinicId": 1, "name": "Private room", "floor": 4})
    assert settings.as_("manager", 2)("GET", "/api/crud/rooms?f.name=Private").json()["total"] == 0
