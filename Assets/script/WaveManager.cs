using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public enum SpawnState { Spawning, Waiting, Counting };

public class WaveManager : MonoBehaviour
{
    [Header("UI Reference")]
    public WaveUI waveUI;

    public Wave[] waves;
    public int nextWave = 0;

    [Header("Settings")]
    public Transform[] spawnPoints;
    public float timeBetweenWaves = 5f;
    private float waveCountdown;

    private SpawnState state = SpawnState.Counting;
    private float searchCountdown = 1f;

    void Start()
    {
        waveCountdown = timeBetweenWaves;
    }

    void Update()
    {
        if (state == SpawnState.Waiting)
        {
            // Check if enemies are still alive
            if (!EnemyIsAlive())
            {
                WaveCompleted();
            }
            else
            {
                return;
            }
        }

        if (waveCountdown <= 0)
        {
            if (state != SpawnState.Spawning)
            {
                StartCoroutine(SpawnWave(waves[nextWave]));
            }
        }
        else
        {
            waveCountdown -= Time.deltaTime;
        }
    }

    void WaveCompleted()
    {
        Debug.Log("Wave Completed!");
        state = SpawnState.Counting;
        waveCountdown = timeBetweenWaves;

        if (nextWave + 1 > waves.Length - 1)
        {
            nextWave = 0; // Loop back to wave 1, or you could trigger a "Win" state
            Debug.Log("All waves complete! Looping...");
        }
        else
        {
            nextWave++;
        }
    }

    bool EnemyIsAlive()
    {
        searchCountdown -= Time.deltaTime;
        if (searchCountdown <= 0f)
        {
            searchCountdown = 1f;
            // Only search for enemies every 1 second to save performance
            return GameObject.FindGameObjectWithTag("Enemy") != null;
        }
        return true;
    }

    IEnumerator SpawnWave(Wave _wave)
    {
        if (waveUI != null) waveUI.ShowWaveAlert(_wave.waveName);

        Debug.Log("Spawning Wave: " + _wave.waveName);
        state = SpawnState.Spawning;

        for (int i = 0; i < _wave.count; i++)
        {
            SpawnEnemy(_wave.enemyPrefabs[Random.Range(0, _wave.enemyPrefabs.Length)]);
            yield return new WaitForSeconds(1f / _wave.rate);
        }

        state = SpawnState.Waiting;
        yield break;
    }

    void SpawnEnemy(GameObject _enemy)
    {
        if (spawnPoints.Length == 0)
        {
            Debug.LogError("No spawn points referenced!");
            return;
        }

        Transform _sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Instantiate(_enemy, _sp.position, _sp.rotation);
    }
}