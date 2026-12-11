using UnityEngine;

public class GlassObject : MonoBehaviour, IDestroyable
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnCollided()
    {
        Destroy(this.gameObject);
    }


}
