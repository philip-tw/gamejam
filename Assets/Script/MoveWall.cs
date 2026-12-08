using UnityEngine;

public class MoveWall : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private int speed = 10 ;
    
    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;
    }
    
    private void OnTriggerEnter(Collider collider)
        {
            Debug.Log("yes");
            speed = -speed;
        }

}
