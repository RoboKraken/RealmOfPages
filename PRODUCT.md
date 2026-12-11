# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Users

- **Primary: young readers (pupils and students)** who want to read more and stay motivated through levels, badges, streaks and a monthly leaderboard. They open the app briefly after a reading session to log pages, check progress and see what they unlocked; they mostly use a phone.
- **Moderators** work through the review queue, run reading challenges, contests and events, and track redeemed prizes; they mostly use a laptop.
- **Administrators** manage accounts and roles, the book catalog, the genre tree, complexity coefficients and inactivity rules; they mostly use a laptop.

## Product Purpose

Realm of Pages is a reading tracker that turns reading into a progression game: finished books, approved reviews and completed challenges earn XP, XP raises the reader's level and unlocks genres, and the community side (reviews, friends, groups, recommendations, events) keeps them coming back. Success means a reader logs progress regularly and sees clearly what that progress earned them.

It is also a university software-engineering team project, so it is shown in a live demo by role (reader → moderator → administrator).

## Positioning

Unlike a plain reading log, Realm of Pages has a progression system with real rules: complexity multipliers on book XP, genre unlocking by XP thresholds, weekly badges, achievements such as „Pasăre de noapte” and „Jaguarul”, and challenge bonuses that pause after inactivity and resume after consecutive reading days. Reviews are moderated before they count.

## Operating Context

- Readers: short, frequent sessions right after reading, mostly on a phone; occasional longer sessions to browse the community, contests and leaderboard.
- Moderators and administrators: longer working sessions on a laptop, processing queues and editing forms.
- Demo: the README scenario is presented live with three demo accounts (`cititor`, `moderator`, `administrator`) and a fixed demo date.
- All dates and times are evaluated in the Europe/Bucharest time zone.

## Capabilities and Constraints

- Stack: Blazor Server (interactive server components) + ASP.NET Core minimal API + EF Core + PostgreSQL, .NET 10. The UI lives in `realm-of-pages/Components/Realm.razor` with styles in `realm-of-pages/wwwroot/realm.css`.
- Reader: journal with page progress and finish date, levels, streak, badges, XP history, genre map and unlocking, reviews (min. 80 characters, optional contest), monthly leaderboard, contests and prizes, friends, groups with discussions, book suggestions, recommendations between friends, reading events, notifications.
- Moderator: review queue with approve/reject (reason required), challenges with XP, contests with prizes, prize redemption, reading events.
- Administrator: roles and account blocking, book catalog, genre tree, complexity coefficients, inactivity rules, approval of book suggestions.
- The demo flow in the README must keep working identically, with the same texts and displayed values (e.g. „Nivel 5 · Ucenic al Paginilor”, „800/1000 XP”, „+150 XP”, „Level Up! Nivel 6”).
- The team will explore several design variants on separate git branches and choose one.

## Brand Commitments

- Name: „Realm of Pages”.
- Voice: playful fantasy-game tone (level titles like „Ucenic al Paginilor”, „Level Up!”, badge names), kept in Romanian.
- All interface text stays in Romanian with correct diacritics (`<html lang="ro">`).
- Binding direction from the team: the look leans Victorian / fantasy, and a distinctive, whimsical site takes priority over formal accessibility targets (no WCAG level is required).

## Evidence on Hand

- Seed catalog: four classic books (Crimă și pedeapsă, Micul prinț, Metamorfoza, Mândrie și prejudecată) and their genres, created at first start.
- Demo accounts and scenario described in the README.
- Team style notes in `../idei stil/` (two screenshots and a font note); not yet confirmed as binding.
- No real users, testimonials, metrics or press exist; do not fabricate any.

## Product Principles

1. Progress is visible immediately: after any action the reader sees what it earned (XP, level, badge, unlock).
2. Logging a reading session is quick and works well on a phone.
3. Game rules are explained, not hidden: thresholds, multipliers and pauses are shown where they apply.
4. Staff tools favor clarity and safe actions over flair: queues, forms and confirmations are scannable and unambiguous.
5. Every role's features stay reachable in a live demo without detours.
