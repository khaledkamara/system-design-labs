# Lab 3.2: Ports for lab results (PHP)

A small core for workbook Lab 3.2: the lab feature's own types and an empty `Ports` folder. Steps 1 to 4 and 6
are on paper; step 5's two interfaces go in `src/Ports/`.

```bash
../vendor/bin/phpunit      # 1 test passes
```

When your ports exist, add a use case that uses them and a test with in-memory fakes. If the test needs a web
server, a database or a provider's SDK, a port is named for the technology instead of the need.
