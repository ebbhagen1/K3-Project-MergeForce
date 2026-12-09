
# Resurskollen

Resurskollen is a K3 team project by MergeForce. It helps visitors find equipment, view its details, and submit a loan request. The confirmation tells the visitor that their request has been received. A booking is confirmed separately.

## Current Status

The current C# console demo creates two fictional equipment items in memory and prints their descriptions. The sample items are **Kamera** and **Mikrofon**. Each description includes the item’s ID, name, and price.

The web catalogue, loan request form, server-side validation, and database storage are planned. The console data is recreated each time the program starts.

## Build and Run

You need the **.NET 10 SDK**. From the repository root, run:

```powershell
dotnet build ./K3-Project/K3-Project.csproj
dotnet run --project ./K3-Project/K3-Project.csproj
```

The expected result is two equipment descriptions in the console, one for **Kamera** and one for **Mikrofon**.

## Domain Model

Each piece of equipment belongs to one category and is kept at one location. Each loan request refers to exactly one piece of equipment. An item can receive multiple requests over time.

A loan period can last up to **14 calendar days**, including both the start date and the end date. The planned validation accepts 1–14 March and rejects 1–15 March.

- [Domain model and validation examples](docs/domain-model.md)
- [ER diagram](docs/erdplus.png)
- [Daily Scrum log](docs/daily-log.md)

## Next Steps

1. Show equipment in the web catalogue and link each item to its details page.
2. Add a form for submitting a loan request for the selected item.
3. Validate the request on the server, save it in SQL Server, and show a confirmation after the save succeeds.

## Team Workflow

We track user stories and tasks on the Kanban board. Each change starts from an updated base branch and goes through a feature branch, a focused commit, and a pull request. The PR links to its task and explains what changed, why it changed, and how it was verified. A teammate reviews the change before merge.
