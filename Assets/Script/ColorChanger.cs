using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ColorChanger : MonoBehaviour
{
    private Color _defaultColor;
    private Renderer _renderer;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();

        _defaultColor = _renderer.material.color;
    }

    public void SetRandomColor()
    {
        _renderer.material.color = Random.ColorHSV();
    }

    public void ResetColor()
    {
        if (_renderer == null)
        {
            _renderer = GetComponent<Renderer>();

            _defaultColor = _renderer.material.color;
        }
        _renderer.material.color = _defaultColor;
    }
}