# System Design: the labs

Starter code for the labs in **System Design**, the first volume of the series *From Software Developer To
Software Architect*, by The Architect.

The book follows ClinicHub, a clinic booking platform, as its team (Mona, Karim, Yara and Hassan) designs it, breaks
it and fixes it. The workbook that goes with the book has a guide and labs for every chapter. Most labs are done on
paper. The ones that ask you to write or run code start here.

## What is in this repository

| Folder | What it holds |
|---|---|
| [`C#`](C%23/) | The book's main stack: C# on .NET 10 and ASP.NET Core. Start here. |
| [`Python`](Python/) | The same labs in Python |
| [`PHP`](PHP/) | The same labs in PHP |
| [`Notes`](Notes/) | Notes for every language: how the labs work, the lab map, the decision journal, SQL Server scripts |

Each language folder has a `00-ClinicHub-Starter` and one folder per lab, named after the chapter and lab, such as
`Ch06-Lab6.3-Slow-Patient-History`. Every folder runs on its own.

## How a lab works

1. Read the chapter in the book, then the lab in the workbook.
2. Do the parts on paper first. Most labs ask for a decision before any code.
3. Open the lab's folder in your language and read its README. It says what is there and which files are yours.
4. Run the tests. Many fail at the start: they are the lab's goal, written down. Make them pass.
5. Write the decision note in your decision journal ([template](Notes/decision-journal-template.md)).

There are no answers here. The worked answers, the guides and the chapter summaries are in the workbook.

## License

The code in this repository is MIT licensed: see [LICENSE](LICENSE). Use it, change it, copy it into your own
projects.

The book *System Design* and its workbook are not part of this repository and are **not** covered by the MIT
license. Their text, labs, answers and figures are copyright of the author, all rights reserved.
