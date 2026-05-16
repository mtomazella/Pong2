using System;
using System.Collections;
using UnityEngine;

public class SelfDestruct : MonoBehaviour
{
    [SerializeField]
    private float delay;

    private IEnumerator SelfDestructCoroutine()
    {
        yield return new WaitForSeconds(delay);

        GameObject.Destroy(gameObject);
    }

    void Start()
    {
        StartCoroutine(SelfDestructCoroutine());
    }
}
