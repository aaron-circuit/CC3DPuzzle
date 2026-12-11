using System;
using System.Collections;
using UnityEngine;

public class UnlockDoor : MonoBehaviour
{
    [SerializeField] private Rigidbody objectToUnlock;

    private Collider lastCollider;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Key"))
        {
            lastCollider = other;
            StartCoroutine("UnlockDoorPhysics");
        }
    }

    private IEnumerator UnlockDoorPhysics()
    {
        Debug.Log("Unlocking door");
        yield return new WaitForSeconds(2f);
        Debug.Log("Door unlocked");
        objectToUnlock.isKinematic = false;

    }
}
