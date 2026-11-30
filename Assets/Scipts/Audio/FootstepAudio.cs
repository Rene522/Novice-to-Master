using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class FootstepAudio : MonoBehaviour
{
    [SerializeField] private CharacterController characterController;


    [Header("Footsteps")]
    [SerializeField] private AudioClip[] footstepClips; //array of footsteps

    [Header("Timings")]
    [SerializeField] private float walkInterval = 0.5f;//how often footsteps sound
    [SerializeField] private float sprintInterval = 0.3f;

    [Header("Randomisation")] //randomizes pitch and volume in a certain range
    [SerializeField] private Vector2 pitchRange = new Vector2(0.9f, 1.1f); 
    [SerializeField] private Vector2 volumeRange = new Vector2(0.8f, 1f);

    [Header("Movement")]
    [SerializeField] private float movementThreshold = 0.1f; //determines wether or not youre sprinting
    [SerializeField] private bool isSprinting;

    private AudioSource audioSource;
    private float footstepTimer;
    private int lastClipIndex = -1;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (characterController == null)
            characterController = GetComponentInParent<CharacterController>();

        audioSource.playOnAwake = false;
    }

    private void Update()
    {
        if (characterController == null || //checks
            footstepClips == null ||
            footstepClips.Length == 0)
            return;

        Vector3 velocity = characterController.velocity; //get velocity
        velocity.y = 0f;

        bool isMoving = velocity.magnitude > movementThreshold; //is player moving?

        if (!isMoving || !characterController.isGrounded) //grounded check
        {
            footstepTimer = 0f;
            return;
        }

        float interval = isSprinting ? sprintInterval : walkInterval; //sets footstep speed based on if sprinting

        footstepTimer += Time.deltaTime;

        if (footstepTimer >= interval) //after timer play footstep
        {
            PlayFootstep();
            footstepTimer = 0f;
        }
    }

    private void PlayFootstep()
    {
        int clipIndex = Random.Range(0, footstepClips.Length); //selects random footstep

        if (footstepClips.Length > 1) //makes sure same footstep isnt played twice
        {
            while (clipIndex == lastClipIndex)
                clipIndex = Random.Range(0, footstepClips.Length);
        }

        lastClipIndex = clipIndex; //saves chosen footstep

        AudioClip clip = footstepClips[clipIndex]; //grabs actual audio clip

        if (clip == null) //checks to make sure there is one
            return;

        audioSource.pitch = Random.Range(
            pitchRange.x, pitchRange.y); //randomise pitch

        float volume = Random.Range( 
            volumeRange.x, volumeRange.y); //randomise volume

        audioSource.PlayOneShot(clip, volume); //play sound
    }

    public void SetSprinting(bool sprinting)
    {
        isSprinting = sprinting; //finds if player is sprinting
    }
}
