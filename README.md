# Billiards with Custom Physics

2D billiards game made in Unity without any Rigidbody or Collider: every collision is computed in C#.

Solo project, October 2024.

## What I programmed

- [Ball](Assets/_Scripts/Balls/Parent/Ball.cs): ball-to-ball impulses with restitution, wall bounces and friction.
- [Cue](Assets/_Scripts/Cue/Cue.cs): aiming and shot power with the mouse.
- [Hole](Assets/_Scripts/Hole/Hole.cs): potting detection.
- [Managers](Assets/_Scripts/Managers): turns, score and victory.

## Open the project

Unity 2022.3.46f1, scene "Assets/Scenes/MenuScene".
