using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class HitscanLaser : MonoBehaviour
{
    [SerializeField] private float maxRange = 25f;
    [SerializeField] private float beamDuration = 0.1f;
    [SerializeField] private float skinOffset = 0.02f;
    [SerializeField] private LayerMask hitMask;

    private LineRenderer _lineRenderer;
    private Coroutine _hideRoutine;

    private void Awake()
    {
        _lineRenderer = GetComponent<LineRenderer>();
        _lineRenderer.enabled = false;
        _lineRenderer.useWorldSpace = true;
    }

    public void FireLaser(Vector2 origin, Vector2 direction, GunfightAgent attacker)
    {
        if (direction.sqrMagnitude < 0.0001f)
        {
            direction = Vector2.right;
        }

        direction.Normalize();

        List<Vector3> points = new List<Vector3> { origin };
        Vector2 currentOrigin = origin;
        Vector2 currentDir = direction;
        int bouncesRemaining = 1;

        while (true)
        {
            RaycastHit2D hit = Physics2D.Raycast(currentOrigin, currentDir, maxRange, hitMask);

            if (hit.collider == null)
            {
                points.Add(currentOrigin + currentDir * maxRange);
                break;
            }

            points.Add(hit.point);

            GunfightAgent recipient = hit.collider.GetComponentInParent<GunfightAgent>();
            if (recipient != null)
            {
                if (recipient != attacker)
                {
                    recipient.RegisterHit(attacker, false);
                }
                break;
            }

            bool isWall = hit.collider.CompareTag("Wall") ||
                          hit.collider.gameObject.layer == LayerMask.NameToLayer("ArenaWall");

            if (isWall && bouncesRemaining > 0)
            {
                bouncesRemaining--;
                currentOrigin = hit.point + hit.normal * skinOffset;
                currentDir = Vector2.Reflect(currentDir, hit.normal).normalized;
                continue;
            }

            break;
        }

        ShowBeam(points);
    }

    private void ShowBeam(List<Vector3> points)
    {
        _lineRenderer.positionCount = points.Count;
        _lineRenderer.SetPositions(points.ToArray());
        _lineRenderer.enabled = true;

        if (_hideRoutine != null)
        {
            StopCoroutine(_hideRoutine);
        }

        _hideRoutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(beamDuration);
        _lineRenderer.enabled = false;
        _hideRoutine = null;
    }

    public void ClearBeam()
    {
        if (_hideRoutine != null)
        {
            StopCoroutine(_hideRoutine);
            _hideRoutine = null;
        }

        if (_lineRenderer != null)
        {
            _lineRenderer.enabled = false;
            _lineRenderer.positionCount = 0;
        }
    }
}
