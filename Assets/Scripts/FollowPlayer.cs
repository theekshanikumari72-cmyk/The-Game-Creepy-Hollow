using UnityEngine;

public class FollowPlayer : MonoBehaviour
{

    [Header("References")]
    public Transform player;          // Drag the car’s transform here in the Inspector


    private Vector3 offset = new Vector3(0f, 2f, -4f);
    public float positionSmoothTime = 0.2f;   // Smaller = snappier
    public float rotationSmoothTime = 0.1f;   // Smaller = faster rotation follow

    private Vector3 velocity = Vector3.zero;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void LateUpdate()
    {
        if (!player) return;

        // Target position: player position + the car’s rotation applied to the offset
        Vector3 targetPos = player.position + player.rotation * offset;

        // Smoothly move camera toward target
        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref velocity, positionSmoothTime);

        // Smoothly rotate camera to match the car's facing direction
        Quaternion targetRot = Quaternion.LookRotation(player.forward, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime / rotationSmoothTime);


        //Offset the camera behind the player by adding to the player's position
        //transform.position = player.transform.position + offset;


    }
}
