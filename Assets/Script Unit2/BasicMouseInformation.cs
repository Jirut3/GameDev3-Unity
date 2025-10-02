using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;


    public class BasicMouseInformation : MonoBehaviour
    {
        public Text m_TextMousePosition;

        void Update()
        {
            m_TextMousePosition.text = Input.mousePosition.ToString();
        }
    }
