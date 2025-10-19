using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float turnSpeed = 25f;

    private bool isDead = false;
    private Animator anim;

    private AudioSource playerAudio;

    public ParticleSystem explosionParticle;
    public ParticleSystem collectParticle;    // Pumpkin collect particle

    public AudioClip collectPumpkins;
    public AudioClip collideGhost;





    void Start()
    {
        anim = GetComponent<Animator>();
        
        // Disable movement at start
        enabled = false;

        // ✅ Get AudioSource (assumes it exists on Player)
        playerAudio = GetComponent<AudioSource>();
        if (playerAudio == null)
        {
            Debug.LogError("Player AudioSource missing! Please add an AudioSource component to Player.");
        }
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

        // ✅ Play ghost collision sound
        if (collideGhost != null && playerAudio != null)
        {
            playerAudio.PlayOneShot(collideGhost, 1.0f);
            Debug.Log("Ghost collision sound played!");
        }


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
        
        // ✅ Play pumpkin collect sound
        if (collectPumpkins != null && playerAudio != null)
        {
            playerAudio.PlayOneShot(collectPumpkins, 1.0f);
            Debug.Log("Pumpkin collect sound played!");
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
