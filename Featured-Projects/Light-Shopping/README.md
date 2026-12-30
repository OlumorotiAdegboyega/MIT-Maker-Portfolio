# Light-Shopping

Light-shopping is a game made in 48 hours for a game jam! Under a tight time constraint and the theme "light" I decided to focus on the phrase "Light shopping". In the game you play as a shopper rolling through a randomly generated store hunting for random items to complete their shopping trip. With a really annoying minigame the game to collect your groceries, is designed to cause agony.
**PLAY**
> [CLICK HERE](https://2moja-studio.itch.io/funsupermarketsimulator)
> https://2moja-studio.itch.io/funsupermarketsimulator

## Design Process
I made a word web with the word "Light" once I got the idea of shopping and I was so excited I started development immediately. To also coincide with "Light" I wanted to make the controls super lightwork. I decided to make the controls rely entirely on only 4 buttons simple enough that any device could play it.

I then made a plan for what the game environment would look like and drew sprites that could be mixed and matched to create an essentially infinite amount of groceries and combined two random words to make name. See Featured-Projects/Light-Shopping/Ls_RebuiltSourceCode/ItemsManaging.cs. Then I made it so players are assigned a random quantity and order. Afterwards I designed a simple UI to communicate this. My creation direction was environment, then communicate and then fill in the gaps.
After this the remaining gap was making players pick-up the items And checkout! I realized this game in 2D would be so easy that I had an opportunity to make a simple real life job(picking up items) really painful, especially combined with a max of 4 buttons.
 To make the game truly difficult I made collecting items open a small minigame that relied on fighting gravity, throwing your hand around and if you stray too far (into the red zone seen in TutorialSS1.png) you get a penalty and have your hand launched wildly. While controls are simple, the lack of precision make the simple process excruciating for the first timers I tested it on! Which inspired me to make it harder!

 Under the tight time constraint, I realized that pure pain was best accommodated with annoying teenagers making jokes. So I gathered me and my friends for a collaborative recording session in the studio (my bathroom), where we stood around my laptop sitting on the sink and made up random story lines and audios. Which we then passed through a filter to sound like an supermarket intercom system and then I coded a system for them to play randomly every few seconds see Featured-Projects/Light-Shopping/Ls_RebuiltSourceCode/Announcements.cs.

 I then added a few misfortunes of life additions (opposite of quality of life features) that punish the player for going too fast or buying too many of an item on accident and a harsh grading system to alert you of your failures!

 
