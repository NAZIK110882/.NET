using UnityEngine;
using System.Collections.Generic;

public class JokerSpawner : MonoBehaviour
{
    public GameObject healCard;
    public GameObject extraCard;
    public GameObject peekCard;
    public Transform[] spawnPoints;

    void Start()
    {
        

        SpawnLootCards();
    }

    public void SpawnLootCards()
    {
        List<Transform> points = new List<Transform>(spawnPoints);

        Place(healCard, points);
        Place(extraCard, points);
        Place(peekCard, points);
    }

    private void Place(GameObject obj, List<Transform> points)
    {
       

        if (points.Count > 0)
        {
            int idx = Random.Range(0, points.Count);
            Transform target = points[idx];
            obj.transform.position = target.position;
            obj.transform.rotation = target.rotation;
            obj.SetActive(true);
            if (obj.TryGetComponent(out MeshRenderer mr)) mr.enabled = true;
            points.RemoveAt(idx);
        }
    }
}