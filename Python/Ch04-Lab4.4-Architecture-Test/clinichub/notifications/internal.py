from clinichub.patients.internal import PatientsDbContext


class ReminderJob:
    """Sends tomorrow's reminders. Finds the patient's phone number."""

    def __init__(self, patients: PatientsDbContext) -> None:
        self._patients = patients

    def phone_of(self, patient_id: int) -> str | None:
        return self._patients.phones.get(patient_id)
