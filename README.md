# Billiards with Custom Physics

Two-player 2D billiards made in Unity without any Rigidbody or Collider: every movement and collision is computed in C#.

Solo project made in October 2024.

## What I programmed

- **Ball physics:** [impulses](Assets/_Scripts/Balls/Parent/Ball.cs) between balls with restitution, wall bounces and friction that does not depend on the frame rate.
- **Shooting:** the player [pulls the mouse back](Assets/_Scripts/Cue/Cue.cs) to set the direction and the power. The next shot waits for the white ball to stop.
- **Pockets and rules:** [seven red and seven yellow balls](Assets/_Scripts/Hole/Hole.cs), the black ball that ends the game and the white ball that goes back to its spot.
- **Turns, score and end of game:** split into small [managers](Assets/_Scripts/Managers).

## Open the project

Unity 2022.3.46f1, scene `Assets/Scenes/MenuScene`.
