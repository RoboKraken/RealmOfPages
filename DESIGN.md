---
name: Realm of Pages
description: A reading tracker where reading makes the glade grow; XP grows a vine leaf by leaf and each streak day lights a firefly.
colors:
  moss: "#2f4a2c"
  foxglove: "#7a3e8c"
  amber: "#e3b341"
  toadstool: "#b4432e"
  lichen: "#e4e9df"
  ink: "#0f1c0d"
  muted: "#3f4a3c"
  leaf: "#fafbf9"
  rule: "#c6cdbf"
  rule-soft: "#d5dbcf"
  moss-deep: "#22371f"
  on-moss: "#dfe7d5"
  on-moss-muted: "#afbba5"
  amber-ink: "#5f6529"
  amber-wash: "#f9efd9"
  foxglove-wash: "#f1ebf4"
  toadstool-deep: "#893121"
  danger-wash: "#f9e8e5"
typography:
  display:
    fontFamily: "Viaoda Libre, Georgia, serif"
    fontSize: "clamp(2.6rem, 5vw, 3.6rem)"
    fontWeight: 400
    lineHeight: 1.12
    letterSpacing: "-0.015em"
  level-title:
    fontFamily: "Tangerine, Viaoda Libre, serif"
    fontSize: "clamp(2.5rem, 4.6vw, 3.4rem)"
    fontWeight: 700
    lineHeight: 1
    letterSpacing: "0em"
  headline:
    fontFamily: "Viaoda Libre, Georgia, serif"
    fontSize: "clamp(2.1rem, 4.4vw, 3.1rem)"
    fontWeight: 400
    lineHeight: 1.12
    letterSpacing: "-0.015em"
  brand:
    fontFamily: "Viaoda Libre, Georgia, serif"
    fontSize: "clamp(1.9rem, 4vw, 2.6rem)"
    fontWeight: 400
    lineHeight: 1.05
    letterSpacing: "-0.01em"
  title:
    fontFamily: "Viaoda Libre, Georgia, serif"
    fontSize: "1.6rem"
    fontWeight: 400
    lineHeight: 1.12
  subtitle:
    fontFamily: "Viaoda Libre, Georgia, serif"
    fontSize: "1.25rem"
    fontWeight: 400
    lineHeight: 1.12
  body:
    fontFamily: "system-ui, Segoe UI, sans-serif"
    fontSize: "1rem"
    fontWeight: 400
    lineHeight: 1.55
    fontFeature: "tnum"
  nav:
    fontFamily: "system-ui, sans-serif"
    fontSize: "0.98rem"
    fontWeight: 550
    lineHeight: 1.3
  label:
    fontFamily: "system-ui, sans-serif"
    fontSize: "0.85rem"
    fontWeight: 600
    lineHeight: 1.3
    fontFeature: "tnum"
rounded:
  pill: "999px"
  radius: "16px"
  radius-sm: "10px"
  code: "6px"
spacing:
  panel-y: "1.5rem"
  panel-x: "1.6rem"
  column-gap: "1.4rem"
  form-gap: "0.85rem"
  rail-width: "15rem"
components:
  button-primary:
    backgroundColor: "{colors.toadstool}"
    textColor: "#ffffff"
    rounded: "{rounded.pill}"
    padding: "0.6rem 1.1rem"
  button-primary-hover:
    backgroundColor: "{colors.toadstool-deep}"
  button-secondary:
    backgroundColor: "{colors.leaf}"
    textColor: "{colors.moss}"
    rounded: "{rounded.pill}"
    padding: "0.6rem 1.1rem"
  button-secondary-hover:
    backgroundColor: "{colors.rule-soft}"
  button-secondary-pressed:
    backgroundColor: "{colors.foxglove-wash}"
    textColor: "{colors.foxglove}"
  rail:
    backgroundColor: "{colors.moss}"
    textColor: "{colors.on-moss}"
    width: "{spacing.rail-width}"
  rail-tab:
    textColor: "{colors.on-moss}"
    typography: "{typography.nav}"
    rounded: "{rounded.pill}"
    padding: "0.62rem 0.9rem"
  rail-tab-active:
    backgroundColor: "{colors.lichen}"
    textColor: "{colors.moss}"
  panel:
    backgroundColor: "{colors.leaf}"
    textColor: "{colors.ink}"
    rounded: "{rounded.radius}"
    padding: "1.5rem 1.6rem"
  tag:
    backgroundColor: "{colors.rule-soft}"
    textColor: "{colors.moss}"
    typography: "{typography.label}"
    rounded: "{rounded.pill}"
    padding: "0.28rem 0.7rem"
  tag-earned:
    backgroundColor: "{colors.amber-wash}"
    textColor: "{colors.amber-ink}"
  tag-book:
    backgroundColor: "{colors.foxglove-wash}"
    textColor: "{colors.foxglove}"
  input:
    backgroundColor: "#ffffff"
    textColor: "{colors.ink}"
    rounded: "{rounded.radius-sm}"
    padding: "0.6rem 0.75rem"
  feedback-error:
    backgroundColor: "{colors.danger-wash}"
    textColor: "{colors.toadstool-deep}"
    rounded: "{rounded.radius-sm}"
    padding: "0.85rem 1.1rem"
  avatar:
    backgroundColor: "{colors.amber}"
    textColor: "{colors.moss-deep}"
    size: "2.1rem"
---

# Design System: Realm of Pages

## Overview

**Creative North Star: "The Enchanted Glade"**

The reader's record is a quiet glade where reading makes things grow. XP grows a vine one leaf at a time, each day of the reading streak lights a firefly, and the book in hand glows foxglove purple. A moss-green rail holds the paths through the glade; the ground is cool lichen, and every block of content sits on a pale leaf. The mood is calm and kind, not triumphant: rewards land as a filled amber leaf, not as fanfare.

The world refuses the gold-framed game menu and the parchment-scroll fantasy default. There are no ornate borders, no textured paper, no metallic gradients and no stacked drop shadows. Its fantasy lives in three small, legible devices (the vine, the fireflies, the leaf-shaped state marks) and in two typefaces, Viaoda Libre for headings and Tangerine for the level title alone. Everything else is plain system UI with tabular numerals, so moderator and administrator screens inherit the glade without losing speed.

The palette is tunable by design. Five base colours are the only inputs; every other tone is mixed from them with `color-mix(in oklch, ...)` in `realm-of-pages/wwwroot/realm.css`. The user is expected to retune those five with the development colour picker, so the derived hex values below are the resolution at the default bases, not fixed values.

**Key Characteristics:**
- Five editable base colours (moss, foxglove, amber, toadstool, lichen); all other tones derived in oklch.
- One signature component: the vine XP bar, a leaf per 10% of the level, amber at the growing tip, plus a row of seven firefly streak dots.
- State is told by shape as well as colour: outline leaf for locked, filled moss leaf for grown, filled amber leaf for earned.
- Each accent has one job: foxglove for the book in progress and the level title, amber for XP and earned rewards, toadstool for primary buttons.
- Flat leaves on lichen ground; depth comes from tone and hairline rules, never from shadows.
- Moss rail shell that collapses to a top bar with horizontally scrolling tabs under 760px.

## Colors

A cool, low-chroma forest of moss and lichen, lit by three small accents that each mean one thing.

### Base colours (the editable inputs)

These five custom properties on `:root` are the whole palette. Retune them in development with the picker (open with `?culori` in the URL or Alt+Shift+C; choices persist in `localStorage` under `realm-palette` until "Resetează"; "Copiază CSS" copies the `:root` block to paste back into `realm.css`). The picker is loaded by `App.razor` only when the environment is Development.

- **Moss** (#2f4a2c, picker label "Mușchi"): the rail, all headings, grown leaves, the vine stem, list markers, the default `accent-color`.
- **Foxglove** (#7a3e8c, "Degețel"): the book in progress and the level title in Tangerine.
- **Firefly Amber** (#e3b341, "Licurici"): XP, the growing tip of the vine, lit fireflies, earned rewards.
- **Toadstool** (#b4432e, "Ciupercă"): primary buttons.
- **Lichen** (#e4e9df, "Licheni"): the page ground and the active rail tab.

### Derived tones (mixed in oklch, never set by hand)

- **Ink** (#0f1c0d; moss 55% with black): body text and strong text.
- **Muted** (#3f4a3c; ink 74% with lichen): paragraphs, form labels, secondary metadata, locked genre names.
- **Leaf** (#fafbf9; lichen 18% with white): panel surfaces and secondary buttons.
- **Rule** (#c6cdbf; moss 16% with lichen): panel borders, the unfilled vine, outline leaves, genre branch connectors.
- **Rule Soft** (#d5dbcf; moss 8% with lichen): row dividers inside panels, plain tag fill, progress track, code background.
- **Moss Deep** (#22371f; moss 82% with black): text on the amber avatar.
- **On Moss** (#dfe7d5; lichen 92% with amber): text on the rail.
- **On Moss Muted** (#afbba5): role line under the username on the rail.
- **Amber Ink** (#5f6529; amber 48% with ink, an olive): XP numbers and text on amber washes, the border of the amber tip leaf.
- **Amber Wash** (#f9efd9): earned tags, unread notices, success feedback.
- **Foxglove Wash** (#f1ebf4): book-card tags, the pressed state of toggle buttons.
- **Toadstool Deep** (#893121): primary button hover, error text.
- **Danger Wash** (#f9e8e5): error feedback background.

### Named Rules

**The Five Inputs Rule.** Only `--moss`, `--foxglove`, `--amber`, `--toadstool` and `--lichen` hold literal colour values. Any new tone is a `color-mix(in oklch, ...)` of those (with black or white), so the picker keeps retuning the whole app. A hex literal anywhere else in `realm.css` is a bug.

**The One Job Rule.** Foxglove means "the book you are reading" and the level title; amber means XP and things earned; toadstool means the primary action. An accent never decorates. The build currently stretches this in known places (see Do's and Don'ts); do not add more.

## Typography

**Display Font:** Viaoda Libre 400 (fallback Georgia, serif), self-hosted in `wwwroot/fonts/` as latin and latin-ext subsets, so Romanian ă, â, î, ș, ț render in the face. A narrow, high-contrast display serif that reads as storybook without being ornamental.

**Script Font:** Tangerine 700 (fallback Viaoda Libre), self-hosted latin subset only. It has no ă, ș or ț, so it is restricted to text without those letters; today that is only the level title (Cititor în devenire, Ucenic al Paginilor, Explorator al Paginilor).

**Body Font:** the system UI stack (system-ui, Segoe UI, sans-serif) with `font-variant-numeric: tabular-nums` on `:root`, so XP, page counts and dates align.

### Hierarchy

- **Display** (Viaoda Libre 400, clamp(2.6rem, 5vw, 3.6rem), 1.12, -0.015em): the hero's "Nivel N" only.
- **Level Title** (Tangerine 700, clamp(2.5rem, 4.6vw, 3.4rem), 1, foxglove): the level title set on its own line under "Nivel N".
- **Headline** (Viaoda Libre 400, clamp(2.1rem, 4.4vw, 3.1rem), 1.12, -0.015em, moss): page titles (`h1`).
- **Brand** (Viaoda Libre 400, clamp(1.9rem, 4vw, 2.6rem), 1.05, -0.01em): "Realm of Pages" on the login header; 1.85rem on the rail.
- **Title** (Viaoda Libre 400, 1.6rem, moss): panel headings (`h2`); 1.7rem foxglove for the current book in the hero.
- **Subtitle** (Viaoda Libre 400, 1.25rem, moss): item headings inside panels (`h3`).
- **Body** (system UI 400, 1rem, line-height 1.55, max 70ch, muted): paragraphs; strong text in ink at weight 650.
- **Nav** (system UI 550, 0.98rem, 1.3): rail tabs.
- **Label** (system UI 600, 0.85rem, 1.3): tags; form labels are 0.94rem muted.

### Named Rules

**The Tangerine Gate Rule.** Tangerine sets only text with no ă, ș or ț, and today only the level title. Anything that may carry those letters goes in Viaoda Libre or the system face.

## Layout

- **Shell.** Signed in: a two-column grid, a 15rem moss rail (sticky, full height) and the work area (`main`, up to 72rem wide, 2.4rem top padding). Signed out: a centred header with the brand and a fully grown vine, then a 29rem login leaf.
- **Under 760px** the rail becomes a static top bar: tabs turn into a single horizontally scrolling row of pills (no wrapping), and the identity block sits beside the logout button in two columns.
- **Dashboard.** A full-width hero leaf (level and vine left, current book right in a 12 to 17rem column behind a hairline), then two columns at 1.25fr / 1fr with a 1.4rem gap. Collapses to one column under 1000px; the hero stacks under 700px.
- **Community.** 2fr / 1fr with a sticky events leaf on the right; one column under 900px.
- **Rhythm.** Panels carry 1.5rem by 1.6rem padding and 1.1rem vertical margin. Rows inside panels are separated by soft hairlines with 0.7rem padding. Forms stack with a 0.85rem gap; field groups auto-fit at 10rem minimum.
- **Genre map.** Child genres indent 1.6rem per depth level (capped at four) and connect to the parent with an elbow branch drawn in rule colour.

## Elevation & Depth

Flat, tonal layering. Pale leaf panels sit on lichen ground, separated by a 1px rule border; rows inside them are divided by a softer rule. There are no drop shadows on panels, buttons or inputs.

**Shadow Vocabulary**
- **Firefly halo** (`box-shadow: 0 0 0 4px color-mix(in oklch, var(--amber) 28%, transparent)`): lit streak dots only. It is a glow, not elevation.

**The Flat Glade Rule.** Depth is tone and hairline, never shadow. The firefly halo is the single permitted shadow and it means "lit".

## Shapes

- **Pills** (999px): every button, rail tab, tag and the level-up badge.
- **Soft leaves** (16px): panels.
- **Small radius** (10px): inputs, selects, textareas, notices, feedback banners.
- **Leaf form** (`border-radius: 0 100% 0 100%`): the vine leaves, the earned-tag mark and the locked-genre mark. Vine leaves alternate above and below the stem (rotated -8deg, and +8deg flipped).
- **Circles**: firefly dots (0.8rem) and the avatar (2.1rem).

**The Leaf State Rule.** State is told by shape as well as colour. An outline leaf (1.5px rule or muted border, leaf fill) is locked or not yet grown; a filled moss leaf is grown; a filled amber leaf is earned or the growing tip. A dashed outline circle is an unlit firefly; a filled amber circle with its halo is a lit one.

## Components

### Vine XP bar (signature)
The level's progress as a growing vine. A 3px stem runs the width of a ten-column grid: the rule-coloured track underneath, the moss fill (`--fill` percent) over it, with a 0.9s width transition. Ten leaves sit on the stem, one per 10% of the level's XP threshold; a leaf turns filled moss when its 10% is reached. The last grown leaf (the leaf before the first ungrown one, or the tenth when the vine is full) is amber with an amber-ink border: the growing tip. On an unseen level-up, an amber line sweeps across the stem (`grow-vine`, 1.1s) and fades. The element carries `role="progressbar"` with XP values; leaves are `aria-hidden`. The login header shows the same vine fully grown as the brand mark.

### Firefly streak
Seven 0.8rem circles, one per day of the week-long streak, beside "Streak de lectură N zile". Unlit days are dashed muted outlines; lit days are solid amber with the firefly halo. Decorative (`aria-hidden`); the text carries the number.

### Rail (navigation)
Moss background, on-moss text. Brand in Viaoda at the top, tabs as transparent pills (0.62rem by 0.9rem); hover lifts to moss mixed 20% with white; the active tab is a lichen pill with moss text and `aria-current="page"`. Identity at the foot: amber avatar with the initial, username and role, and a ghost secondary button ("Ieși din cont") with a translucent on-moss border.

### Buttons
- **Primary**: toadstool pill, white text, weight 600; hover toadstool-deep; active nudges down 1px; disabled at 55% opacity with `not-allowed`.
- **Secondary**: leaf pill with moss text and rule border; hover rule-soft. As a toggle (`aria-pressed="true"`) it turns foxglove-wash with foxglove text.

### Panels (leaves)
Leaf surface, 1px rule border, 16px radius, 1.5rem by 1.6rem padding. Rows and reviews inside are split by rule-soft hairlines; the first divider under a heading uses the stronger rule.

### Tags
Pills at label size. Plain: rule-soft fill, moss text. Earned (`.tag.earned`): amber-wash fill, amber-ink text, led by a small filled amber leaf. Inside a book card, non-earned tags take foxglove on foxglove-wash.

### Inputs
White field, 1px rule border, 10px radius, ink text. Hover darkens the border toward moss; focus shows a 2px foxglove outline and foxglove border. Labels stack above in muted 0.94rem.

### Progress
Native `progress`, 0.6rem tall pill, rule-soft track, foxglove value. Used for pages read and for event seats.

### Notices and feedback
Unread notices stay lit on amber-wash with an amber border and ink text until marked read. Success feedback and the level-up badge use the same amber wash and rise in with the 0.6s `award` animation. Errors sit on danger-wash with toadstool-deep text.

### Genre map
Rows indented by depth with elbow connectors. Locked genres show their name in muted weight 550 and an outline leaf before the requirement text; unlocked rows offer a secondary "Vezi cărți" button.

### Motion
One easing, `cubic-bezier(.16, 1, .3, 1)`: 0.2s to 0.25s for hover colours, 0.9s for the vine fill, 1.1s for the level-up sweep, 0.6s for rewards rising in. `prefers-reduced-motion: reduce` removes every animation and transition and hides the level-up sweep.

## Do's and Don'ts

### Do:
- **Do** change colour by editing the five bases (`--moss`, `--foxglove`, `--amber`, `--toadstool`, `--lichen`) or by retuning them in the picker and pasting its "Copiază CSS" output into `realm.css`.
- **Do** derive any new tone with `color-mix(in oklch, var(--base) N%, ...)` from those five, black or white.
- **Do** show progress toward a level with the vine (one leaf per 10%, amber at the tip) and streak days with fireflies.
- **Do** tell locked, grown and earned apart by shape: outline leaf, filled moss leaf, filled amber leaf.
- **Do** keep foxglove for the book in progress and the level title, amber for XP and earned rewards, toadstool for primary buttons.
- **Do** keep panels flat: leaf fill, 1px rule border, 16px radius.
- **Do** keep the rail collapsing to a top bar with a single horizontally scrolling row of tabs under 760px.

### Don't:
- **Don't** write a hex literal outside the five bases in `realm.css`; it escapes the picker.
- **Don't** set ă, ș or ț in Tangerine; it falls back to another face mid-word.
- **Don't** add drop shadows to panels, buttons or inputs; the firefly halo is the only shadow.
- **Don't** use amber for decoration, generic status or emphasis that is not XP or a reward.
- **Don't** use foxglove for anything that is not the current book or the level title, beyond the existing uses named in the note below.
- **Don't** reach for gold frames, parchment textures, ornate borders or metallic gradients.

Known stretches of the One Job Rule in the current build, recorded so they are not copied further: amber also fills unread notices, success feedback, the text-selection highlight and the rail avatar; foxglove also carries the global focus ring, every `progress` value (including event seats), pressed toggles and all non-earned tags inside book cards; toadstool-deep also colours error text.
