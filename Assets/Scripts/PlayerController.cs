using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Animator animator;
    private float vertical;
    private float horizontal;
    public float speed = 4f;
    public float gravity = -9.81f;
    public float jumpHeight = 5f;
    private Vector3 velocity;
    private CharacterController characterController;
    private bool isGrounded;
    public Sounds sounds;
    private GameManager gameManager;
    void Start()
    {
        animator = GetComponent<Animator>();
        characterController = GetComponent<CharacterController>();
        gameManager = GameObject.FindObjectOfType<GameManager>();
        sounds = GameObject.FindObjectOfType<Sounds>();
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            animator.SetTrigger("Reload");
            sounds.ReloadSound();
            gameManager.bullets = gameManager.maxBullets;
            gameManager.UpdateReloadText();
        }

        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");
        if (vertical != 0)
        {
            animator.SetBool("Run",true);
            if (!sounds.stepSounds.isPlaying)
            {
                sounds.stepSounds.Play();
            }
        }
        else
        {
            animator.SetBool("Run", false);
            if (sounds.stepSounds.isPlaying)
            {
                sounds.stepSounds.Stop();
            }
        }

        Vector3 moving = transform.right * horizontal + transform.forward * vertical;
        characterController.Move(moving * speed * Time.deltaTime);

        isGrounded = characterController.isGrounded;
       
        if(Input.GetKey(KeyCode.Space) && isGrounded)
        {
            velocity.y = jumpHeight;
        }
        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Medic"))
        {
            gameManager.Heallochka();
        }
        
            
    }
}
