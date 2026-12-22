from collections.abc import Iterable

from clinichub.billing.internal import InvoiceEntity


class MonthlyRevenueQuery:
    def total(self, invoices: Iterable[InvoiceEntity], clinic_id: int, year: int, month: int) -> float:
        return sum(i.amount for i in invoices
                   if i.clinic_id == clinic_id and i.paid_on and (i.paid_on.year, i.paid_on.month) == (year, month))
