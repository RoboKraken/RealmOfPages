---
version: 1
slug: "realm-of-pages-components-realm-razor"
primary_target: "realm-of-pages/Components/Realm.razor"
related_targets: ["realm-of-pages/wwwroot/realm.css"]
---

# Reader app (Realm.razor), whole reader experience

Scope: login screen, the shared shell (rail, identity), and every reader tab (Panou, Jurnal, Bibliotecă, Istoric, Profil, Concursuri, Clasament, Comunitate). Moderator and administrator screens inherit the world through shared styles.
Mode: Operate.
Audience: students and young readers; graded live demo on a desktop browser and classroom projector.
Constraints: Romanian UI; README demo script labels and numbers unchanged; four demo quick-fill buttons on login stay; pinned fonts Tangerine and Viaoda Libre (user, `idei stil/fonts.txt`); user asked for new colors, a fantasy look, and a development-only color picker for the base colors.
Open decisions: final base colors, tuned by the user with the picker.

## Direction contract

THESIS: The reader's record is an enchanted glade where reading makes things grow: XP grows a vine leaf by leaf, each streak day lights a firefly. It refuses the gold-framed game menu and the parchment-scroll fantasy default, and stays calm (user steer: "calmer").

OWN-WORLD: Moss-green rail carrying the navigation; cool lichen ground; white leaves for panels with soft lichen rules and generous radii. Foxglove purple only for the book in progress and the level title; firefly amber only for XP and earned rewards; toadstool red only on primary buttons. Locked, in-progress and earned states differ by shape too (outline leaf, half, filled leaf). Viaoda Libre for headings, Tangerine only for the level title, system UI body with tabular numerals. Five base colors (moss, foxglove, amber, toadstool, lichen); every other tone is mixed from them.

STORY: The reader sees their level, the vine of XP toward the next level, the streak fireflies and the current book first; then genre map, notifications and challenges. They open the journal, save pages, finish a book, and see each reward land as a filled amber leaf.

FIRST VIEWPORT: Left moss rail (15rem): brand in Viaoda, the eight reader tabs as pills, identity and logout at its foot. Work area: full-width hero leaf: "Nivel 5" in Viaoda, title in Tangerine foxglove, "800 / 1000 XP", a vine with ten leaves (eight grown), seven fireflies with "Streak de lectură 7 zile", current book on the right in foxglove. Below, two columns: Harta genurilor left with fixed-angle branch connectors; Notificări (unread stays lit) and Provocări right. Primary actions are toadstool buttons ("Vezi cărți", "Salvează progresul").

FORM: Fairy glade, the assigned card of re-roll round 1, chosen by the user in chat after first picking Spellbook ("the fairy glade was better"), calmer steer kept; seed:f8abdfd0c673bd3d.
FINISH: "unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance"
