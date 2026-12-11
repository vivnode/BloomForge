# Bloom Forge

I studied Symbolic Systems with a focus on cognitive science, so I tend to look at technology from the lens of where a mind meets a machine, what the system is actually doing, and what the person on the other side
feels while it operates. A slot machine is a small, clear example of both at once. Underneath it is math and
rules that have to be exact, and on top of it is an experience built around anticipation, entertainment, and surprise. 

Bloom Forge is my way of learning that from the inside! It's a nature-themed 5x3 slot with a C# math engine
and a Unity front-end. It's currently a work in progress! The symbols are colored placeholders while I draw the final art in Procreate.

![Bloom Forge](docs/prototype_visual.png)

The engine in "Assets/Scripts/Core" has no Unity code, so I can test it on its own. The outcome of a spin is
decided there before anything is drawn, and "GameController" only displays it. Randomness sits behind an
interface so spins can be repeated for tests and replays.

I tuned the reel strips for about 94% RTP with an AI-assisted Python simulation. I haven't verified that
math myself yet; a C# simulator is next, along with unit tests, Bloom Spins (free spins), and the final art. I'm also considering adding a control in the Unity scene where users can select their bets. 
