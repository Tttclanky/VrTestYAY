using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
float xvalue = 5.3f;
float yvalue = 5.3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
          Vector2 moveValue = InputSystem.actions.FindAction("Move").ReadValue<Vector2>(); 
          transform.Translate(moveValue.x * Time.deltaTime * xvalue, moveValue.y * Time.deltaTime * yvalue, 0);  
    }
}
