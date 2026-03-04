using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Ball : MonoBehaviour
{
    public Button jumpButton;
    public int jumps;
    public float score;
    public TextMeshProUGUI scoretext;
    public GameObject scorelinepr;
    public float speed;
    public float jumpForce;
    private Rigidbody2D rb;
    private GameObject scoreline;
    void Start()
    {
        score = transform.position.y+transform.localScale.y/2;
        scoreline = Instantiate(scorelinepr, new Vector2(0, transform.position.y + transform.localScale.y / 2), Quaternion.identity);
        rb= GetComponent<Rigidbody2D>();
    }
    public void MoveLeft()
    {
        rb.linearVelocity += new Vector2(-speed, 0);
    }
    public void MoveRight()
    {
        rb.linearVelocity += new Vector2(speed, 0);
    }
    public void Jump()
    {
        rb.linearVelocity = new Vector2(0, Mathf.Abs(rb.linearVelocity.y)+jumpForce);
    }
    void Update()
    {
        if (transform.position.y + transform.localScale.y / 2 > score)
        {
            score = transform.position.y + transform.localScale.y / 2;
            scoretext.text ="Score:"+(int)(transform.position.y + transform.localScale.y / 2);
            scoreline.transform.position=new Vector3(scoreline.transform.position.x, transform.position.y + transform.localScale.y / 2, 0);
        }
    }
}
