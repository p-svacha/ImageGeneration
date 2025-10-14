# Changelog

## v1.2.0 (????-??-??)
- Added new coat of arms type "Shield"
  - Has it's own algorithm to create unique shield coat of arms
  - Shield coat of arms have different components that are all procedurally generated:
    - Base shape
    - Shield content types
    - Partitioning grammar
    - Shield segment content types
    - Shield ornaments (behind shield)
- Improved cross patterns
  - Added new line style "BasicHalf"
  - Added new line style "WithInnerHalf"
  - Added new "Parallel2Swap" and "Parallel3Swap" line styles that work like their siblings but swap colors at center
  - Added chance for cross lines to have symbols on it
  - Adjusted center circle chance based on line styles
  - Added new variant flag to line styles
    - Determines clockwise/counter-clockwise rotation for new half styles
  - Fix corner symbol scaling and placement on english cross with center circle
  - Fix dual background on nordic crosses
- Improved Checkers pattern
  - 2x2 default checkers can now appear with 4 different colors
  - Checker flags can now have a big central coat of arms
- Improved CoaOnly pattern
  - Added new variant that draws a mini-flag on the top left corner and a coat of arms on the right (Fiji style)
- Added many more color shades
- Removed some and added some new prefab coat of arms
- Reduced commonness of pink color

## v1.1.0 (2025-10-13)
- Reworked color handling
  - Colors will now more consistently be reused, so flags with a big amount of different colors should be less common (still possible)
  - Expanded framework so color types now support multiple shades of that color
    - Added color shade variants for various colors
  - Added a small chance for a full random color to be used in a flag
- Improved procedurally generated coat of arms
  - Fixed bug that caused the generated coat of arms to be way too small sometimes
  - Improved center position calculation of generated coat of arms so the "appearing to be slightly off-center" should be gone
  - Fixed moon shapes sometimes being drawn inversed
  - Fixed generated pattern sometimes going out of bounds
  - Increased commonness of procedurally generated coat of arms
- Improved Cross pattern
  - Straight and diagonal lines can now have different attributes from each other regarding style, colors, width and line modifier
  - Added new line styles Parallel2 and Parallel3
  - Allowed more color variety for all elements
  - More variety in draw order of different elements
  - Allowed thinner crosses
  - Fixed bug that caused diagonal crosses to be too wide
  - Fixed bug that caused diagonal crosses to have a slightly off angle
  - Fixed bug that caused line modifications on diagonal crosses to look weird
  - Big reword of pattern architecture
- Improved Stripes pattern
  - There are now different options of which stripe is considered the main stripe (first / center / last)
  - There is now variety on which location content (symbols, coat of arms) is drawn (main stripe / center)
  - When a wide stripe is used, the size of the other stripes may now be randomized
  - When a wide stripe is used with a coat of arms, the coat of arms may now be offset from the center
  - There is now a chance that a coat of arms covers multiple stripes
  - Improved variety of top left rect overlay
    - Symbol grids can now have alternating offsets
    - Simplified version of cross pattern may appear on overlay
  - Improved variety of left triangle variety
    - Inner triangle is now more common and can appear in South African variety (additional to Timor-Leste variety)
- Improved Checkers pattern
  - Added new circular pattern with many variations
- Improved CoaOnly pattern
  - Coat of arms can now appear in top left corner instead of center
- Added option to run program with debug messages (5th arg = "debug")
- Added this changelog
- Lots of code refactoring and cleanup

## v1.0.4 (2025-10-09)
- Add MIT license to repo and release
- Add instructions to repo and release

## v1.0.3 (2025-10-09)
- Fix bug that prevented variety when generating multiple flags
- Randomization code cleanup

## v1.0.2 (2025-10-09)
- Directory with prefab svg's is now included in the release, allowing them to be customizable

## v1.0.1 (2025-10-09)
- Fix prefab svg's can't be loaded in release

## v1.0.0 (2025-10-08)
- Initial release