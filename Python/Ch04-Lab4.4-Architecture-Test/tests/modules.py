"""The module list the architecture test works from: each module's package, and the part others must not use."""

from dataclasses import dataclass


@dataclass(frozen=True)
class Module:
    name: str
    package: str
    internal: str


MODULES = [
    Module("Billing", "clinichub.billing", "clinichub.billing.internal"),
    Module("Notifications", "clinichub.notifications", "clinichub.notifications.internal"),
    Module("Reporting", "clinichub.reporting", "clinichub.reporting.internal"),
    Module("Scheduling", "clinichub.scheduling", "clinichub.scheduling.internal"),
    Module("Clinics", "clinichub.clinics", "clinichub.clinics.internal"),
    Module("Patients", "clinichub.patients", "clinichub.patients.internal"),
    Module("Identity", "clinichub.identity", "clinichub.identity"),
    Module("Shared", "clinichub.shared", "clinichub.shared"),
]
