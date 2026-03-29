using UnityEngine;

public class Spawn : MonoBehaviour
{
    [SerializeField] private PoolCube _pool;
    [SerializeField] private float _delay = 0f;
    [SerializeField] private float _frequency = 0.5f;
    [SerializeField] private float _radiusSpawn = 3f;

    private void Awake()
    {
        InvokeRepeating(nameof(SpawnCube), _delay, _frequency);
    }

    private void SpawnCube()
    {
        GameObject cube = _pool.GetFreeCube();

        if (cube != null)
        {
            float randomX = Random.Range(-_radiusSpawn, _radiusSpawn);
            float randomZ = Random.Range(-_radiusSpawn, _radiusSpawn);

            Vector3 randomOffset = new Vector3(randomX, 0, randomZ);

            cube.transform.position = transform.position + randomOffset;

            cube.SetActive(true);
        }
    }
}