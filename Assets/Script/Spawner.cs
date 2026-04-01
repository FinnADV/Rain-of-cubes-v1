using System.Collections;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    [SerializeField] private PoolCube _pool;
    [SerializeField] private float _frequency = 0.5f;
    [SerializeField] private float _radiusSpawn = 3f;

    private bool _isWork = true;

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (_isWork)
        {
            SpawnCube();

            var wait = new WaitForSeconds(_frequency);

            yield return wait;
        }
    }

    private void SpawnCube()
    {
        Cube cube = _pool.GetFreeCube();

        if (cube != null)
        {
            float randomX = Random.Range(-_radiusSpawn, _radiusSpawn);
            float randomZ = Random.Range(-_radiusSpawn, _radiusSpawn);

            Vector3 randomOffset = new Vector3(randomX, 0, randomZ);

            cube.transform.position = transform.position + randomOffset;

            cube.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Спавнер не смог получить куб из пула!");
        }
    }
}