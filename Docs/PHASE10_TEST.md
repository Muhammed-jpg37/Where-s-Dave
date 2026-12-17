# Phase 10 playtest

1. In Neighborhood, go to a marked stop. Open the map with Tab and submit Dave is here. Guesses lists the location and result. To verify loss, try three wrong guesses.
2. Locate Dave and approach without sprinting. Place the bowl with F within 6 metres. A hungry, calm Dave walks over and waits. A bowl lasts 20 seconds.
3. Approach within 2 metres and press E when Dave reaches the bowl. Walk back to Kaelen's door. Keep Dave within 7.5 metres. The day is won when both reach the door.
4. Sprint near Dave with the F1 Dave pane open. Check awareness, retreat and the peek at the end of hiding. At normal movement speed, compare the reaction across a wall and in open space.
5. Check the day can still end at sunset, and that Try another day works.

The recovery loop is wired to Neighborhood and available in DevGym when its player and Dave are present. The park scene is still a layout prototype. Final menus and restart persistence are scheduled later.

## Automated coverage

Recovery flow tests exercise nearby guesses, a three-guess loss, the actual NavMesh trip to the bowl and following to Kaelen. Tests arrange the initial positions and hunger. Freeform route and difficulty feedback remains a playtest item.
