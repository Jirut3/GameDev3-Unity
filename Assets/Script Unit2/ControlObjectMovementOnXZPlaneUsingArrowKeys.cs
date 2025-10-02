using UnityEngine;
using System.Collections.Generic;
using System.Collections;


    public class ControlObjectMovementOnXZPlaneUsingArrowKeys : StepMovement
    {
        // Update is called once per frame
        void Update()
        {
            //GetKey
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                MoveLeft();
            }
            else if (Input.GetKey(KeyCode.RightArrow))
            {
                MoveRight();
            }
            else if (Input.GetKey(KeyCode.UpArrow))
            {
                MoveForward();
            }
            else if (Input.GetKey(KeyCode.DownArrow))
            {
                MoveBackward();
            }
        
        }
    }
