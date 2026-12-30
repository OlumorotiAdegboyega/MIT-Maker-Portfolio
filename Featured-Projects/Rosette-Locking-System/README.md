# Context

This design was done under my time helping with research in a robotics lab at my local university.

The lead professor had done research in the past on a custom algorithm to have swarms of robots work together in a common goal with only a simple understanding of each other's existence and basic understanding of the . The algorithm and simulations had been completed in software. I came onboard to help transform the software simulations into hardware. My addition and submission for my portfolio is fully dedicated to the camera mount designed and began implementing.

# My Role

For the robot's to know where to go they have to understand their environment; they needed eyes. We were gonna give each robot cameras but we need to know what angle is best for them to see other robots and their area. A camera mount that is stable for fast movement, adjustable for multiple tests, strong, and secure.

## Build
First I had to make a backplate that would allow the camera model the lab had bought to attatch to a 3D-print *(see left piece of v3.png)*. I used a super cool electric caliper that the lab had to perfect the measurements and allow it to screw into the back holes of the camera. Once I could attatch the camera to a print I needed to tackle the rest.

I first explored gimbals, which let the piece be adjustable, but was not strong enough to hold under movement and any fast motion would cause the camera to become misaligned.

To satisfy the requirements, I then  thought of a slot based system, or a system using a rope tie. But while fiddling with a pen, I realized that I could harvest the spring from the pen and a long screw from the workshop to produce a spring loaded mechanism. *(see v2.png)* This then made me realize the spring could hold the camera in place and when squeezed allow it to be moved. See v3.mp4, it uses teeth facing towards each other and friction to hold the camera up and with a pull and a twist can be readjusted. 

A screw goes through the holes and is held with a spring on one side and a stopper in the other.

My time at the lab ended before I could see a fill implementation on the robot but the design was completed and the camera mount was printed!

