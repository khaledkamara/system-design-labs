# Lab 3.2: Ports for lab results (Python)

A small core for workbook Lab 3.2: the lab feature's own types and an empty `ports` package. Steps 1 to 4 and 6
are on paper; step 5's two ports go in `lab_results/ports/`, as `typing.Protocol` classes.

```bash
pytest                 # 1 test passes
```

When your ports exist, add a use case that uses them and a test with in-memory fakes. If the test needs a web
server, a database or a provider's SDK, a port is named for the technology instead of the need.
