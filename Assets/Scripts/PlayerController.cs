using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float turnSpeed = 25f;

    private bool isDead = false;
    private Animator anim;

    public ParticleSystem explosionParticle;
    public ParticleSystem collectParticle;    // Pumpkin collect particle

    void Start()
    {
        anim = GetComponent<Animator>();
        // Disable movement at start
        enabled = false;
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

        // ✅ Play particle effect safely
        if (explosionParticle != null)
        {
            // Detach from player so it isn't disabled by the Animator or player destruction
            explosionParticle.transform.SetParent(null);
            explosionParticle.gameObject.SetActive(true);
            explosionParticle.Play();
        }
    }
    

    // Collect pumpkin
    void CollectPumpkin(GameObject pumpkin)
    {
        if (isDead) return;

        if (collectParticle != null)
        {
            ParticleSystem particle = Instantiate(collectParticle, pumpkin.transform.position, Quaternion.identity);
            particle.Play();
            Destroy(particle.gameObject, particle.main.duration);
        }

        GameManager.instance.PumpkinCollected();
        Destroy(pumpkin);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Pumpkin"))
        {
            CollectPumpkin(other.gameObject);
        }
    }

}
