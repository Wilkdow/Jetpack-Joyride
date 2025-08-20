using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorMovement : MonoBehaviour
{
    [SerializeField] float floorSpeed = 100;
    [SerializeField] float limit;

    GameObject[] floorsgmobjs;

    private void Start()
    {
        floorsgmobjs = GetChildren(transform);
    }

    GameObject[] GetChildren(Transform tran)
    {
        GameObject[] array = new GameObject[tran.childCount];
        int i = 0;
        foreach (Transform t in transform)
        {
            if (t.gameObject.TryGetComponent(out SpriteRenderer a))
            {
                array[i] = t.gameObject;
                i++;
            }
        }
        return array[0..i];
    }

    private void Update()
    {
        for (int i = 0; i < floorsgmobjs.Length; i++)
        {
            MoveFloor(floorsgmobjs[i].transform, floorsgmobjs.Length);
        }
    }

    private void MoveFloor(Transform t, int arraySize)
    {
        t.Translate(Vector2.left * floorSpeed * Time.deltaTime);

        if (t.position.x <= limit)
        {
            t.position = new Vector3(-limit * (arraySize - 1), t.position.y);
        }
    }
}
