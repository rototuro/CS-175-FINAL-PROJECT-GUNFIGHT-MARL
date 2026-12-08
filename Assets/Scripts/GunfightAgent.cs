using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using UnityEngine;

public class GunfightAgent : Agent
{
    [Header("Player Attributes")] 
    [SerializeField] private float movementSpeed = 6f;
    [SerializeField] private float shootCooldown = 0.5f;
    [SerializeField] private int maximumHitpoints = 3;
    
    [Header ("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform aimPivot;
    [SerializeField] private Transform muzzle;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private GunfightAgent opponent;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Camera gameCamera;

    private int _hitpoints;
    private float _gunCooldown;

    public override void OnEpisodeBegin()
    {
        _hitpoints = maximumHitpoints;
        _gunCooldown = 0f;
        transform.position = spawnPoint.position;
        rb.linearVelocity = Vector3.zero;
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        _gunCooldown = Mathf.Max(0f, _gunCooldown - Time.fixedDeltaTime);
        ApplyActions(actions);
    }

    /* The <in> parameter modifier passes a read-only reference as a parameter.
     The <out> parameter allows a function to return a value via <out>. */
    public override void Heuristic(in ActionBuffers actionsOut)
    {
        ActionSegment<float> continuous = actionsOut.ContinuousActions;
        ActionSegment<int> discrete = actionsOut.DiscreteActions;
        
        /* MOVEMENT */
        float movementX = Input.GetAxisRaw("Horizontal");
        float movementY = Input.GetAxisRaw("Vertical");
        Vector2 movement = new Vector2(movementX, movementY);
        if (movement.sqrMagnitude > 1f)
        {
            movement.Normalize();
        }
        continuous[0] = movement.x;
        continuous[1] = movement.y;
        
        /* AIMING */
        float aimAngle = 0f;
        if (gameCamera && aimPivot)
        {
            Vector3 cursorPosition = gameCamera.ScreenToWorldPoint(Input.mousePosition);
            Vector2 cursorVector = cursorPosition - aimPivot.position;
            float angle = Mathf.Atan2(cursorVector.y, cursorVector.x) * Mathf.Rad2Deg;
            aimAngle = Mathf.Clamp(angle / 180f, -1f, 1f);
        }
        continuous[2] = aimAngle;
        
        /* FIRING */
        discrete[0] = Input.GetMouseButton(0) ? 1 : 0;
    }

    public void ApplyActions(ActionBuffers actions)
    {
        ;
    }
}
