# Celestial Constructors and Pyramids

## Summary

This game was made in 48 hours during my Grade 9 year.

It is a construction game where you try to protect a
casket against mysterious threats. Between rounds,
you receive hints from an alien tablet about what to
construct to protect yourself from whatever may be coming!

I enjoy making complex games under time constraints.
This game was made in Unity.

[Download and Play](https://2moja-studio.itch.io/celestial-constructors-and-pyramids)

## Process

The theme was "Ancient," and like many young Grade 9s,
my first thought was the pyramids.

And like many conspiracy-conscious Grade 9s who were
 fans of The X-Files, I had a sneaking suspicion
aliens had some part in their creation.

So I made a game about aliens warning pyramid builders
in advance of natural disasters.

This was my first idea, and I immediately jumped into
development without exploring many alternatives.

I started by instantiating blocks, bricks and prefabs
in Unity to allow players to build structures.

The main challenge was making sure there was no
disconnect between mouse position, camera position
and world position.

I was unused to solving issues like this at the time
but learned through experimenting and reading forums.

[Placement System](PD_RebuiltSourceCode/Placing.cs)

## Coordinate and Grid Discretization

Players can place building components freely or snap
them to a grid.

I first converted the mouse's screen coordinates into
world coordinates using Unity's ScreenToWorldPoint
function.

To snap a coordinate to a multiple of the grid size,
I subtracted its remainder after division by the
grid spacing:

$$x_{\text{snap}} = x - (x \bmod g)$$

g is the grid spacing.

This operation is independently applied to the
horizontal and vertical coordinates.

For example, with a grid spacing of 2, a positive
coordinate of 7.3 becomes 6.

The implementation uses the C# remainder operation,
which means negative coordinates are redefined toward
zero rather than always rounded downward.

This allowed independently positioned construction
pieces to align with one another.

## Physics and Construction

I then drew a little casket with a health bar and
coded it to take damage based on the velocity of
objects that hit it, taking advantage of Unity's
Rigidbody2D.

I expanded the breaking mechanic to placeable objects
and gave them the ability to break into smaller pieces
when destroyed.

Afterwards, I gave the player more building options
like roofs and pillars to protect the casket.

I implemented a UI to select between them and a points
system to limit how much could be built each turn.

## Disaster System

I implemented an array of disasters:

- Floods
- Hurricanes
- Hailstorms (yes, in a desert)

One would happen each round, predicted by an alien
tablet appearing between rounds.

The player could click and smash the tablet to receive
hints about what would happen next.

[Round Management System](PD_RebuiltSourceCode/RoundManager.cs)

Finally, I drew a game-over screen and implemented
a system to track how many rounds the player survived.

## Reflection

I feel this project is a good example of my early
view of engineering and creation.

I am still passionate about what I build, but younger
me was much more driven by the excitement of an idea
than by deliberate planning.

Some limitations included insufficient player
feedback, no tutorial and awkward transitions between
rounds. The game fails to communicate key information like time left to build and the health of bricks or the casket.

These are things I have become much more conscious
of in my later projects. I realized the importance of intuitive communication as I got older.

## Source Code Availability

The original editable Unity project was lost with
my previous computer.

The C# scripts in this repository were recovered
from my original compiled game using ILSpy.

[Recovered C# Scripts](PD_RebuiltSourceCode/)
