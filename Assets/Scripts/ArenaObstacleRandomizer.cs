using System.Collections.Generic;
using UnityEngine;

public class ArenaObstacleRandomizer : MonoBehaviour
{
    [System.Serializable]
    public class MovableObstacle
    {
        public Transform obstacleTransform;
        public Vector2 localMinOffset = new Vector2(-2f, -2f);
        public Vector2 localMaxOffset = new Vector2(2f, 2f);
        public bool randomizeRotation = false;
        public float minClearance = 1.2f;
    }

    [SerializeField] private List<MovableObstacle> obstacles = new List<MovableObstacle>();
    [SerializeField] private List<Transform> protectedSpawnAnchors = new List<Transform>();
    [SerializeField] private LayerMask clearanceMask;

    public void RandomizeObstacles()
    {
        Vector3 rootPos = transform.position;

        foreach (var item in obstacles)
        {
            if (item.obstacleTransform == null) continue;

            for (int attempt = 0; attempt < 20; attempt++)
            {
                float rx = Random.Range(item.localMinOffset.x, item.localMaxOffset.x);
                float ry = Random.Range(item.localMinOffset.y, item.localMaxOffset.y);
                Vector3 worldPos = rootPos + new Vector3(rx, ry, 0f);

                bool nearSpawn = false;
                foreach (var anchor in protectedSpawnAnchors)
                {
                    if (anchor != null && Vector2.Distance(worldPos, anchor.position) < item.minClearance)
                    {
                        nearSpawn = true;
                        break;
                    }
                }

                if (nearSpawn) continue;

                Collider2D overlap = Physics2D.OverlapCircle(worldPos, item.minClearance * 0.5f, clearanceMask);
                if (overlap != null && overlap.transform != item.obstacleTransform &&
                    !overlap.transform.IsChildOf(item.obstacleTransform))
                {
                    continue;
                }

                item.obstacleTransform.position = worldPos;
                if (item.randomizeRotation)
                {
                    item.obstacleTransform.rotation = Quaternion.Euler(0f, 0f, Random.Range(-180f, 180f));
                }
                break;
            }
        }
    }
}
