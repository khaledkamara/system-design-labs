"""ClinicHub's simple settings screens, declared with Attritect (attritect.io), the Declared Page engine from Book
Chapter 3. Each class is a whole screen: list, search, sort, create, update, delete and a schema for the UI.
There is no chain_id here: the engine stamps and filters it on every read and write."""

from __future__ import annotations

from typing import Annotated

from attritect import (CrudEngine, CrudEngineOptions, Field, Grid, Lookup, Required, SafeText, Search,
                       SqliteStore, Unique, crud_page)


@crud_page("clinics", title="Clinics", item_title="Clinic", default_sort="name", lookup_text="name",
           permission="clinics")
class ClinicModel:
    id: int = 0
    name: Annotated[str, Grid(sortable=True), Field(), Search("contains"), Required(), SafeText(100), Unique()] = ""
    city: Annotated[str, Grid(sortable=True), Field(), Search("eq"), Required(), SafeText(60)] = ""


@crud_page("doctors", title="Doctors", item_title="Doctor", default_sort="full_name", lookup_text="full_name",
           permission="doctors")
class DoctorModel:
    id: int = 0
    full_name: Annotated[str, Grid(title="Name", sortable=True), Field(label="Name"), Search("contains"),
                         Required(), SafeText(100)] = ""
    specialty: Annotated[str, Grid(sortable=True), Field(), Search("eq"), Required(), SafeText(60)] = ""
    clinic_id: Annotated[int, Grid(title="Clinic"), Field(label="Clinic"), Required(), Lookup(ClinicModel)] = 0


@crud_page("insurance-companies", title="Insurance companies", item_title="Insurance company",
           default_sort="name", permission="insurance")
class InsuranceCompanyModel:
    id: int = 0
    name: Annotated[str, Grid(title="Name", sortable=True), Field(label="Name"), Required(), SafeText(100), Unique(),
                    Search("contains")] = ""
    requires_approval: Annotated[bool, Grid(title="Approval needed"), Field(label="Requires pre-approval")] = False


def build_engine(path: str) -> CrudEngine:
    store = SqliteStore(path)
    engine = (CrudEngine(store, CrudEngineOptions(multi_tenancy=True, tenant_property="chain_id"))
              .add_pages(ClinicModel, DoctorModel, InsuranceCompanyModel)
              .verify())
    if not store.count("InsuranceCompany", __import__("attritect").Predicate.true()):
        for table, rows in {
            "Clinic": [{"chain_id": 1, "name": "Nile Care Smouha", "city": "Alexandria"},
                       {"chain_id": 1, "name": "Nile Care Dokki", "city": "Giza"},
                       {"chain_id": 2, "name": "Rahma Heliopolis", "city": "Cairo"}],
            "Doctor": [{"chain_id": 1, "full_name": "Dr. Hany Fawzy", "specialty": "Physiotherapy", "clinic_id": 1},
                       {"chain_id": 1, "full_name": "Dr. Salma Adel", "specialty": "Dermatology", "clinic_id": 2},
                       {"chain_id": 2, "full_name": "Dr. Omar Nabil", "specialty": "Pediatrics", "clinic_id": 3}],
            "InsuranceCompany": [{"chain_id": 1, "name": "Misr Health", "requires_approval": True},
                                 {"chain_id": 1, "name": "Delta Care", "requires_approval": False},
                                 {"chain_id": 2, "name": "Cairo Medical", "requires_approval": True}],
        }.items():
            for row in rows:
                store.insert(table, "id", row)
    return engine
