using UnityEngine;

public class RotationLocker : MonoBehaviour
{
    private Quaternion _initialRotation;

    void Start()
    {
        // เก็บ Rotation เริ่มต้นไว้
        _initialRotation = transform.rotation;
    }

    void LateUpdate()
    {
        // ล็อค Rotation กลับไปเป็นค่าเริ่มต้นทุกเฟรม
        transform.rotation = _initialRotation;
    }
}