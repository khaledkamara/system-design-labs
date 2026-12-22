# ClinicHub starter (PHP)

ClinicHub as Chapter 1 finds it: one application and one database, with the booking rules, the SQL and the call to
the SMS provider all inside one controller. Use it to explore the "before" picture, and for the hands-on part of
Lab 1.1. Plain PHP, plus [Attritect for PHP](https://github.com/khaledkamara/Attritect.PHP) for the settings screens.

```bash
# from the PHP folder, once: composer install
php -S localhost:5080 00-ClinicHub-Starter/public/index.php
cd 00-ClinicHub-Starter && ../vendor/bin/phpunit      # 3 tests, all pass
```

```bash
curl -i -X POST localhost:5080/api/bookings -H "Content-Type: application/json" -d '{"sessionId":3,"patientId":1}'
curl -H "X-Chain: 1" localhost:5080/api/crud/insurance-companies
curl -H "X-Chain: 2" localhost:5080/api/crud/insurance-companies
```

The first call's `Server-Timing` header has one entry per hop. The fake SMS provider is slow (300 to 1,200 ms) and
fails about one call in ten: book a few times and watch what the patient gets when it fails.

| Path | What it is |
|---|---|
| `src/BookingsController.php` | The old booking code: book, cancel, list |
| `src/SmsProvider.php` | A stand-in for the outside SMS provider |
| `src/ClinicModel.php`, `DoctorModel.php`, `InsuranceCompanyModel.php` | Settings screens as Declared Pages, run by Attritect |
| `src/Settings.php` | The Attritect engine and seed data |
| `src/HopTimer.php` | Times each hop for the `Server-Timing` header |
| `src/Request.php`, `Response.php`, `Router.php` | Just enough web framework |
| `src/Database.php` | Tables and seed data (Nile Care and Rahma) |

Sign-in is a demo: the `X-Chain` header picks the clinic chain. Never ship that.
