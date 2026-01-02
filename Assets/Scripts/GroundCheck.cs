using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    [Header("Values")]
    [SerializeField] private Vector3 m_groundCheckOffset;
    [SerializeField] private Vector3 m_groundCheckDirection;
    [SerializeField] private float m_rayDisance;
    [SerializeField] private LayerMask m_groundLayers;

    private bool m_isHitting = false;

    public bool IsHitting { get => m_isHitting; set => m_isHitting = value; }

    void Update()
    {
        DoRaycast();    
    }

    private void DoRaycast() 
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position + m_groundCheckOffset, m_groundCheckDirection, out hit, m_rayDisance, m_groundLayers))
        {
            SetIsHitting(true);
            Debug.Log("Grounded on: " + hit.collider.name);
        }
        else
        {
            SetIsHitting(false);
            Debug.Log("Not Grounded");

        }
    }

    public void SetIsHitting(bool value) 
    {
        m_isHitting = value;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        if(m_isHitting)
            Gizmos.color = Color.green;

        Vector3 from = transform.position + m_groundCheckOffset;
        Vector3 to = from + m_groundCheckDirection.normalized * m_rayDisance;
        Gizmos.DrawLine(from, to);
    }
}
