using System.Collections;
using UnityEngine;

public class CharaController2D : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody m_rb;
    [SerializeField] private Animator m_anim;
    [SerializeField] private GroundCheck m_groundCheck;
    [SerializeField] private ParticleSystem m_onLandVFX;


    [Header("Values")]
    [SerializeField] private float m_acceleration = 50f;
    [SerializeField] private float m_maxSpeed = 20f;
    [SerializeField] private float m_dampingOnStop = 8f;
    [SerializeField] private float m_turnSpeed = 15f;

    [SerializeField] private float m_jumpImpulse = 20f;
    [SerializeField] private float m_maxJumpDuration = 0.2f;
    [SerializeField] private float m_jumpAddedForce = 15f;
    [SerializeField] private float m_fallGraviity = 8f;

    [SerializeField] private Vector3 m_landVFXOffset;

    private Vector2 m_currentMoveInput;
    private Vector2 m_lastInput;

    private bool m_isMoving = false;
    private bool m_isGrounded = false;
    private bool m_isJumping = false;

    private float m_currentGravityMultiplier = 1f;
    private Coroutine m_jumpCoroutine;


    void Start()
    {
        //Can be used for initialization if needed
    }

    void Update()
    {
        // Update damping and orientation
        SetGravity();
        SetDamping();
        SetOrientation();

        // Get horizontal input
        float m_horizontal = Input.GetAxisRaw("Horizontal");

        m_currentMoveInput = Vector2.right * m_horizontal;

        // Store last input direction
        if (m_horizontal != 0)
        {
            m_lastInput = m_currentMoveInput;
        }

        // Handle start/stop moving events
        if (m_currentMoveInput != Vector2.zero) 
            OnStartMoving();
        else 
            OnStopMoving();

        // Handle jump input
        if (Input.GetButtonDown("Jump") && CanJump()) 
        {
            OnJump();
        }

        if (Input.GetButtonUp("Jump")) 
        {
            OnJumpEnd();
        }



    }

    private void FixedUpdate()
    {

        // Apply movement force
        float acceleration = m_acceleration;
        m_rb.AddForce(m_currentMoveInput * acceleration, ForceMode.Acceleration);

        m_rb.linearVelocity = Vector2.ClampMagnitude(m_rb.linearVelocity, m_maxSpeed);

        SetIsGrounded(m_groundCheck.IsHitting);

        m_rb.AddForce(Physics.gravity * (m_currentGravityMultiplier - 1f), ForceMode.Acceleration);
    }

    private void SetGravity()
    {
        if(m_isGrounded) 
        {
            m_currentGravityMultiplier = 1f;
        }
        else 
        {
            if (m_isJumping) 
            {
                m_currentGravityMultiplier = 1f;
            }
            else
            {
                m_currentGravityMultiplier = m_fallGraviity;
            }
        }
    }

    private void OnJump() 
    {
        m_isJumping = true;
        m_anim.SetTrigger("OnJump");
        m_rb.AddForce(Vector2.up * m_jumpImpulse, ForceMode.Impulse);

        m_jumpCoroutine = StartCoroutine(C_Jump());

    }

    private void OnJumpEnd() 
    {
        m_isJumping = false;

        if(m_jumpCoroutine != null) 
        {
            StopCoroutine(m_jumpCoroutine);
        }
    }

    private IEnumerator C_Jump() 
    {
        float timer = 0f;
        float duration = m_maxJumpDuration;
        while (timer < duration) 
        {
            timer += Time.deltaTime;
            m_rb.AddForce(Vector2.up * m_jumpAddedForce, ForceMode.Acceleration);
            yield return new WaitForFixedUpdate();
        }

        OnJumpEnd();
    }

    private void OnLand()
    {
        m_anim.SetTrigger("OnLand");
        if(m_onLandVFX)
            m_onLandVFX.transform.position = transform.position + m_landVFXOffset;
        m_onLandVFX.Play();
        OnJumpEnd();
    }

    private void OnStartMoving() 
    {
        if(!m_isMoving && m_isGrounded) 
        {
            m_isMoving = true;
            m_anim.SetTrigger("OnStartMoving");
            m_anim.SetBool("IsMoving", true);
        }
    }

    private void OnStopMoving()
    {
        if (m_isMoving)
        {
            m_isMoving = false;
            m_anim.SetBool("IsMoving", false);

        }
    }

    private void SetDamping()
    {
        if (!m_isGrounded)
        {
            // En l'air
            m_rb.linearDamping = 0f;
        }
        else
        {
            // Au sol
            if (m_isMoving)
                m_rb.linearDamping = 0f;
            else
                m_rb.linearDamping = m_dampingOnStop;
        }

    }


    private void SetOrientation()
    {
        if(m_lastInput.x != 0) 
        {
            transform.right = Vector3.RotateTowards(transform.right, m_lastInput, Time.deltaTime * m_turnSpeed, 0);

        }
    }

    private void SetIsGrounded(bool isGrounded) 
    {

        if(isGrounded && !m_isGrounded) 
        {
            OnLand();
        }

        m_isGrounded = isGrounded;
    }

    private bool CanJump() 
    {
        return m_isGrounded;
    }


}
