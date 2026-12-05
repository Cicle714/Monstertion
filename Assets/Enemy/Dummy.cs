using UnityEngine;

public class NewMonoBehaviourScript : EnemyStatus
{
    PlayerController player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        rb = GetComponent<Rigidbody>();
        mat = GetComponent<Renderer>().material;
        player = FindObjectOfType<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        EnemyDeath();
        FallEnemy();
    }
}
