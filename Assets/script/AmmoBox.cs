using UnityEditor;
using UnityEngine;

public class AmmoBox : MonoBehaviour
{
    public float aliveTime = 20f;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke(nameof(destroySelf), aliveTime);
    }

    // Update is called once per frame
    void Update()
    {
        gameObject.transform.Rotate(Vector3.up * 180 * Time.deltaTime);
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) destroySelf();
        
    }

    void destroySelf()
    {
        Destroy(gameObject);
    }

    
}
