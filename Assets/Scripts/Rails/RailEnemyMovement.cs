using UnityEngine;

public class RailEnemyMovement : MonoBehaviour
{
    public enum MoveType
    {
        Stationary,
        Strafe,
        Bob,
        DiveAtPlayer
    }

    [Header("Movement")]
    public MoveType moveType = MoveType.Strafe;
    public float moveSpeed = 3f;
    public float moveRange = 3f;

    [Header("Dive")]
    public Transform player;
    public float diveSpeed = 8f;

    private Vector3 startPos;
    private float randomOffset;

    void Start()
    {
        startPos = transform.position;
        randomOffset = Random.Range(0f, 100f);

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }
    }

    void Update()
    {
        switch (moveType)
        {
            case MoveType.Stationary:
                break;

            case MoveType.Strafe:
                Strafe();
                break;

            case MoveType.Bob:
                Bob();
                break;

            case MoveType.DiveAtPlayer:
                DiveAtPlayer();
                break;
        }
    }

    void Strafe()
    {
        float x = Mathf.Sin(Time.time * moveSpeed + randomOffset) * moveRange;
        transform.position = startPos + transform.right * x;
    }

    void Bob()
    {
        float y = Mathf.Sin(Time.time * moveSpeed + randomOffset) * moveRange;
        transform.position = startPos + Vector3.up * y;
    }

    void DiveAtPlayer()
    {
        if (player == null) return;

        Vector3 dir = (player.position - transform.position).normalized;
        transform.position += dir * diveSpeed * Time.deltaTime;

        transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
    }
}