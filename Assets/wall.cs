using UnityEngine;

public class wall : MonoBehaviour
{
    public Rigidbody2D myRB;
    public float speed = 10f;
    public float xLimit = -13f;
    private float originalY;
    public Vector3 direction = Vector3.left;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalY = transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        myRB.linearVelocity = Vector3.left*speed;
        if (transform.position.x < xLimit)
        {
            Vector3 newPos = new Vector3(-xLimit, transform.position.y, 0f);
            newPos.y = originalY + Random.Range(-2, 2);
            transform.position = newPos;
        }
    }

    //void OnCollisonEnter2D(collision2D collision)
    //{ GameObject go = collision2D.gameObject; }

   // void OnCollisionStay2D(Collision2D collision)
    //{
        
    //}

    //void OnCollisionExit2d(Collision2D collision)
    //{
        
   // }
}
