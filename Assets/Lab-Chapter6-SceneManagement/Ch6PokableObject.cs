using UnityEngine;
using TMPro;
using GameDev3Library.InteractionSystem;


    public class Ch6PokableObject : MonoBehaviour
    {
        [SerializeField] protected TextMeshProUGUI m_InteractionTxt;
        [SerializeField] protected float m_Power = 10;
        private Rigidbody m_rigidBody;

        private void Start()
        {
            m_rigidBody = GetComponent<Rigidbody>();
        }

        public void Jump()
        {
            m_rigidBody.AddForce(Vector3.up*m_Power,ForceMode.Impulse);
        }
    }
