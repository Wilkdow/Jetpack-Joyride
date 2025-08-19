using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleHandler : MonoBehaviour
{

    List<GameObject> obstacles = new List<GameObject>();

    private void Awake()
    {
        GetChildren(transform, obstacles);
    }

    private void OnEnable()
    {
        ActivateObstacleGroup(obstacles);
    }

    void GetChildren(Transform t, List<GameObject> list)
    {
        foreach (Transform children in t)
        {
            list.Add(children.gameObject);
        }
    }

    public void ActivateObstacleGroup(List<GameObject> list)
    {
        int randomNum = Convert.ToInt32(UnityEngine.Random.value * (list.Count - 1));
        for (int j = 0; j < list.Count; j++)
        {
            if (j != randomNum) list[j].SetActive(false);
            else list[j].SetActive(true);
        }
    }

    void ActivateObstacleGroup(List<GameObject> list, int i)
    {
        for (int j = 0; j < list.Count; j++)
        {
            if (j != i) list[j].SetActive(false);
            else list[j].SetActive(true);
        }
    }
}
