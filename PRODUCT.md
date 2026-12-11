# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Users

Primary: students and young readers (school or university) who need motivation to read regularly. They log reading progress and are pulled back by game mechanics: XP, levels, streaks, badges, unlockable genres.

Secondary, both confirmed as roles in the product:
- Moderators, who review submitted reviews and run challenges, contests and reading events.
- Administrators, who manage accounts, the book catalogue, the genre tree and the game rules.

A further audience that matters in practice: the course evaluators who watch the scripted demonstration.

## Product Purpose

Realm of Pages is a reading tracker that turns reading into a progression game. A reader records pages read, finishes books, writes reviews and takes part in a community; each of those earns XP toward levels, streaks, badges and newly unlocked genres.

It is a university course project. Success means the presentation scenario in `../README.md` ("Scenariu de prezentare", six steps) runs flawlessly in front of the evaluators, with every label and number matching the script.

## Positioning

Reading progress is the game's only input. XP comes from real pages and finished books, weighted by a book's complexity coefficient; reviews count only after a moderator approves them; genres unlock by earning XP in the parent genre. The reward loop is tied to verified reading activity rather than to time spent in the app.

## Operating Context

- Used in a desktop browser, live, during a graded demonstration that switches between four accounts (two readers, a moderator, an administrator).
- The `Demo` launch profile fixes the date to Wednesday 9 December 2026 and runs on `http://localhost:5107`; `--reset-demo` recreates the four demo accounts and their data.
- Reader workflows: dashboard (level, XP, streak, genre map, notifications, challenges), reading journal and history, library with book suggestions, reviews, monthly leaderboard, contests and prizes, profile with XP history, community (friends, groups, recommendations, events).
- Moderator workflows: review queue with approve / reasoned reject, events, contests with prizes, challenges, tracking used tickets and vouchers.
- Administrator workflows: book suggestions, catalogue, accounts and roles, inactivity rules and complexity coefficients, genre tree.

## Capabilities and Constraints

Confirmed constraints:
- The login page must keep one button per demo account (`cititor1`, `cititor2`, `moderator`, `administrator`) that fills the username and password fields, for fast account switching during the demo.
- The interface is Romanian only. Game terms such as XP, streak and Level Up stay in English.
- The README demo script must stay valid as written: its flows, labels, values and the order of steps.
- Names and game rules are fixed: the product name, level titles, badge names and XP rules are not up for renaming or rebalancing.

Game rules in force (from `../README.md` and `realm-of-pages/Gamification.cs`):
- Book XP = base XP × complexity coefficient (Scăzută ×1, Medie ×1.25, Ridicată ×1.5). Unset base XP is estimated from length, 100 XP per 560 pages.
- Level thresholds start at 200 XP and grow by 200 per level.
- An approved review grants 50 XP. The leaderboard sums XP recorded in the current month.
- After 14 days without progress, challenge bonuses are frozen until reading resumes on two consecutive days; administrators can change both thresholds.
- Dates and hours are evaluated in Europe/Bucharest.

Current implementation, recorded as fact and not as a confirmed constraint: one ASP.NET Core / Blazor Server app on .NET 10 with EF Core and PostgreSQL; a single `Realm.razor` page switches views by role and tab; styles live in `realm-of-pages/wwwroot/realm.css`.

Undecided: whether the product continues past the graded demo.

## Brand Commitments

- Name: Realm of Pages.
- Level titles: Cititor în devenire, Ucenic al Paginilor, Explorator al Paginilor.
- Badge names used in the demo script: Pasăre de noapte, Jaguarul, Cititor la recomandare, Ambasador al lecturii, Explorator al Bibliotecii, Membru al Clubului Paginilor.
- Voice: Romanian, informal second person singular ("Nu ai notificări.", "Intră în cont").

## Evidence on Hand

- `../README.md`: feature list per role, setup steps, the six-step demo script, extra verification steps.
- `realm-of-pages-schema.sql`: full database structure.
- Seed catalogue in `realm-of-pages/Gamification.cs`: four classic titles, three complexity levels, three genres.
- `../idei stil/`: two screenshots and `fonts.txt`, outside the project folder. Not reviewed during init and not confirmed as binding.
- No real users, usage data, testimonials or press exist. Do not fabricate any.

## Product Principles

1. The demo script is the specification. A change that breaks a step, a label or a number in it is a regression.
2. Progress must be legible at a glance: level, XP toward the next level and streak are the reader's first read.
3. Rewards follow real reading. Never present XP, badges or levels the rules did not grant.
4. Three roles, one product: moderator and administrator screens are working tools and stay as quick to operate as the reader's are motivating.
5. Account switching during the demo must stay a one-click action.
