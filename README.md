# SantasList 🎄

A small C# console application created as a programming exercise. It keeps Santa's list of names, each marked as **Nice** or **Naughty**. The initial names are characters from the *Forgotten Realms* universe.

## Features

- View all names and their status.
- Add a name with a Nice or Naughty status.
- Handle empty names and invalid input.

## Run locally

Requires the **.NET 8 SDK**.

```bash
dotnet run
```

The menu is in Swedish. Changes are stored in memory and reset when the application restarts.

## Project files

- `Program.cs` – console menu and input handling.
- `SantaList.cs` – list of people and methods to access or add entries.
- `Person.cs` – person model.
- `Status.cs` – Nice/Naughty enum.

