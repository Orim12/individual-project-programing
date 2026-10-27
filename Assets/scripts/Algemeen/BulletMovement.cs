using UnityEngine;

// Moves a bullet forward in a straight line.
// Attach this to the bullet prefab. It uses the bullet's local up axis (Y),
// which is why the bullet prefab should be rotated to face its firing direction.
public class BulletMovement : MonoBehaviour
{
     public float Speed = 10f;

    void Update()
    {
        // Move along our own up axis, scaled by deltaTime so the speed is frame-rate independent.
        transform.position += transform.up * Speed * Time.deltaTime;
    }
}
