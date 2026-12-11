using UnityEngine;

public class ConveyorBelt : MonoBehaviour
{

    [SerializeField] private Vector3 conveyorDirection;
    [SerializeField] private float conveyorSpeed;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        Rigidbody body = collision.collider.attachedRigidbody;
        if (body == null || body.isKinematic) return;

        body.rotation = transform.rotation;

        body.freezeRotation = true;

    }



    private void OnCollisionStay(Collision collision)
    {
        Rigidbody body = collision.collider.attachedRigidbody;
        if (body == null || body.isKinematic) return;

        body.AddForce(transform.forward * conveyorSpeed);

    }

    private void OnCollisionExit(Collision collision)
    {
        Rigidbody body = collision.collider.attachedRigidbody;
        if (body == null || body.isKinematic) return;

        body.freezeRotation = false;

    }



}
