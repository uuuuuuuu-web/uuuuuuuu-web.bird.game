using UnityEngine;

public class bird : MonoBehaviour
{
    public logicscript logic;
    public Rigidbody2D myRigidbody;
    public bool birdIsAlive = true;
	public float flapStrength;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<logicscript>(); 
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) == true && birdIsAlive == true)
	{ 
		myRigidbody.linearVelocity = Vector2.up * flapStrength;
	}
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameOver();
        birdIsAlive = false;
    }
}
