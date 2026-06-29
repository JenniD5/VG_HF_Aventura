using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Controls { mobile, pc }

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float doubleJumpForce = 8f;

    public LayerMask groundLayer;
    public Transform groundCheck;

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private bool isGroundedBool = false;
    private bool canDoubleJump = false;

    public Animator playeranim;
    public Controls controlmode;

    private float moveX;
    public bool isPaused = false;
    public bool canMove = true;

    public ParticleSystem footsteps;
    private ParticleSystem.EmissionModule footEmissions;

    public ParticleSystem ImpactEffect;
    private bool wasOnGround;

    public float fireRate = 0.5f;
    private float nextFireTime = 0f;
    private bool canBeDamaged = true;

    // 🔊 AUDIO (agregado)
    public AudioSource audioSource;
    public AudioClip jumpSound;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        sr = GetComponentInChildren<SpriteRenderer>();

        if (footsteps != null)
            footEmissions = footsteps.emission;

        if (controlmode == Controls.mobile && UIManager.instance != null)
        {
            UIManager.instance.EnableMobileControls();
        }

        // 🔊 opcional: tomar automáticamente el AudioSource
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (groundCheck == null) return;

        isGroundedBool = IsGrounded();

        if (!canMove)
        {
            moveX = 0f;
            rb.velocity = new Vector2(0, rb.velocity.y);
            SetAnimations();
            return;
        }

        if (controlmode == Controls.pc)
        {
            moveX = Input.GetAxisRaw("Horizontal");
        }

        if (isGroundedBool)
        {
            canDoubleJump = true;

            if (Input.GetButtonDown("Jump"))
                Jump(jumpForce);
        }
        else if (canDoubleJump && Input.GetButtonDown("Jump"))
        {
            Jump(doubleJumpForce);
            canDoubleJump = false;
        }

        if (!isPaused)
        {
            if (controlmode == Controls.pc &&
                Input.GetButtonDown("Fire1") &&
                Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + 1f / fireRate;
            }
        }

        SetAnimations();

        if (Mathf.Abs(moveX) > 0.01f)
            FlipSprite(moveX);

        if (!wasOnGround && isGroundedBool && ImpactEffect != null)
        {
            ImpactEffect.transform.position = groundCheck.position;
            ImpactEffect.Play();
        }

        wasOnGround = isGroundedBool;
    }

    private void FixedUpdate()
    {
        if (!canMove)
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
            return;
        }

        rb.velocity = new Vector2(moveX * moveSpeed, rb.velocity.y);
    }

    private void Jump(float force)
    {
        rb.velocity = new Vector2(rb.velocity.x, 0);
        rb.AddForce(Vector2.up * force, ForceMode2D.Impulse);

        if (playeranim != null)
            playeranim.SetTrigger("jump");

        // 🔊 sonido de salto (agregado)
        if (audioSource != null && jumpSound != null)
            audioSource.PlayOneShot(jumpSound);
    }

    private bool IsGrounded()
    {
        float radius = 0.15f;
        Collider2D hit = Physics2D.OverlapCircle(groundCheck.position, radius, groundLayer);
        return hit != null;
    }

    public void SetAnimations()
    {
        if (playeranim == null) return;

        bool isRunning = Mathf.Abs(moveX) > 0.01f && isGroundedBool;
        playeranim.SetBool("run", isRunning);
        playeranim.SetBool("isGrounded", isGroundedBool);

        if (footsteps != null)
            footEmissions.rateOverTime = isRunning ? 35f : 0f;
    }

    private void FlipSprite(float direction)
    {
        if (sr == null) return;

        if (direction > 0)
            sr.flipX = false;
        else if (direction < 0)
            sr.flipX = true;
    }

    public void MobileMove(float value) { moveX = value; }

    public void MobileJump()
    {
        if (isGroundedBool)
            Jump(jumpForce);
        else if (canDoubleJump)
        {
            Jump(doubleJumpForce);
            canDoubleJump = false;
        }
    }

    public void Shoot()
    {
        // lógica de disparo
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Hazard") && canBeDamaged)
        {
            StartCoroutine(DamageCooldown());

            if (GameManager.instance != null)
                GameManager.instance.TakeDamage();
        }
    }

    IEnumerator DamageCooldown()
    {
        canBeDamaged = false;
        yield return new WaitForSeconds(1f);
        canBeDamaged = true;
    }
}