using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ObstacleMover : MonoBehaviour
{
    [SerializeField] float obstacleSpeed = 10;
    [SerializeField] float posLimit = -10;
    [SerializeField] float startPos = 10;
    [SerializeField] float distanceYAxis = 3f;

    ObstacleHandler oh;
    
    List<GameObject> obstacles = new List<GameObject>();

    private void Awake()
    {
        oh = GetComponentInParent<ObstacleHandler>(true);
        GetChildren(transform, obstacles);
    }

    private void Start()
    {
        StartMovingObstacles();
    }

    private void Update()
    {
        RestartPos();
    }

    private void RestartPos()
    {
        foreach (GameObject obstacle in obstacles)
        {
            Vector3 pos = obstacle.transform.position;
            if (pos.x <= posLimit)
            {
                obstacle.transform.position = new Vector3(startPos, pos.y);
                RandomizePos(obstacle);
            }
        }
    }

    void RandomizePos(GameObject obs)
    {
        float randomNum = (UnityEngine.Random.value - 0.5f) * distanceYAxis * 2;
        obs.transform.position = new Vector3(obs.transform.position.x, randomNum + transform.position.y);
    }

    void GetChildren(Transform t, List<GameObject> list)
    {
        foreach (Transform children in t)
        {
            children.TryGetComponent<Rigidbody2D>(out Rigidbody2D component);
            if (component != null)  list.Add(component.gameObject);
        }
    }

    void StartMovingObstacles()
    {
        startPos = obstacles[obstacles.Count - 1].transform.position.x;
        foreach (GameObject obstacle in  obstacles)
        {
            obstacle.GetComponent<Rigidbody2D>().velocity = Vector2.left * obstacleSpeed;
            RandomizePos(obstacle);
        }
    }


}
