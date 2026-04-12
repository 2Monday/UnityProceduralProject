using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class FurnitureOption
{
    public GameObject prefab;
    [Range(0f, 1f)] public float spawnChance = 0.5f;
}

public class RoomFurnitureSpawner : MonoBehaviour
{
    public Transform[] spawnPoints;
    public FurnitureOption[] furnitureOptions;

    public void SpawnFurniture()
    {
        foreach (Transform point in spawnPoints)
        {
            // 70% chance to skip this point
            if (Random.value > 0.8f) continue;

            FurnitureOption option = furnitureOptions[Random.Range(0, furnitureOptions.Length)];

            if (Random.value > option.spawnChance) continue;

            Instantiate(option.prefab, point.position, point.rotation, transform);
        }
    }
}
