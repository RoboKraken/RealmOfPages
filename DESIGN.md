---
name: Realm of Pages
description: A reading tracker set as a nineteenth-century lexicon page with colour plates.
colors:
  engraving-black: "#1b1714"
  ink-soft: "#4a3f35"
  cool-stock: "#e9e7e1"
  stock-deep: "#dcd8cd"
  yale-index: "#4d7596"
  yale-deep: "#355a78"
  yale-wash: "#d6e2ec"
  rosy-taupe: "#c08f7d"
  taupe-wash: "#ead3c8"
  taupe-deep: "#8e5e4d"
  vermilion: "#c8402a"
  vermilion-deep: "#9f2f1d"
  emerald: "#2e7d4f"
  emerald-wash: "#d5e6da"
  ultramarine: "#2b3f8f"
  chrome-yellow: "#d9a72b"
  rule: "#b9aa8f"
typography:
  display:
    fontFamily: "Viaoda Libre, Libre Caslon Text, Georgia, serif"
    fontSize: "3.6rem"
    fontWeight: 400
    lineHeight: 1
  headline:
    fontFamily: "Viaoda Libre, Libre Caslon Text, Georgia, serif"
    fontSize: "1.7rem"
    fontWeight: 400
    lineHeight: 1.1
  body:
    fontFamily: "Libre Caslon Text, Georgia, Times New Roman, serif"
    fontSize: "17px"
    fontWeight: 400
    lineHeight: 1.55
  label:
    fontFamily: "Libre Caslon Text, Georgia, serif"
    fontSize: "0.76rem"
    fontWeight: 700
    lineHeight: 1.2
    letterSpacing: "0.16em"
rounded:
  none: "0"
spacing:
  rule-gap: "0.65rem"
  plate-pad: "1.2rem"
  column-gap: "2.6rem"
components:
  button-primary:
    backgroundColor: "{colors.vermilion}"
    textColor: "#fbf3ea"
    rounded: "{rounded.none}"
    padding: "0.55rem 1.1rem"
  button-primary-hover:
    backgroundColor: "{colors.vermilion-deep}"
  button-secondary:
    backgroundColor: "#f4efe6"
    textColor: "{colors.engraving-black}"
    rounded: "{rounded.none}"
    padding: "0.55rem 1.1rem"
  input:
    backgroundColor: "#fbf8f2"
    textColor: "{colors.engraving-black}"
    rounded: "{rounded.none}"
    padding: "0.55rem 0.7rem"
  index-rail:
    backgroundColor: "{colors.yale-index}"
    textColor: "#eef3f7"
    typography: "{typography.label}"
  index-rail-active:
    backgroundColor: "{colors.cool-stock}"
    textColor: "{colors.vermilion-deep}"
  plate:
    backgroundColor: "{colors.taupe-wash}"
    textColor: "{colors.engraving-black}"
    padding: "{spacing.plate-pad}"
  head-band:
    backgroundColor: "{colors.rosy-taupe}"
    textColor: "{colors.engraving-black}"
---

# Design System: Realm of Pages

## Overview
**Creative North Star: "The Reader's Lexicon"**

Every screen is a page from a nineteenth-century lexicon of the reader's own reading. Black text sits on a cool uncoated stock at a readable measure, a running head names the span of the page in view, and colour lives at page scale in three places only: the rosy-taupe head band, the Yale-blue thumb index, and the bordered colour plates in the shoulder that hold every reward (level, streak, genre map).

The world is Victorian and a little whimsical, by team decision ranked above formal accessibility targets, yet the controls stay the ones a reader already knows: buttons, inputs, selects and tabs, printed in the lexicon's vocabulary of double rules and square corners. The previous dark green and gold look is retired.

**Key Characteristics:**
- Square corners everywhere; frames are double rules (a 2px border plus a 1px outline).
- Colour is quarantined: page ground and text stay ink on stock, colour fills whole regions (head band, index, plates).
- Display type is a Victorian Didone; body is a Caslon text face; labels are tracked small caps.
- Locked or unearned states are hatched, not just greyed.

## Colors
Engraving black on a cool stock, with chromolithograph inks held inside plates and a rosy-taupe and Yale-blue frame.

### Primary
- **Vermilion** (#c8402a): the one primary action per view („Salvează progresul”, „Intră în cont”); deepens to #9f2f1d on hover and for active index text.

### Secondary
- **Yale Index Blue** (#4d7596): the thumb-index rail and the reading progress strip; #355a78 for hover.
- **Rosy Taupe** (#c08f7d): the head band; its wash (#ead3c8) grounds the genre plate and the login page.

### Tertiary
- **Emerald** (#2e7d4f): unlocked genres, earned seals, the streak figure; its wash (#d5e6da) grounds the streak plate.
- **Ultramarine** (#2b3f8f): level titles, open challenge seals, links and focus rings.
- **Chrome Yellow** (#d9a72b): earned moments (level-up stamp, success feedback).

### Neutral
- **Engraving Black** (#1b1714): text and every rule.
- **Cool Stock** (#e9e7e1): page ground; **Stock Deep** (#dcd8cd) for empty meters and secondary hover.
- **Rule** (#b9aa8f): hairlines between ledger rows.

### Named Rules
**The Plate Rule.** Colour belongs to a bordered plate, the head band or the index rail; text on the open page is ink only.
**The Four Inks Rule.** The XP meter cycles vermilion, chrome yellow, emerald and ultramarine per filled cell; unfilled cells are hatched.

## Typography
**Display Font:** Viaoda Libre (fallback Libre Caslon Text, Georgia): a high-contrast Victorian Didone for titles, level names and figures.
**Body Font:** Libre Caslon Text (fallback Georgia): a sturdy text face with a real italic for author lines and notes.

### Hierarchy
- **Display** (400, clamp 2.3–3.6rem, 1.0): the book in progress as the page's h1.
- **Headline** (400, 1.7rem, 1.1): section heads with a 1px ink rule beneath.
- **Plate figure** (400, 2.4–2.6rem): „Nivel 5”, „7 zile”.
- **Body** (400, 17px, 1.55, 68ch max): prose and ledger rows.
- **Label** (700, 0.74–0.82rem, 0.14–0.18em tracking, uppercase): index tabs, plate captions, seals and tags.

## Layout
A fixed 13rem thumb-index rail on the left, then a main column and a 17–22rem shoulder of plates (2.6rem gap) up to 84rem wide. Below 1080px the shoulder narrows to 15–18rem; below 720px the rail becomes a sticky horizontal tab strip and the dashboard collapses to one column ordered level plate, book, streak, challenges, notifications, genres, community. Sections are separated by 2rem; ledger rows by 0.65rem padding and a hairline.

## Elevation & Depth
Flat. No shadows: depth comes from double rules (2px border plus a 1px outline offset 4–6px) and from tinted plate grounds against the stock.

## Shapes
Square corners only (0 radius) on buttons, inputs, plates, tags and the meter. The only non-square marks are CSS-drawn: a small rotated square before unlocked genres and new notices, and a solid triangle closing each text link.

## Components
- **Buttons:** printed labels. Primary is vermilion with a 2px deep-vermilion border and an inset 1px light rule; secondary is stock with ink border and inset ink rule; text links are ultramarine, underlined, closed by a solid triangle. Disabled at 55% opacity with a wait cursor.
- **Inputs:** square, 1.5px ink border on a near-white stock; ultramarine 2px focus ring.
- **Thumb index (navigation):** Yale-blue rail of tracked uppercase tabs separated by faint rules; the current tab is cut out in page stock with vermilion text.
- **Head band:** rosy taupe with a double-rule bottom edge; brand in display type, running guide words centred, account on the right.
- **Plate (signature):** a double-ruled box with a tinted ground (Yale, emerald or taupe wash), a display heading and a centred small-caps caption beneath („Planșa I”).
- **XP meter:** ten square cells in the four inks, hatched when unearned; a chrome-yellow sweep plays once on level-up.
- **Ledger:** unbulleted rows with hairline rules, a seal on the right (ultramarine for open, emerald for earned).
- **Guide words (signature):** the head band names the first and last section heading in view, recomputed on scroll.

## Do's and Don'ts
### Do:
- **Do** keep colour inside plates, the head band and the index rail (The Plate Rule).
- **Do** hatch locked or unearned states (#1b1714 at 55% in 45° lines).
- **Do** use Viaoda Libre only for titles and figures, never for labels or buttons.
- **Do** keep corners square and frames double-ruled.

### Don't:
- **Don't** put a small label above a heading; captions go beneath plates.
- **Don't** use Unicode glyphs or emoji as icons; draw marks in CSS or SVG.
- **Don't** add drop shadows, rounded cards or gradients.
- **Don't** bring back the dark green and gold palette of the old look.
