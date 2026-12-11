---
version: 1
slug: "realm-of-pages-components-realm-razor"
primary_target: "realm-of-pages/Components/Realm.razor"
related_targets: ["realm-of-pages/wwwroot/realm.css"]
---

# Reader dashboard (Panou)

Scope: the reader's „Panou” tab in `realm-of-pages/Components/Realm.razor`, plus the shared frame (header, index rail, buttons, forms, panels) in `realm-of-pages/wwwroot/realm.css` so every other page inherits the new world.
Mode: Operate. Audience: young readers logging pages right after a session, on phone and laptop.
Job: see level, XP and streak at a glance; log pages for the book in progress without leaving the dashboard; notice challenges, notifications and friends' activity.
Constraints: Romanian copy unchanged; demo values („Nivel 5”, „Ucenic al Paginilor”, „800 / 1000 XP”, „7 zile”, „Level Up! Nivel 6”) visible as before; no WCAG target (team decision), but text stays readable on a projector.
User steer on the chosen card: more colour on the page, less skin-tone monochrome; a lighter Victorian Yale blue and rosy taupe.

## Direction contract

THESIS: The dashboard is a page from a nineteenth-century lexicon of the reader's own reading: black text set to a measure, guide words naming the span in view, and every reward held inside a bordered colour plate. It refuses the reading-app default of stat tiles and rounded cards.

OWN-WORLD: Engraving black on a cool uncoated stock, with page-scale colour fields: a lighter Yale blue (#4d7596) index rail, rosy taupe (#c08f7d) plate grounds and head band, vermilion for the one primary action, emerald and ultramarine labels, chrome yellow for earned marks. Double-ruled plate frames, hairline rules, tracked small caps for labels, Viaoda Libre display, Libre Caslon Text body. Locked states are hatched.

STORY: The reader sees their level plate and the book in progress first, logs today's pages in one field, then reads down to challenges, notifications and friends; a level-up is announced inside the plate.

FIRST VIEWPORT: Head band with brand, guide words and account; Yale-blue thumb index on the left; centre column leads with „Citești acum” as the entry (title, author, complexity, pages, page logger with vermilion „Salvează progresul”); right shoulder holds Planșa I (Nivel, title, XP meter in segmented colour strip), Planșa II (streak), Planșa III (genre map). On phone the index becomes a horizontal tab strip and Planșa I sits above the entry.

FORM: Challenger „rw-lexicon-shoulder-and-plate”, chosen over the assigned board-game direction; seed:aa883108572eaeaa.

FINISH: "unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance"

Signature move: guide words in the head band are recomputed from the first and last section heading in view as the page scrolls, on every page of the app.
