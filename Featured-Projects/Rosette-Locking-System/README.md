# Rosette Locking System

## Context

This design was completed during my time helping with
research in a robotics lab at my local university.

The lead professor had previously researched a custom
algorithm allowing swarms of robots to work together
toward a common goal with limited knowledge of one
another and their surroundings.

The algorithm and simulations had been completed in
software. I came onboard to help transform the
software simulations into hardware.

My individual contribution featured in this portfolio
is the adjustable camera mount I designed and
prototyped.

## My Role

For the robots to know where to go, they have to
understand their environment; they needed eyes.

We were going to give each robot cameras, but we
needed to determine the best angle for observing
other robots and their surroundings.

The camera mount therefore needed to be:

- Stable during fast movement
- Adjustable for multiple tests
- Strong and secure
- Compatible with the camera selected by the lab

## Build Process

First, I had to make a backplate that would allow
the camera model the lab had bought to attach to
a 3D print.

I used a super cool electronic caliper that the lab
had to refine the measurements and allow the mount
to screw into the back holes of the camera.

![Camera Backplate and Mount](v3.png)

Once I could attach the camera to a print, I needed
to tackle the rest.

I first explored gimbals, which allowed the piece
to be adjustable but were not strong enough to
reliably maintain camera alignment under fast movement.

To satisfy the requirements, I then thought of a
slot-based system and a system using a rope tie.

But while fiddling with a pen, I realized that I
could harvest the spring from the pen and use a
long screw from the workshop to produce a
spring-loaded mechanism.

![Spring-Loaded Design Iteration](v2.png)

This made me realize the spring could hold the camera
in place, while temporarily compressing it would
allow the camera to be moved.

The final design uses opposing teeth and spring
tension to maintain the camera's orientation.

With a pull and a twist, the camera can be
readjusted and locked into another position.

A screw goes through the central holes and is held
with a spring on one side and a stopper on the other.

## Angular Discretization

The prototype rosette locking mechanism divides a complete
rotation into eight equally spaced angular positions, a final version would divide more for greater opions.

$$\Delta\theta = \frac{360^\circ}{8} = 45^\circ$$

Each position is consequently separated by 45 degrees.

This provides repeatable angular adjustment while
allowing the interlocking teeth to resist unintended
rotation.

Unlike a continuously adjustable friction joint,
this mechanism prioritizes repeatable discrete
positions.

## Final Prototype

![Final Design Explained](FinalVersion_Explained.png)

- [Final CAD Model](FinalVersion.stl)
- [Physical Mechanism Demonstration](SimpleDemo.mp4)

## Completion Status

The mechanical design was completed and physically
prototyped through 3D printing.

My time at the lab ended before I could complete
or observe full integration into the robotic platform.

The material included here represents my own
camera-mount design and prototyping work, not the
broader swarm robotics research conducted by the lab.
