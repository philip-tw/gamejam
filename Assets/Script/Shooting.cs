using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [Header("Foece")]
    [SerializeField]private float leftForce = 5;
    [SerializeField]private float rightForce = 5;
    [SerializeField]private float allForce =0; // right + left 
    [SerializeField]private float FirstForce = 12 ; 
    
    Rigidbody rb;
    bool IsGround = true;
    [Header("KeyCode")]
    public InputAction right;
    public InputAction left;
    public InputAction fire;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        left.Enable();
        right.Enable();
        fire.Enable();
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (left.triggered && allForce>-10)
        {
            allForce += leftForce;
        }
        if (right.triggered && allForce<10)
        {
            allForce += rightForce;
        }
        if (fire.triggered && IsGround)
        {
        rb.AddForce(Vector3.up * FirstForce , ForceMode.Impulse);
        rb.AddForce(Vector3.right * allForce , ForceMode.Impulse);
        }    
    }

    private void OnTriggerExit(Collider collider)
    {
        if (collider.CompareTag("Ground"))
    {
        IsGround = false;
        Debug.Log("no");
    }
}
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Ground"))
    {
        IsGround = true;
        Debug.Log("ok");
    }
}

}
