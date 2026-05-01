using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerBehavior : MonoBehaviour
{
    public TMP_Text score;
    public float force;

    public Animator anim;
    private bool left;
    private bool right;
    public bool grounded;
    public float elevation;

    public GameObject gameOver;

    public AudioSource jump;

    public Camera cam;

    private float start;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        start = transform.position.y;
        elevation = 0.0f;
        score.SetText("Score: 0");
    }

    // Update is called once per frame
    void Update()
    {
        if(cam.transform.position.y < transform.position.y)
        {
            Vector3 newPos = new Vector3(cam.transform.position.x, transform.position.y + 1.0f, cam.transform.position.z);
            cam.transform.position = newPos;
        }
        if(transform.position.y - start > elevation)
        {
            elevation = (transform.position.y - start);
            score.SetText("Score: " + elevation);
        }
        if (Keyboard.current.aKey.isPressed && !left)
        {
            float newX = transform.position.x - 0.03f;
            Vector2 newPos = new Vector2(newX, transform.position.y);
            transform.position = newPos;
            anim.SetTrigger("Run");
           
        }

        if(Keyboard.current.dKey.isPressed && !right)
        {
            float newX = transform.position.x + 0.03f;
            Vector2 newPos = new Vector2(newX, transform.position.y);
            transform.position = newPos;
            anim.SetTrigger("Run");
        }

        if(Keyboard.current.dKey.wasReleasedThisFrame || Keyboard.current.aKey.wasReleasedThisFrame)
        {
            anim.SetTrigger("idle");
        }

        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            if (grounded)
            {
                GetComponent<Rigidbody2D>().AddForceY(force * 10.0f, ForceMode2D.Impulse);
                grounded = false;
                jump.Play();
            }
        }
    }



    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Left"))
        {
            left = true;
        } else if (other.gameObject.CompareTag("Right"))
        {
            right = true;
        }
        else if (other.gameObject.CompareTag("Killer"))
        {
            this.enabled = false;
            gameOver.SetActive(true);
        }
    }

    void OnCollisionStay2D(Collision2D other)
        {
            if (other.gameObject.CompareTag("Platform"))
            {
                grounded = true;
            }
        }

    void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Left"))
        {
            left = false;
        }
        else if (other.gameObject.CompareTag("Right"))
        {
            right = false;
        }else if (other.gameObject.CompareTag("Platform"))
        {
            grounded = false ;
        }
    }

    public void restart()
    {
        grounded = true;
        elevation = 0.0f;
        score.SetText("Elevation: 0");
        anim.SetTrigger("idle");
        gameOver.SetActive(false);
        this.enabled = true;
    }
}
