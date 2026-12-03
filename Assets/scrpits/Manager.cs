using UnityEngine;

public class Manager : MonoBehaviour
{
    public HazardBehav hazardPrefab;
    public int hazardCount = 8;

    public BoxCollider spawnZone;
    public BoxCollider targetZone;
    
    private HazardBehav[] hazards;
    private float[] spawnTimes;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateHazards();
    }

    void CreateHazards()
    {
        hazards = new HazardBehav[hazardCount];
        spawnTimes = new float[hazardCount];

        for (int i = 0; i < hazards.Length; i++)
        {
            HazardBehav hazard = Instantiate(hazardPrefab);
            
            hazard.Spawn =  spawnZone;
            hazard.Target = targetZone;
            
            hazard.moveMode = (HazardBehav.MoveMode)Random.Range(0, 2);
            
            hazards[i] = hazard;
            spawnTimes[i] = Random.Range(1f, 5f);
        }
    }

    // Update is called once per frame
    void Update()
    {
     
        
    }
}
