using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorMovement : MonoBehaviour
{
    [SerializeField] float floorSpeed = 100;
    [SerializeField] float limit;

    List<GameObject> floorsgmobjs = new List<GameObject>();

    private void Start()
    {
        foreach (Transform t in transform)
        {
            if (t.gameObject.TryGetComponent(out SpriteRenderer a))
            {
                Debug.Log(t.name);
                floorsgmobjs.Add(t.gameObject);
            }
        }
    }

    private void Update()
    {
        for (int i = 0; i < floorsgmobjs.Count; i++)
        {
            MoveFloor(floorsgmobjs[i].transform, floorsgmobjs.Count);
        }
    }

    private void MoveFloor(Transform t, int listSize)
    {
        t.Translate(Vector2.left * floorSpeed * Time.deltaTime);

        if (t.position.x <= limit)
        {
            t.position = new Vector3(-limit * (listSize - 1), t.position.y);
        }
    }
}
