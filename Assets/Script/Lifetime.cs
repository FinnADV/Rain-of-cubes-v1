using System.Collections;
using UnityEngine;

public class Lifetime : MonoBehaviour
{
    [SerializeField] private float _minLifetime = 2f;
    [SerializeField] private float _maxLifetime = 5f;

    public void ActivateLifetime()
    {
        StartCoroutine(DeactivateRoutine());
    }

    private IEnumerator DeactivateRoutine()
    {  
        float randomTimeLife = Random.Range(_minLifetime, _maxLifetime);

        yield return new WaitForSeconds(randomTimeLife);

        gameObject.SetActive(false);
    }
}