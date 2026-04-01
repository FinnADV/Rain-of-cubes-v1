using UnityEngine;
using System.Collections.Generic;

public class PoolCube : MonoBehaviour
{
    [SerializeField] private Cube _prefab;
    [SerializeField] private int _poolCount = 20;

    private List<Cube> _cubes;

    private void Awake()
    {      
        _cubes = new List<Cube>();

        for (int i = 0; i < _poolCount; i++)
        {
            Cube clone = Instantiate(_prefab);

            clone.gameObject.SetActive(false);

            _cubes.Add(clone);
        }
    }

    public Cube GetFreeCube()
    {
        foreach (var cube in _cubes)
        {
            if (cube.gameObject.activeInHierarchy == false)
            {
                return cube;
            }
        }

        Cube newCube = Instantiate(_prefab);

        _cubes.Add(newCube);

        return newCube;
    }
}