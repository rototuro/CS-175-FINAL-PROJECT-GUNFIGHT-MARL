using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

public class GunfightAgent : Agent
{
    [Header("Reward Function")] 
    [SerializeField] private float stepPenalty = 0.0005f;
    
    [Header("Player Attributes")] 
    [SerializeField] private float movementSpeed = 6f;
    
    public enum WeaponMode
    {
        StandardProjectile,
        HitscanLaser
    }
    [SerializeField] private WeaponMode weaponMode = WeaponMode.StandardProjectile;

    [SerializeField] private float shootCooldown = 0.5f;
    [SerializeField] private int maximumHitpoints = 3;

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform aimPivot;
    [SerializeField] private Transform muzzle;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private HitscanLaser laserBeam;
    [SerializeField] private GunfightAgent opponent;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Camera gameCamera;
    [SerializeField] private Transform projectileContainer;
    [SerializeField] private ArenaObstacleRandomizer arenaObstacleRandomizer;

    private int _hitpoints;
    private float _gunCooldown;

    private void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (gameCamera == null) gameCamera = Camera.main;
    }

    public override void OnEpisodeBegin()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (gameCamera == null) gameCamera = Camera.main;
        
        DestroyAllProjectilesInArena();
        arenaObstacleRandomizer.RandomizeObstacles();
        
        _hitpoints = maximumHitpoints;
        _gunCooldown = 0f;
        transform.position = spawnPoint.position;
        rb.linearVelocity = Vector3.zero;
    }

    private void DestroyAllProjectilesInArena()
    {
        if (projectileContainer == null)
        {
            return;
        }
        for (var i = projectileContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(projectileContainer.GetChild(i).gameObject);
        }
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(transform.localPosition.x);
        sensor.AddObservation(transform.localPosition.y);
        sensor.AddObservation(rb.linearVelocity.x / movementSpeed);
        sensor.AddObservation(rb.linearVelocity.y / movementSpeed);
        sensor.AddObservation(aimPivot != null ? aimPivot.localEulerAngles.z / 180f - 1f : 0f);
        sensor.AddObservation( (float) _hitpoints / maximumHitpoints);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        if (stepPenalty > 0f)
        {
            AddReward(-stepPenalty);
        }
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
        if (gameCamera != null && aimPivot != null)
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

    private void ApplyActions(ActionBuffers actions)
    {
        float moveX = Mathf.Clamp(actions.ContinuousActions[0], -1f, 1f);
        float moveY = Mathf.Clamp(actions.ContinuousActions[1], -1f, 1f);
        float aimNormalized = Mathf.Clamp(actions.ContinuousActions[2], -1f, 1f);
        bool gunWasFired = actions.DiscreteActions[0] == 1;

        /* MOVE CHARACTER */
        Vector2 movementVector = new Vector2(moveX, moveY);
        if (movementVector.sqrMagnitude > 1f)
        {
            movementVector.Normalize();
        }

        rb.linearVelocity = movementVector * movementSpeed;

        /* TURN MUZZLE */
        if (aimPivot != null)
        {
            float aimAngle = aimNormalized * 180f;
            aimPivot.rotation = Quaternion.Euler(0f, 0f, aimAngle);
        }

        /* FIRE PROJECTILE */
        /*
        if (gunWasFired && _gunCooldown <= 0f && projectilePrefab != null && muzzle != null)
        {
            _gunCooldown = shootCooldown;
            GameObject bullet = Instantiate(projectilePrefab, muzzle.position, Quaternion.identity, projectileContainer);
            Vector2 fireDirection = aimPivot != null ? aimPivot.right : Vector2.right;

            RicochetProjectile projectile = bullet.GetComponent<RicochetProjectile>();
            if (projectile != null)
            {
                projectile.Fire(fireDirection, this);
            }
        }
        */
        if (gunWasFired && _gunCooldown <= 0f && muzzle != null)
        {
            _gunCooldown = shootCooldown;
            Vector2 fireDirection = aimPivot != null ? aimPivot.right : Vector2.right;

            if (weaponMode == WeaponMode.HitscanLaser)
            {
                if (laserBeam != null)
                {
                    laserBeam.FireLaser(muzzle.position, fireDirection, this);
                }
            }
            else if (projectilePrefab != null)
            {
                GameObject bullet = Instantiate(projectilePrefab, muzzle.position, Quaternion.identity, projectileContainer);
                RicochetProjectile projectile = bullet.GetComponent<RicochetProjectile>();
                if (projectile != null)
                {
                    projectile.Fire(fireDirection, this);
                }
            }
        }
    }

    public void RegisterHit(GunfightAgent assailant)
    {
        _hitpoints--;
        if (assailant != null && assailant != this)
        {
            assailant.AddReward(1f);
        }
        AddReward(-1f);

        if (_hitpoints <= 0f)
        {
            EndEpisode();
            if (opponent != null)
            {
                opponent.EndEpisode();
            }
        }
    }
}
