# Summary

This game was made in 48 hours, its a construction game where you try to protect a casket against mysterious threats you use hints from an alien tablet between rounds to get hints of what to construct to protect yourself from whatever may be coming! I enjoy making complex games under time constraints. This game was made in unity.

[PLAY](https://itch.io/jam/mini-jam-149-ancient/rate/2460347)

# Process

I made this game in my Grade 9 year and the theme was "Ancient" and like many young Grade 9s, my first thought was the pyramids. And like many conspiracy conscious Grade 9s who were big fans of the X-files, I had a sneaking suspicion aliens had some part in the creation. So I made a rather shabby game about Aliens warning pyramid builders in advance of natural disasters. This was my first idea and the one I immediately jumped at it without any plan of exploring a better idea.

At Grade 9, my coding skills were incredibly sub-par. I started with simply instantiating blocks and bricks and prefabs in Unity to allow players to build structures! *See Featured-Projects/Pyramid-Game/PD_RebuiltSourceCode/Placing.cs)* It started with placing only 1 brick at a time and the main challenges were making sure there was no disconnect between mouse position, camera position and how they connect. I was unused to solving issues like this at the time but learned through forums. 

I then drew a little casket with a health bar, I coded it so it would take damage based on the velocity of objects that hit it. Taking advantage of Unity's Rigidbody2D. I expanded the breaking to every object placeable by the player and gave them the ability to break into smaller pieces when destroyed. Afterwards, I gave the player more building ability like roofs, and pillars to protect the casket. I implemented UI to give the ability to select between them. I then added a points system to limit how much can be built in each turn!

Following that, I implemented an array of disasters that could happen: floods, hurricanes, and hail storms (yes, in a desert). One would happen per round, predicted by an alien tablet appearing between rounds, the player could click and smash on it randomly to get hints on what will happen in the round. I implemented this through UI, something I was unfamiliar with but wanted to learn at the time. (See https://github.com/OlumorotiAdegboyega/MIT-Maker-Portfolio/blob/main/Featured-Projects/Pyramid-Game/PD_RebuiltSourceCode/RoundManager.cs)

Then finally, I drew a game over screen and a small keep track of how many rounds the player survived!

# Reflect
I feel this project is a really good example of my early view of engineering and creation. I still am passionate in what I build. But it is clear the younger Moroti was driven entirely by passion and not by logic, preplanning, or reason. It's best seen when playing the game and seeing what it lacks:
>> No on screen points tracking for builds
>> You can't build while the building selection is open
>> No transition between screens
>> No tutorial
>> Wonky abilities between rounds
