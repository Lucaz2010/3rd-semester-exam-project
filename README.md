# Business Esbjerg – Holiday Resource Planning

A distributed system where employees at Business Esbjerg apply for holiday and the accounting department approves requests and keeps an overview of every employee's holiday balance, following the Danish Holiday Act (weeks 1–5) and the 6th holiday week (KL 05.11).

## Links

| What | URL |
|---|---|
| Client (React) | https://business-esbjerg-holiday-client-examproj.fly.dev |
| API (Swagger) | https://business-esbjerg-holiday-api-examproj.fly.dev/swagger |
| Repository | https://github.com/Lucaz2010/3rd-semester-exam-project |

> The API and database sleep when idle (Fly.io auto-stop, Neon autosuspend). The first request after a few minutes can take 5–10 seconds.

### Demo users

| Username | Password | Role |
|---|---|---|
| anna | Employee1! | Employee (full time) |
| peter | Employee2! | Employee (part time, no Fridays) |
| karen | Accounting1! | Accounting |
| admin | Admin1234! | Admin |

Demo accounts only, no real data.

---

## Architecture

Two independent applications and a cloud database:

```
React client (Fly.io, nginx)  --HTTPS/JSON + JWT-->  .NET Web API (Fly.io)  --Linq2DB-->  PostgreSQL (Neon)
```

### Server (`/server`)

| Project | Responsibility |
|---|---|
| `Api` | Controllers, `Program.cs` (DI, JWT, CORS, NSwag, table creation + seeding), `MyExceptionHandler` (maps exceptions to 400/401/404/500) |
| `Service` | Business logic: `UserService`, `HolidayService`, `HolidayCalculator`, `HolidayRules`, `RuleService`, DTOs, `Argon2PasswordHasher`, `JwtTokenService` |
| `Infrastructure` | Linq2DB `AppDbConnection` and entities (`User`, `HolidayRequest`, `PublicHoliday`, `RuleParameter`, `Payout`) |
| `Tests/UnitTests` | Unit tests of `HolidayCalculator` (no database) |
| `Tests/IntegrationTests` | Services + Linq2DB against an in-memory SQLite database |
| `Tests/E2E` | Playwright tests against the deployed client |

Controllers are split into `*.Queries.cs` and `*.Commands.cs` (reads vs writes).

### Client (`/client`)

React + TypeScript + Vite, React Router, Tailwind/daisyUI. The API client `src/api/Api.ts` is generated with **swagger-typescript-api** from the NSwag OpenAPI document (`bun run generate-api`).

| Route | Page | Who |
|---|---|---|
| `/login` | Login | everyone |
| `/holiday` | Own balance, holiday periods with expiry, request + cancel holiday | logged in |
| `/accounting` | Pending requests (approve/reject), cancel approved holiday, balances of all employees, leaving the company, payouts | Accounting, Admin |
| `/admin` | Create users, list users, holiday rules | Admin |

---

## How holiday is calculated

**No balance is stored in the database.** The database only stores history: users (employment start, hours per weekday), holiday requests (dates, account, status), public holidays, rule parameters and payouts. Every balance is calculated from that history each time (`Service/HolidayCalculator.cs`). This means a balance can never get out of sync with the requests.

1. **Cost of a request.** Each day costs the employee's own hours for that weekday (default Mon–Thu 7.5 h, Fri 7 h). Weekends and public holidays cost 0. A full week = 37 h.
2. **Earned.** Per calendar month of employment:
   - Weeks 1–5: 2.08 days × (weekly hours / 5) → 15.39 h/month full time.
   - Week 6: 3.083 h × (weekly hours / 37) → 37 h/year full time.
   - Starting or leaving mid-month earns in proportion to the days employed.
   - Holiday is earned at the end of each month.
3. **Periods.**
   - Weeks 1–5: earned 1 Sep – 31 Aug, usable 1 Sep – 31 Dec the following year.
   - Week 6: earned 1 Jan – 31 Dec, usable 1 May – 30 Apr after.
4. **Used.** Pending and approved requests are subtracted from the **oldest** usable period first.
5. **Validation when requesting** (`HolidayService.CreateRequest`):
   - valid account
   - end date after start date
   - starts in the future
   - contains at least one working day
   - notice of 1 month, or 3 months for a main holiday (15+ working days in May–September)
   - no overlap with own requests
   - enough available hours in the chosen account

---

## Security

### Authentication
- Passwords are hashed with **Argon2id**: random 16-byte salt, 64 MB memory, 3 iterations, stored as `hash.salt`. Verification uses `CryptographicOperations.FixedTimeEquals` to prevent timing attacks.
- Login returns a **JWT** (HMAC-SHA256, 60 min) with the claims user id, username and role. The API validates issuer, audience, lifetime and signature.
- Wrong username and wrong password return the same message, so usernames cannot be discovered.

### Authorization policies (who can access what)

| Endpoint | Anonymous | Employee | Accounting | Admin |
|---|:-:|:-:|:-:|:-:|
| `POST /User/Login` | ✅ | ✅ | ✅ | ✅ |
| `POST /User/CreateUser` | ❌ | ❌ | ❌ | ✅ |
| `GET /User/GetUsers` | ❌ | ❌ | ✅ | ✅ |
| `GET /Holiday/GetMyBalance`, `GetMyRequests` (own data only) | ❌ | ✅ | ✅ | ✅ |
| `POST /Holiday/CreateRequest` (for self) | ❌ | ✅ | ✅ | ✅ |
| `POST /Holiday/CancelRequest/{id}` (own requests only) | ❌ | ✅ | ✅ | ✅ |
| `GET /Holiday/GetRequests`, `GetAllBalances`, `GetBalance/{userId}` | ❌ | ❌ | ✅ | ✅ |
| `POST /Holiday/ApproveRequest/{id}`, `RejectRequest/{id}` | ❌ | ❌ | ✅ | ✅ |
| `POST /Holiday/EmployerCancelRequest/{id}` | ❌ | ❌ | ✅ | ✅ |
| `POST /Holiday/RegisterPayout`, `GET /Holiday/GetPayouts` | ❌ | ❌ | ✅ | ✅ |
| `POST /User/SetEmploymentEnd/{userId}` | ❌ | ❌ | ✅ | ✅ |
| `GET /Rule/GetParameters` | ❌ | ❌ | ✅ | ✅ |
| `POST /Rule/AddParameter` | ❌ | ❌ | ❌ | ✅ |

- The user id always comes from the JWT, never from the request body, so an employee cannot act on behalf of someone else.
- Only an Admin can create users and choose their role, which prevents privilege escalation.
- The client hides pages by role (`RequireRole`), but the **server is the real security boundary**.

### Secrets
No secrets are in git.
- Locally: `dotnet user-secrets` (`ConnectionStrings:DefaultConnection`, `JwtSecret`, `Seed:AdminPassword`).
- In the cloud: `fly secrets set`.
- E2E logins in GitHub Actions: repository secrets.

### Validation
- DTOs use data annotations (`[Required]`, `[MinLength]`, `[Range]`, …), checked automatically by `[ApiController]`.
- Business rules throw `ValidationException` in the service layer → 400.

### Dependencies
`Microsoft.Bcl.Cryptography` (pulled in by the JWT library) had a high-severity vulnerability (GHSA-jhxf-6qff-p2jg). It is pinned to the patched version 10.0.16.

---

## Testing strategy

Mostly **test-last (TL)**: the calculator and services were written first, then tested. The calculator was designed as a pure static class so it could be tested without a database.

| Level | Project | What | Count |
|---|---|---|---|
| Unit | `Tests/UnitTests` | `HolidayCalculator`: weekday cost, full week = 37 h, weekends/public holidays, yearly accrual, week-6 periods, mid-month start, part time, used hours, main holiday, rule changes, leaving mid-month, payouts | 22 |
| Integration | `Tests/IntegrationTests` | `HolidayService` and `UserService` with Linq2DB on in-memory SQLite: create/approve/reject/cancel, notice, overlap, balance, password hashing, login, rule service, employer cancellation, payouts | 30 |
| E2E | `Tests/E2E` | Playwright against the deployed client: wrong password, employee sees balance, employee blocked from accounting, request + cancel holiday, accounting page | 5 |

**GitHub Actions** (`.github/workflows/tests.yml`):
- On every push and PR to `main`: build, unit tests, integration tests, client build.
- On push to `main`: E2E tests as well, against the deployed system.

Run locally:
```
dotnet test server/Tests/UnitTests
dotnet test server/Tests/IntegrationTests
# E2E needs E2E_EMPLOYEE_USER, E2E_EMPLOYEE_PASSWORD, E2E_ACCOUNTING_USER, E2E_ACCOUNTING_PASSWORD
dotnet test server/Tests/E2E
```

---

## Development process

- **Branching + pull requests:** each feature on its own branch (`fix/auth-and-security`, `feature/holiday-logic`, `feature/deployment`, `feature/ci`, `feature/integration-tests`, `feature/client`, `feature/e2e`), merged through PRs.
- **Code reviews:** PRs were reviewed before merging. I worked alone, so the reviews are self-reviews, supported by AI feedback (see AI disclosure).
- **GitHub Project board:**

  _Halfway:_ The board was organised late in the project, so only the final state is shown.

  _End:_

  ![Board at the end](docs/board-end.png)

---

## Sustainability

- **Auto-stop:** API and client machines on Fly.io stop when idle, and the Neon database autosuspends. No energy is used when nobody uses the system.
- **Small images:** the client is served as static files by `nginx:alpine` (no Node server at runtime). Assets are gzip-compressed and cached for a year, so returning users download almost nothing.
- **Less data over the wire:** balances are calculated on the server and only the result is sent. No unused template assets in the client.
- **Right-sized server:** 512 MB and the workstation garbage collector (`DOTNET_gcServer=0`), after the 256 MB machine ran out of memory.
- **Fewer dependencies:** unused packages were removed (Swashbuckle, MS OpenApi, old linq2db.AspNet).

**Lighthouse**

_Before:_

![Lighthouse before](docs/lighthouse-before.png)

_After:_

![Lighthouse after](docs/lighthouse-after.png)

SEO went from 82 to 100 after adding a page title, a meta description and a valid robots.txt. Performance was 90 in the second run because the API was starting from idle (Speed Index 5.3 s).

---

## Added features

### Rules as parameters with effective dates
- The holiday rules are stored in `rule_parameters` (key, value, effective from) instead of being hardcoded: days earned per month (2.08), week-6 hours per month (3.083), notice months (1 / 3), and the main holiday rule (15 working days between May and September).
- A change is always a **new row**. Rows are never edited or deleted, and a new value cannot start in the past, so history is never rewritten.
- `HolidayRules.Get(key, date)` returns the value valid on a date. The calculator uses the value valid in each month.
- Admin adds values on the Admin page; Admin and Accounting can see the history.

### Employer cancellation with a reason
- Accounting can cancel an **approved** holiday that has **not started yet**. A reason is required and stored together with who cancelled it.
- A holiday that has started cannot be interrupted.

### Leaving the company
- Accounting sets the employee's last day of employment.
- Accrual stops on that day (exact days in the last month), so the remaining balance is what must be settled.

### Payouts (in hours)
- Accounting registers that hours from a period are paid out instead of taken. Employees cannot request payouts.
- Allowed reasons: leaving the company, 5th week not taken or transferred, week 6 not used by 30 April, holiday obstacle.
- Rules per reason:
  - the 5th week can only come from weeks 1–5 and is at most one week of the employee's own hours
  - the week-6 reason can only be used on the week-6 account
- Remaining = earned − used − paid out. Payouts are subtracted before requests, so requests cannot use paid-out hours.
- Hours only: the amount in DKK is handled by payroll (status meeting 16 Nov).

---

## Current state

**Works:**
- login with JWT and three roles
- admin creates users with their own work schedule
- employees see both balances, holiday periods and expiry dates, and request and cancel holiday
- accounting approves or rejects with a reason and sees every employee's balance and next expiry
- accounting cancels approved holiday with a reason, registers that an employee leaves, and registers payouts in hours
- admin changes holiday rules from a future date without changing history
- everything is deployed and tested in CI

**Known issues / limitations:**
- Cold start of 5–10 s after idle (see Sustainability).
- Development and production share the same Neon database. A separate Neon branch for production would be better.
- CORS allows any origin. The JWT is sent in a header (not a cookie), so the risk is limited, but it should be restricted to the client URL.
- The earning and usage periods (1 Sep – 31 Aug, 1 May – 30 Apr, …) are still fixed in `HolidayCalculator`. Only the accrual rates, notice months and main holiday rule are parameters.
- Public holidays are seeded for 2026–2027 only.
- The JWT is stored in `sessionStorage` and there is no refresh token. The user must log in again after 60 minutes.

---

## Requirements overview

✅ done · ⚠️ partly · ❌ not done · ➖ out of scope (16 Nov status meeting: money is handled by payroll, hourly-paid staff are not relevant)

| Case requirement | Status | Where / note |
|---|:-:|---|
| Employees apply for holiday, accounting approves and has an overview | ✅ | Holiday page, Accounting page |
| Two separate accounts with their own earning and usage periods | ✅ | `Weeks1To5Periods`, `Week6Periods` |
| Monthly accrual, part time, start or leave mid-month | ✅ | `MonthFraction`, `Earned` |
| Whole days → hours with the employee's own schedule | ✅ | `HoursForDay` |
| Weekends and public holidays never count | ✅ | `public_holidays` table |
| Notice rules and main holiday definition | ✅ | rule parameters |
| Expiry dates shown to employees and accounting | ✅ | Holiday periods table |
| Cancellation by the employer, with a reason | ✅ | `EmployerCancelRequest` |
| Leaving the company | ✅ | end date stops accrual, then payout |
| Payouts handled by accounting, never requested by employees | ✅ | `payouts` table, in hours |
| Rules as parameters with effective dates | ⚠️ | 7 rules are parameters; periods are fixed in code; no presets |
| Right to 15 consecutive days of main holiday | ⚠️ | used for notice, not enforced |
| Flag balances that must be taken, transferred or paid out | ⚠️ | expiry dates shown, no flag |
| Transfer agreements | ❌ | further work |
| Illness and other holiday obstacles | ❌ | further work |
| Work schedule history | ❌ | further work |
| Holiday liability in DKK, supplement and payout percentages | ➖ | payroll |
| Hourly-paid staff | ➖ | not relevant |

## Further work

| Feature | How I would build it |
|---|---|
| Work schedule history | `work_schedules` table (user, valid from, Mon–Fri from–to); the calculator uses the schedule valid on each date |
| More parameters and presets | Periods as parameters, public holidays added by the system owner, presets = ready-made sets of rule rows |
| Transfer requests | Employee requests up to 5 days to the next period, the accountant approves; transferred hours are used first |
| Illness / holiday obstacles | Register illness on a request and give the days back after the first 5 sick days |
| Cancellation as a request | Cancelling approved holiday becomes a request the accountant approves or denies |
| Holiday debt | Up to one week negative, but 0 or more on 31 August |
| Team holiday calendar | Everyone sees who is absent on each day |
| Balance on a future date | `GetBalance?asOf=...` – the calculator already takes an `asOf` date |
| Roles from the clarification | One accountant and one system owner login with organisation e-mails |
| More tests | API tests with `WebApplicationFactory`, more E2E flows (approve, reject, payout) |

---

## AI disclosure

I used **Claude Code** (Anthropic) as an assistant during the project.

Created the feature branches, wrote the commit messages and pull request descriptions, pushed the code, and ran the Fly.io deployments from the command line, all under my direction.
I reviewed every pull request myself, left the review comments, and merged them into `main`.

Other examples of AI assistance:
- Main help with Playwright E2E tests against the deployed system.
- Syntax problems, logic reviews, brainstorming the application design.


**Files generated by AI (then reviewed, tested and adjusted by me):**
- Big help on `server/Tests/E2E/HolidayE2ETests.cs`
- Big help on frontend such as  `client/src/pages/*`, `client/src/components/*`, `client/src/auth.ts`, `client/src/format.ts`
- `server/Dockerfile`, `server/fly.toml`, `client/Dockerfile`, `client/nginx.conf`, `client/fly.toml`
- `.github/workflows/tests.yml`
  
**Feedback:** AI reviewed my existing code and pointed out problems I then fixed:
- privilege escalation in `CreateUser`
- a linq2db version conflict
- a vulnerable transitive package
- the API running out of memory on Fly.io
-  Merge conflict with an old, duplicate holiday implementation on main (PR #10). Fix: kept the calculator-based version (#16).
- Payout allowed 184.7 h as "5th week not taken", which I found while testing. Fix: max one week, only from the right account (#40).
- New rules would never reach the live database, because seeding only ran on an empty table. Fix: seed each missing rule (#46).

**Text:** AI generated the first draft of this README, which I then edited. Other parts also edited with AI
