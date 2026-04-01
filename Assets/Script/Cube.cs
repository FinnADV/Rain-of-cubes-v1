using UnityEngine;

[RequireComponent(typeof(ColorChanger), typeof(Lifetime))]
public class Cube : MonoBehaviour
{
    private ColorChanger _colorChanger;
    private Lifetime _lifetime;

    private bool _isTouched = false;

    private void Awake()
    {
        _colorChanger = GetComponent<ColorChanger>();

        _lifetime = GetComponent<Lifetime>();
    }

    private void OnEnable()
    {
        _isTouched = false;

        _colorChanger.ResetColor();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_isTouched == true)
        {
            return;
        }

        if (collision.gameObject.TryGetComponent<Platform>(out _))
        {
            _isTouched = true;

            _colorChanger.SetRandomColor();

            _lifetime.ActivateLifetime();
        }
    }


}