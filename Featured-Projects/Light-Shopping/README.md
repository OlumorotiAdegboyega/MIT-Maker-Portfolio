# Light Shopping

Light Shopping is a game made in under 48 hours for a game jam!

Under a tight time constraint and the theme "Light,"
I focused on the phrase "Light Shopping."

In the game, you play as a shopper rolling through a
randomly generated store, hunting for items to complete
your shopping trip. Collecting your groceries through
a really annoying minigame is designed to cause agony.

## Play

[Play Light Shopping](https://2moja-studio.itch.io/funsupermarketsimulator)

## Design Process

I made a word web with the word "Light." Once I got the
idea of shopping, I was so excited that I started
development immediately.

To also coincide with "Light," I wanted to make the
controls like lightwork. I decided to make the main
controls rely on only four buttons.

I then made a plan for what the game environment would
look like and drew sprites that could be mixed and
matched to create hundreds of different groceries.
I also combined random words to generate product names.

[Procedural Grocery Generation](Ls_RebuiltSourceCode/ItemsManaging.cs)

I then made it so the player is assigned random items
and quantities to collect. Afterwards, I designed a simple UI
to communicate this.

My creation direction was environment, then
communication, and then filling in the gaps.

After this, the remaining gap was making players pick
up the items and check out!

I realized this game in 2D would be an easy eye-spy style game. So easy that I had
an opportunity to make a simple real-life job
(picking up items) really painful, especially combined
with a maximum of four main controls.

To make the game truly difficult, I made collecting
items open a small minigame that relied on fighting
gravity and throwing your hand around.

If you stray too far into the red zone, you get a
penalty and have your hand launched wildly.

While the controls are simple, the lack of precision
made the process excruciating for the first-timers
I tested it on! They complained about a punishing experience, so I made it harder with little things to harm them outside of the minigame with minor point discussions!

![Item Collection Tutorial](Ls_RebuiltSourceCode/TutorialSS1.png)

I'm particularly proud of the tutorial, as it is entirely animated in Unity and makes it easy for players to understand.

## Procedural Grocery Generation

Drawing hundreds of individual grocery items would
have consumed a significant portion of my 48-hour
development window.

Instead, I separated each grocery item into a base
shape and a logo/ribbon/sticker.

The game randomly selects 10 shapes and 10 logos
to produce:

$$10 \times 10 = 100$$

visual product combinations.

For product names, I created arrays containing
42 prefixes and 50 suffix entries.

$$42 \times 50 = 2100$$

candidate name combinations are generated, from which
100 entries are selected for the grocery catalogue.

One suffix is repeated, so the number of distinct
possible names is slightly lower.

Randomization allowed me to create a varied shopping
experience without independently drawing and naming
every grocery item.

## Audio Design

Under the tight time constraint, I realized that pure
pain was best accompanied by annoying meddling teenagers
making jokes.

So I gathered my friends for a collaborative recording
session in the studio (my bathroom), where we stood
around my laptop sitting on the sink and made up
random storylines and audio announcements.

We then passed these through a filter to sound like
a supermarket intercom system.

I coded a system for these announcements to play
randomly throughout the game.

[Announcement System](Ls_RebuiltSourceCode/Announcements.cs)

I then added a few misfortunes-of-life additions
(the opposite of quality-of-life features) that punish
players for going too fast or buying too many of an
item, alongside a harsh grading system to alert
you of your failures!

## My Contributions

I developed the programming, game mechanics, visual
assets, procedural generation systems and tutorial.

My friends made debut performances to the recorded
supermarket announcements.

One external sound effect was obtained through
Freesound for the wheels of the cart. The remaining announcements were recorded
collaboratively.

## Source Code Availability

My original Unity project was lost with my previous
computer.

The C# scripts included here were recovered from my
original compiled game using ILSpy. They represent
my original gameplay logic in decompiled form rather
than the complete editable Unity project.

The surviving published game is available through itch.io.

[Recovered C# Scripts](Ls_RebuiltSourceCode/)
