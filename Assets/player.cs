using UnityEngine.SceneManagement;
using UnityEngine;

public class player : MonoBehaviour
{
    public float speed = 150;
    public float maxV = 5f;
    public KeyCode spaceKey = KeyCode.Space;

    public Rigidbody2D myRB;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRB = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            Jump(speed);
        }
    }

    void FixedUpdate()
    {
        Vector3 myInput = Vector3.zero;
        
        if (Input.GetKey(spaceKey))
        {
            myInput = myInput + Vector3.up;
        }
        
        myInput = new Vector3(myInput.x * speed * Time.fixedDeltaTime, myRB.linearVelocity.y, 0f);
        myRB.linearVelocity = myInput;

        myRB.linearVelocity = Vector3.ClampMagnitude(myRB.linearVelocity, maxV);
        Debug.Log("player input dir: " + myInput );
    }

    void Jump(float jumpForce)
    {
        Vector3 jump = new Vector3(0,jumpForce,0);
        myRB.AddForce(jump);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        SceneManager.LoadScene("EndScene");
    }
}
