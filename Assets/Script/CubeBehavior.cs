using System.Collections;
using UnityEngine;

public class CubeBehavior : MonoBehaviour
{
    private bool _isTouched = false;

    private Color _defaultColor;

    [SerializeField] private Renderer _render;

    private void Awake()
    {
        _render = GetComponent<Renderer>();

        _defaultColor =  _render.material.color;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_isTouched) return;
        else
        {
            _isTouched = true;

            _render.material.color = Random.ColorHSV();

            StartCoroutine(DeactivateRoutine());
        }
    }

    private IEnumerator DeactivateRoutine()
    {
        float minLifetime = 2f;
        float maxLifetime = 5f;
        float randomTimeLife = Random.Range(minLifetime, maxLifetime);

        yield return new WaitForSeconds(randomTimeLife);

        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        _isTouched = false;

        _render.material.color = _defaultColor;
    }
}