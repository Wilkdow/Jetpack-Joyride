using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ObstacleMover : MonoBehaviour
{
    [SerializeField] float obstacleSpeed = 10;
    [SerializeField] float posLimit = -10;
    [SerializeField] float distanceYAxis = 3f;

    float divider;
    Transform startPos;
    
    ObstacleHandler oh;
    
    GameObject[] obstacles;

    private void Awake()
    {
        oh = GetComponentInParent<ObstacleHandler>(true);
        obstacles = GetChildren(transform);
    }

    private void Start()
    {
        StartMovingObstacles();
    }

    private void Update()
    {
        RestartsPos(obstacles);
    }

    void RestartsPos(GameObject[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            Vector2 pos = array[i].transform.position;
            if (pos.x <= posLimit)
            {
                float posRest = GetPosRestart(array, array[i]);
                array[i].transform.position = new Vector3(posRest, pos.y);
                RandomizePos(array[i]);
            }
        }
    }
    
    float GetPosRestart(GameObject[] array, GameObject obj)
    {
        float pos = startPos.position.x;
        startPos = obj.transform;
        return pos + divider;

    }

    void RandomizePos(GameObject obs)
    {
        float randomNum = (UnityEngine.Random.value - 0.5f) * distanceYAxis * 2;
        obs.transform.position = new Vector3(obs.transform.position.x, randomNum + transform.position.y);
    }

    GameObject[] GetChildren(Transform t)
    {
        GameObject[] array = new GameObject[t.childCount];
        int i = 0;
        foreach (Transform children in t)
        {
            children.TryGetComponent<Rigidbody2D>(out Rigidbody2D component);
            if (component != null)
            {
                array[i] = component.gameObject; ++i;
            }
        }
        return array[0..i];
    }

    void StartMovingObstacles()
    {
        startPos = obstacles[obstacles.Length - 1].transform;
        divider = (obstacles[obstacles.Length - 1].transform.position.x - obstacles[0].transform.position.x) / (obstacles.Length - 1);
        foreach (GameObject obstacle in  obstacles)
        {
            obstacle.GetComponent<Rigidbody2D>().velocity = Vector2.left * obstacleSpeed;
            RandomizePos(obstacle);
        }
    }


}
