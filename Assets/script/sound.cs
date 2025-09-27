using UnityEngine;

public class sound : MonoBehaviour
{
    //[SerializeField]
    private AudioSource _source;
    public AudioClip Gnormal;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _source = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        gunFireSound();
    }

    void gunFireSound ()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _source.PlayOneShot(Gnormal);
        }
    }
}
