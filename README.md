Test assigment for a recruitment process
For candidate assesment only. See LICENSE file for more info

I made this project back in 2022 for a recruitment process

---

Álvaro Pérez Alarcón

General overview:
- The project was created on Unity 2020.3.32f1
- The game runs from the "Main" scene
- Works with 16:10 aspect ratio. I didn't implement any camera system so the game cannot adapt to different sized boards
- Game has no UI (everything is diegetic).
	- drag objects to merge them
	- Item A - yellow ball with eyes
	- Item B - green ball with factory elements
		- Passive producers are indicated by the cyllinder and cog wheel on the left side
		- Active producers are indicated by the cyllinder and cog wheel on the right side
- Press Q to save current board state
- Press W to load previously saved board state

Possible improvements
 - A dynamic camera system that adapts to different board sizes
 - Better save/load system, possibly with JSON instead of custom serialization. Launch the game from a saved game
 - Use type ids rather than ScriptableObject references to define the board. (That would have played better with the save & load system)



 This project was implemented in approximately 16 hours.