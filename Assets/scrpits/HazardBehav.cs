using UnityEngine;

public class HazardBehav : MonoBehaviour
{
    public enum MoveMode
    {
        ResetToStart,
        PingPong
    }
    
    public MoveMode moveMode;
    public float speed;
    
    public BoxCollider Spawn;   // HZ_CollA
    public BoxCollider Target;  // HZ_CollB

    private Vector3 targetPosition;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
            RespawnInZone();
        
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other == Target)
        {
            if (moveMode == MoveMode.ResetToStart)
            {
                RespawnInZone();
            }
            else if (moveMode == MoveMode.PingPong)
            {
                if (other.name == "HZ_CollB")
                {
                    SetNewTarget(Spawn);
                }
            }
            
        }
        if (moveMode == MoveMode.PingPong && other.name == "HZ_CollA")
        {
            SetNewTarget(Target);
        }
    }

    void RespawnInZone()
    {
        Bounds spawnBounds = Spawn.bounds;
        float randomY = Random.Range(spawnBounds.min.y, spawnBounds.max.y);
        float randomZ = Random.Range(spawnBounds.min.z, spawnBounds.max.z);
        
        transform.position = new Vector3(0, randomY, randomZ);
        
        Bounds targetBounds = Target.bounds;
        float targetY = Random.Range(targetBounds.min.y, targetBounds.max.y);
        float targetZ = Random.Range(targetBounds.min.z, targetBounds.max.z);
        
        targetPosition = new Vector3(0, targetY, targetZ);
    }

    
    void SetNewTarget(BoxCollider targetZone)
    {
        Bounds bounds = targetZone.bounds;
        float randomY = Random.Range(bounds.min.y, bounds.max.y);
        float randomZ = Random.Range(bounds.min.z, bounds.max.z);

        targetPosition = new Vector3(0, randomY, randomZ);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        
        Vector3 currentPos = transform.position;
        currentPos.x = 0;
        transform.position = currentPos;
    }
}
