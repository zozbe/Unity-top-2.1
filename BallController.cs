using UnityEngine;

public class BallController : MonoBehaviour
{
    public float forceStrength = 10f;  // Kuvvet gücü
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        ApplyInitialForce();  // Baþlangýçta bir kuvvet uygula
    }

    void ApplyInitialForce()
    {
        // Topa baþlangýçta bir kuvvet uyguluyoruz, böylece hareket etmeye baþlasýn
        rb.AddForce(Vector3.forward * forceStrength, ForceMode.Impulse);
    }

    void Update()
    {
        // Burada topa ek kuvvetler eklenebilir
        if (Input.GetKey(KeyCode.W))  // "W" tuþu ile ileriye doðru hareket
        {
            rb.AddForce(Vector3.forward * forceStrength * Time.deltaTime, ForceMode.Force);
        }
    }
}
