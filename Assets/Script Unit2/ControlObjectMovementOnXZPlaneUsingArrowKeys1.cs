using UnityEngine;
using UnityEngine.InputSystem;


    public class ControlObjectMovementOnXZPlaneUsingArrowKeys1 : StepMovement
    {
        
        // Update is called once per frame
        void Update()
        {
            Keyboard keyboard = Keyboard.current;
            //GETKEY
            if (keyboard[Key.LeftArrow].isPressed)
            {
                MoveLeft();
            }
            else if (keyboard[Key.RightArrow].isPressed)
            {
                MoveRight();
            }
            else if (keyboard[Key.UpArrow].isPressed)
            {
                MoveForward();
            }
            else if (keyboard[Key.DownArrow].isPressed)
            {
                MoveBackward();
            }
        }
    }
