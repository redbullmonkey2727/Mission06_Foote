# Mission06_Foote — The Joel Hilton Film Collection

IS 413 – Hilton, Mission #6

ASP.NET Core MVC web app that lets Joel Hilton catalog his movie collection.

## Features

- **Home** — Title + Joel's headshot
- **Get to Know Joel** — Links to Quick Wits Comedy and Baconsale, plus a clickable Baconsale/Kate Beckinsale photo that opens the Baconsale site
- **Add Movie** — Form with all spreadsheet fields; dropdowns for Category & Rating; yes/no Edited toggle; 25-char limit on Notes
- **Movie List** — Simple table of everything in the collection

## Tech

- ASP.NET Core MVC (.NET 10)
- Entity Framework Core with SQLite (Model-First via `EnsureCreated()`)
- Normalized schema: `Movies`, `Categories`, `Ratings`

## Running

1. Open `Mission06_Foote.csproj` in Rider (or `dotnet run` from the project folder)
2. First launch creates `Movies.sqlite` with seed data (8 categories, 4 ratings, 3 starter movies)
3. Visit `https://localhost:7260`

## Author

Jonathan Foote — BYU Marriott School of Business
