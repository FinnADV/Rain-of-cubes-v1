using UnityEngine;
using System.Collections.Generic;

public class PoolCube : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;

    [SerializeField] private int _poolCount = 20;

    private List<GameObject> _inactiveCubes;

    private void Awake()
    {      
        _inactiveCubes = new List<GameObject>();

        for (int i = 0; i < _poolCount; i++)
        {
            GameObject clon = Instantiate(_prefab);

            clon.SetActive(false);

            _inactiveCubes.Add(clon);
        }
    }

    public GameObject GetFreeCube()
    {
        foreach (var cube in _inactiveCubes)
        {
            if (cube.activeInHierarchy == false)
            {
                return cube;
            }
        }

        return null;
    }
}