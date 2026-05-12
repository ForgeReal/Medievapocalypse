using UnityEngine;
using System.Collections;

public class SelfDestroy : MonoBehaviour
{
    [SerializeField] private float destroyDelay = 2f;

    void Start()
    {
        StartCoroutine(DestroyWithDelay());
    }

    IEnumerator DestroyWithDelay()
    {
        yield return new WaitForSeconds(destroyDelay);
        Destroy(gameObject);
    }
}