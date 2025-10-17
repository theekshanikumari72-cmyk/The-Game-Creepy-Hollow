using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float turnSpeed = 25f;

    private bool isDead = false;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (isDead) return; // Stop movement when dead

        float horizontalInput = Input.GetAxis("Horizontal");
        float forwardInput = Input.GetAxis("Vertical");

        transform.Translate(Vector3.forward * speed * forwardInput * Time.deltaTime);
        transform.Rotate(Vector3.up, turnSpeed * horizontalInput * Time.deltaTime);
    }

    public void TakeHit()   // Call this when ghost hits player
    {
        if (isDead) return;

        // Notify GameManager
        GameManager.instance.PlayerTookHit();

        // If lives are 0, trigger death
        if (GameManager.instance.playerLives <= 0)
        {
            Die();
        }
        else
        {
            Debug.Log("Player damaged! Lives left: " + GameManager.instance.playerLives);
        }
    }

    void Die()
    {
        isDead = true;

        if (anim != null)
        {
            anim.SetTrigger("Death"); // Play death animation
        }

        // ✅ DO NOT restart directly here.
        // GameManager will show Game Over UI and Restart button.
    }
}
