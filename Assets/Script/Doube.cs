using UnityEngine;
using UnityEngine.InputSystem;
public class Doube : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject ball;
    [Header("Input")]
    public InputAction Copy;
    void Start()
    {
    Copy.Enable();        
    }

    // Update is called once per frame
    void Update()
    {
        if (Copy.triggered)
        {
            Instantiate(ball , transform);
        }
    }
}
