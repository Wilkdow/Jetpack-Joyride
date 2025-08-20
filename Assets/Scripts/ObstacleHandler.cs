using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleHandler : MonoBehaviour
{
    GameObject[] obstacles;

    private void Awake()
    {
        obstacles = GetChildren(transform);
    }

    private void OnEnable()
    {
        ActivateObstacleGroup(obstacles);
    }

    GameObject[] GetChildren(Transform t)
    {
        GameObject[] array = new GameObject[t.childCount];
        int i = 0;
        foreach (Transform children in t)
        {
            array[i] = children.gameObject;
            i++;
        }
        return array[0..i];
    }

    public void ActivateObstacleGroup(GameObject[] array)
    {
        int randomNum = Convert.ToInt32(UnityEngine.Random.value * (array.Length - 1));
        for (int j = 0; j < array.Length; j++)
        {
            if (j != randomNum) array[j].SetActive(false);
            else array[j].SetActive(true);
        }
    }

    void ActivateObstacleGroup(GameObject[] array, int i)
    {
        for (int j = 0; j < array.Length; j++)
        {
            if (j != i) array[j].SetActive(false);
            else array[j].SetActive(true);
        }
    }
}
