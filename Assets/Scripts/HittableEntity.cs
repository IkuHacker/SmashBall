using System.Collections;
using UnityEngine;

public class HittableEntity : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody m_rb;
    [SerializeField] private Transform m_visuals;


    [Header("Effects")]
    [SerializeField] private ParticleSystem m_hitVFX;
    [SerializeField] private ParticleSystem m_deathVFX;
    [SerializeField] private ParticleSystem m_projectionVFX;


    [Header("Values")]
    [SerializeField] private float m_health = 10;
    [SerializeField] private float m_intesityOnHit = 10;
    [SerializeField] private float m_deathDelay = 0.15f; 

    private float m_startHealth;
    private bool m_isAlive = true;
    private bool m_isProjected = false;

    private Coroutine m_projectionCoroutine;


    private void Awake()
    {
        m_startHealth = m_health;
    }
    void Start()
    {
        
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F))
        {
            Vector3 dir = Vector3.left + Vector3.up * 0.5f;
            Vector3 pos = transform.position - (dir * 0.05f);
            TakeDamage(2, pos);
            ProjectEntity(dir, m_intesityOnHit);
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            Vector3 dir = Vector3.right + Vector3.up * 0.5f;
            Vector3 pos = transform.position - (dir * 0.05f);
            TakeDamage(2, pos);
            ProjectEntity(dir, m_intesityOnHit);

        }
    }

    public void TakeDamage(float damage, Transform damageSource)
    {
        TakeDamage(damage, damageSource.position);

    }

    public void TakeDamage(float damage, Vector3 damagePos)
    {

        if (m_hitVFX) 
        {
            Vector3 dir = (m_visuals.position - damagePos).normalized;
            m_hitVFX.transform.position = damagePos;
            m_hitVFX.transform.right = dir;
        }

        TakeDamage(damage);



    }


    public void TakeDamage(float damage) 
    {
        m_health -= damage;    
        if (m_health <= 0) 
        {
            m_health = 0;
            NotHealthReached();
        }

        if(m_hitVFX) 
        {
            m_hitVFX.Play();
        }
    }

    public void DestroyEntity()
    {
        m_isAlive = false;
        m_rb.linearVelocity = Vector2.zero;

       StartCoroutine(C_DeathDelay());
    }

    public void NotHealthReached() 
    {
        DestroyEntity();
    }

    public void ProjectEntity(Vector3 dir, float intensity, float duration = 0.2f) 
    {
        if (!m_rb.isKinematic) 
        {
            m_rb.linearVelocity *= 0;
        }
        Vector3 force = dir.normalized * intensity;
        Vector3 torqueForce = dir.normalized * (intensity / 2.5f);

        m_rb.AddForce(force, ForceMode.Impulse);
        m_rb.AddTorque(Vector3.forward * intensity * 0.2f, ForceMode.Impulse);

        if(m_projectionCoroutine != null) 
        {
            StopCoroutine(m_projectionCoroutine);
        }

        m_projectionCoroutine = StartCoroutine(C_Projection(duration));
    }

    
    private IEnumerator C_Projection(float duration) 
    {
        m_isProjected = true;
        if(m_projectionVFX) 
        {
            m_projectionVFX.Play();
        }
        yield return new WaitForSeconds(duration);
        if (m_projectionVFX)
        {
            m_projectionVFX.Stop();
        }
        m_isProjected = false;
        Vector3 newVel = m_rb.linearVelocity;
        newVel.x *= 0.3f;
        newVel.y *= 0.7f;
        m_rb.linearVelocity = newVel;

    }

    private IEnumerator C_DeathDelay() 
    {
        yield return new WaitForSeconds(m_deathDelay);

        if (m_deathVFX)
        {
            m_deathVFX.transform.parent = null;
            m_deathVFX.transform.position = transform.position;
            m_deathVFX.Play();
        }

        DestroyObjects();
    }

    private void DestroyObjects() 
    {
        Destroy(gameObject);
    }
}
