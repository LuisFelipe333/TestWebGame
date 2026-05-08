using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleMovement : MonoBehaviour
{
    public float speed = 5f;

    private Vector2 movement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     
    }

    // Update is called once per frame
    void Update()
    {
        float movH = Input.GetAxis("Horizontal");
        float movV = Input.GetAxis("Vertical");

        // transform.Translate(Time.deltaTime * velocidad * new Vector3(movH, movV, 0));  
        transform.Translate(new Vector3(movH, movV, 0) * (speed * Time.deltaTime));
  
        
    }   
}
