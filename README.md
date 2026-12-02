# Solicitor Finder

Finds conveyancing solicitors on [solicitors.com](https://www.solicitors.com/conveyancing.html) for a list of locations, stores them, and reports on them. Built for the InfoTrack development project as a .NET Web API with a React single-page app.

## Run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download), [Node.js](https://nodejs.org/) 22.12 or later, and [Docker](https://www.docker.com/products/docker-desktop/).

From the repository root, in three terminals:

```bash
# 1. Database (Postgres on port 5433)
docker compose up -d

# 2. API (http://localhost:5159)
dotnet run --project src/SolicitorFinder.Api

# 3. Web app (http://localhost:5173)
cd client
npm install
npm run dev
```

Open **http://localhost:5173**.

No database setup is needed. On first start the API creates the tables, adds the eight default locations and starts the first scan by itself. That scan takes about two minutes, mostly because of London (see below); the header shows its progress and the pages fill in when it finishes.

To run the tests: `dotnet test`

## Configuration

Everything is in [`src/SolicitorFinder.Api/appsettings.json`](src/SolicitorFinder.Api/appsettings.json).

| Setting | What it controls |
|---|---|
| `ConnectionStrings:Default` | **The database connection string.** It matches the Postgres container in `docker-compose.yml`. |
| `Scraper` | Site address, the "Conveyancing" search id, the pause between requests, how many pages are fetched at once, and the User-Agent. |
| `Schedule` | The nightly scan: on/off, time of day (`02:00`) and time zone (`Europe/London`). |
| `Cors:AllowedOrigins` | The address the web app is served from. |
| `DefaultLocations` | The locations added to an empty database. |

The web app calls the API at `http://localhost:5159`. Set `VITE_API_URL` in `client/.env` to change it.

## Database

Postgres 17, via Entity Framework Core migrations that are applied on startup.

[`database/schema.sql`](database/schema.sql) is the same schema as a plain SQL script, with the default locations as initial data. You do not need to run it; it is there for review, or for creating the database by hand. It is safe to run more than once.

## What the app does

- **Report** – headline figures, a comparison of locations, the top-rated firms nationally and the firms with the most offices. Selecting a location opens its solicitors.
- **Solicitors** – a searchable list (firm name, town or postcode) with filters for location, minimum rating and "newly found", sorting, paging, and CSV export of the current filters.
- **Locations** – add or remove the places to search.
- **Scan now** – runs a scan on demand. A scan also runs every night at 02:00 UK time.

## How it is built

```
src/SolicitorFinder.Core    Domain model, scraping, reporting and scheduling logic. No dependencies.
src/SolicitorFinder.Api     Web API, Entity Framework repositories, background scan services.
tests/SolicitorFinder.Tests Unit tests for the Core project.
client                      React + TypeScript single-page app (Vite).
```

A scan works like this:

1. `ScanCoordinator` starts the scan in the background and allows only one at a time. Both the **Scan now** endpoint and the nightly `NightlyScanService` go through it.
2. `ScanService` loads the saved locations and asks `LocationScraper` for each one's listings.
3. `SolicitorsComPageFetcher` submits the site's own search form; `SolicitorsComPageParser` turns the returned HTML into listings.
4. `ScanService` matches each listing to a stored office, creates it if it is new, updates its details and its first-seen and last-seen dates, and records the run.

Design choices worth knowing about:

- **The scraper is hand-written.** The brief says not to use third-party libraries for scraping, so the parser uses only `HttpClient`, string searching and `Regex` from the .NET base library. I read that rule as applying to the scraping; Entity Framework, xUnit and the UI component library are ordinary dependencies.
- **Fetching and parsing sit behind interfaces** (`ISearchPageFetcher`, `ISearchPageParser`). The parser is tested against real pages saved from the site, with no network access, and another listing site could be added as a second implementation.
- **Core has no dependencies.** Repository interfaces live in Core and are implemented in the API project, so the business logic does not know about the database.
- **`ScrapedListing` and `Solicitor` are separate.** One is what the website shows now; the other is what is kept over time.
- **The UI uses [IBM Carbon](https://carbondesignsystem.com/)**, an open-source design system, so its look and accessibility come from an established library, not custom styling.

## What I learned about the site

These shaped the design, and are the main things I would raise in a review.

- **London is a region, not a town.** Searching "London" returns an index of about 250 towns, with no solicitors. The scraper detects any such index and fetches each town page, a few at a time, then removes duplicates. Nothing is hard-coded to London.
- **The site's index contains dead links.** Two London town pages return 404. A missing town is skipped; it does not fail the scan.
- **A firm has many offices.** One firm profile can appear with different addresses in different cities. The stored record is an office, identified by profile URL plus address; offices with the same profile URL are the same firm.
- **Ratings belong to the firm.** The national ranking is therefore by firm, using a weighted score so that a firm with a handful of reviews does not outrank one with hundreds.
- **Results are capped and rotated.** A results page shows at most 75 firms, in what the site calls "fair rotation order". Each scan of a large city therefore uncovers firms that earlier scans missed. This has two effects:
  - Stored data becomes more complete than any single visit to the site.
  - "Newly found" means *new to this app since the previous scan*, not necessarily new to the site. For the capped cities it settles down after several scans.
- **Offices are never deleted when they drop out of a scan.** Given the rotation, a missing firm has usually not left. Each office keeps a last-seen date instead.
- **There are no email addresses** on the results pages, only an enquiry form.
- **Requests without a User-Agent get an empty page**, so one is set in configuration.

## API

| Method and path | Purpose |
|---|---|
| `POST /api/scans` | Start a scan. `202`, or `409` if one is running. |
| `GET /api/scans/latest` | The most recent scan and its status. |
| `GET /api/report` | Figures and tables for the report page. |
| `GET /api/solicitors` | Paged search. Query: `search`, `locationId`, `minRating`, `newOnly`, `sort`, `page`, `pageSize`. |
| `GET /api/solicitors/export` | The same search as a CSV file. |
| `GET /api/locations` | Locations with their office counts. |
| `POST /api/locations` | Add a location. |
| `DELETE /api/locations/{id}` | Remove a location and offices found only under it. |

[`src/SolicitorFinder.Api/SolicitorFinder.Api.http`](src/SolicitorFinder.Api/SolicitorFinder.Api.http) has a ready-made request for each.

## Limitations and next steps

- If one location fails, the whole scan is marked as failed. Locations already scanned keep their updates. Recording a result per location would be the next improvement.
- A full scan takes about two minutes. It runs in the background, so it does not block the user.
- The front end has no automated tests; the back-end logic does.
- There is no authentication, as the brief describes a single internal user.
- The report is calculated in memory from all offices. That is fine at this size (about 1,300 rows) and would move into SQL for a much larger dataset.
