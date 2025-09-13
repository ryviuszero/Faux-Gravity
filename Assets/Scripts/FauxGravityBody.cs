using UnityEngine;

[RequireComponent (typeof (Rigidbody))]
public class FauxGravityBody : MonoBehaviour
{
    private FauxGravityAttractor planet;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.useGravity = false;
        planet = GameObject.Find("Planet").GetComponent<FauxGravityAttractor>();
    }

    // Update is called once per frame
    void Update()
    {
        planet.Attract(rb);
    }
}
