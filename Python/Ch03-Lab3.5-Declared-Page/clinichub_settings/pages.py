"""Declared Pages (Book Chapter 3), run by Attritect for Python. The engine stamps and filters chain_id (the clinic
chain, the tenant) on every read and write, so pages never mention it."""

from __future__ import annotations

from typing import Annotated

from attritect import Field, Grid, Required, SafeText, Search, Unique, crud_page


@crud_page("clinics", title="Clinics", item_title="Clinic", default_sort="name", lookup_text="name",
           permission="clinics")
class ClinicModel:
    id: int = 0
    name: Annotated[str, Grid(sortable=True), Field(), Search("contains"), Required(), SafeText(100), Unique()] = ""


# The book's example: ClinicHub's insurance companies screen.
@crud_page("insurance-companies", title="Insurance companies", item_title="Insurance company",
           default_sort="name", permission="insurance")
class InsuranceCompanyModel:
    id: int = 0
    name: Annotated[str, Grid(title="Name", sortable=True), Field(label="Name"), Required(), SafeText(100), Unique(),
                    Search("contains")] = ""
    requires_approval: Annotated[bool, Grid(title="Approval needed"), Field(label="Requires pre-approval")] = False


# Lab 3.5, step 1: declare the Rooms screen here, as RoomModel: page id "rooms", permission "rooms".
# Rooms have a clinic, a name, a floor and whether they have an ultrasound machine.
# Add it to PAGES below. tests/test_rooms_screen.py tells you when it behaves as the lab asks.

PAGES = [ClinicModel, InsuranceCompanyModel]
