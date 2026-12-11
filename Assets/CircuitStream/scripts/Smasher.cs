using UnityEngine;
public class Smasher : MonoBehaviour
{
    [SerializeField] private float breakSpeed = 1.5f;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.relativeVelocity.magnitude < breakSpeed) return;

        // Is the thing we hit destroyable? Ask for the interface.
        if (collision.gameObject.TryGetComponent(out IDestroyable destroyable))
        {
            destroyable.OnCollided();
        }
    }
}
