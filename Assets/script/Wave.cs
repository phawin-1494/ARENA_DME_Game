using UnityEngine;

[System.Serializable]
public class Wave 
{
    public string waveName;
    public GameObject[] enemyPrefabs; // Different types of enemies for this wave
    public int count;                 // Total enemies to spawn
    public float rate;
}
