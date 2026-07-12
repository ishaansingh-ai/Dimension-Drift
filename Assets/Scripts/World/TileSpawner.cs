using System.Collections.Generic;
using UnityEngine;

public class TileSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] tilePrefabs;
    [SerializeField] private int startingTiles = 5;
    [SerializeField] private float tileLength = 30f;
    [SerializeField] private Transform player;
    [SerializeField] private int maxTilesOnScreen = 5;


    private float nextSpawnZ = 0f;
    private readonly List<GameObject> spawnedTiles = new();

    private void Start()
    {
        for (int i = 0; i < startingTiles; i++)
        {
            SpawnTile();
        }
    }
    
    private void Update()
    {
        if (player.position.z >
            nextSpawnZ - (maxTilesOnScreen * tileLength))
        {
            SpawnTile();

            if (spawnedTiles.Count > maxTilesOnScreen)
            {
                DeleteOldestTile();
            }
        }
    }

    private void SpawnTile()
    {
        int randomIndex =
            Random.Range(0, tilePrefabs.Length);

        GameObject tile = Instantiate(
            tilePrefabs[randomIndex],
            new Vector3(-34.61f, -3.26f, nextSpawnZ - 10.44f),
            Quaternion.identity);

        spawnedTiles.Add(tile);

        nextSpawnZ += tileLength;
    }
    
    private void DeleteOldestTile()
    {
        Destroy(spawnedTiles[0]);
        spawnedTiles.RemoveAt(0);
    }
}