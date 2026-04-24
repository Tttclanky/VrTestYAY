using UnityEngine;

public class DeleteWhenBullet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision otherObject)
    {
        switch (otherObject.gameObject.tag)
        {
            case "Bullet":
            Destroy(gameObject);
            break;
        }
    }
}
