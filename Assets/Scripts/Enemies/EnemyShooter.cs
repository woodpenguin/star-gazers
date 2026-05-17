using UnityEngine;

public class EnemyShooter : MonoBehaviour
{

    public GameObject bulletPrefab;
    public Transform firePoint;

    public float shootInterval = 2f;

    private float timer;

    private Transform player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (player == null) return;

        timer += Time.deltaTime;

        if (timer >= shootInterval)
        {
            timer = 0f;
            Shoot();
        }

    }

    void Shoot()
    {
        Vector3 dir = (player.position - firePoint.position).normalized;

        Quaternion rotation = Quaternion.LookRotation(dir);

        Instantiate(
            bulletPrefab,
            firePoint.position,
            rotation
        );

        Debug.Log("Enemy Fired!");
    }
}
