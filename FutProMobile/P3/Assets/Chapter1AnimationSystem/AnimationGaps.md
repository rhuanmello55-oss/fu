# Chapter 1 — asset gaps

This list is based only on the 16 FBXs currently present in `Assets/Game/Animations/Players`.

Available: `Soccer Idle`, `Offensive Idle`, `Strike Foward Jog`, `Dribble`, `Soccer Pass`, `Receive Soccerball`, `Kick Soccerball`, `Header Soccerball`, `Soccer Tackle`, `Standing Up`, `Goalkeeper Idle`, `Goalkeeper Sidestep`, `Goalkeeper Catch`, `Goalkeeper Diving Save`, `Goalkeeper Body Block`, `Goalie Throw`.

Missing dedicated clips: Walk, Run, Sprint, Start Running, Stop Running, Turn Left, Turn Right, Strafe Left, Strafe Right, Backward, Direction Change, Ball Control, First Touch, Close Control, Shielding, Through Pass, Cross, Normal Shot, Power Shot, Finesse Shot, Chip Shot, Low Save, High Save, Parry, Recovery.

Requirements for each missing production asset: FBX, same Humanoid-compatible player/goalkeeper rig as the target prefab, 30 or 60 FPS, clean in-place root with no world translation, explicit loop flag for locomotion, and named contact/foot events where gameplay timing needs them. No substitute clip is silently assigned.
