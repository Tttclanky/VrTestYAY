using UnityEngine;

public class MouseBehavior : MonoBehaviour
{
    private Vector3 mousePosition;
	public float moveSpeed = 0.1f;
    public Sprite sprite1;
    public Sprite sprite2;
    public SpriteRenderer spriteRenderer;
    public Sprite sprite3;
    public bool MoveObject = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
        MoveObject = false;
       

    }

    // Update is called once per frame
    void Update()
    {  
         if (MoveObject = true)
    {
         Cursor.visible = false;
        mousePosition = Input.mousePosition;
		mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);
		transform.position = Vector2.Lerp(transform.position, mousePosition, moveSpeed);
        Debug.Log(MoveObject);
    }
        
       
    }
    void OnTriggerEnter2D(Collider2D otherObject)
    {
        switch (otherObject.gameObject.tag)
        {
        case "UI":
            spriteRenderer.sprite = sprite2;
            break;
        case "Pet":
            spriteRenderer.sprite = sprite3;
            
            
            break;
        }
    }
    void OnTriggerExit2D(Collider2D otherObject)
    {
        
        
    }
    public void yes()
    {
        MoveObject = true;
    }
    
}
