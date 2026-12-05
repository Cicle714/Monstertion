using UnityEngine;

public class Enemy_02 : EnemyStatus
{
    PlayerController player;
    [SerializeField]
    private float FlyLow;
    [SerializeField]
    private float FlyHigh;
    [SerializeField]
    private GameObject AttackEffect;


    public float resistance = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        mat = GetComponent<Renderer>().material;
        BigEnemy();
        player = FindObjectOfType<PlayerController>();
        transform.position += Vector3.up * Random.Range(FlyLow,FlyHigh);
    }

    // Update is called once per frame
    void Update()
    {

        DespawCheck();
        EnemyDeath();
        FallEnemy();
    }
    private void FixedUpdate()
    {
        EnemyMove(player);
        Vector3 drag = -rb.linearVelocity * resistance;

        rb.AddForce(drag, ForceMode.Acceleration);
    }
    private Rigidbody rb;
    private void OnCollisionStay(Collision other)
    {
        Debug.Log(other.gameObject.name);
        if (other.gameObject.GetComponent<PlayerController>() && PlayerStatus.HitInvincibleCount <= 0)
        {
            Instantiate(AttackEffect, transform.position, Quaternion.identity);
            if (AttackPow - PlayerStatus.FinalDefense >= 1)
            {
                PlayerStatus.HP -= AttackPow - PlayerStatus.FinalDefense;
            }
            else
            {
                PlayerStatus.HP -= 1;
            }
            PlayerStatus.HitInvincibleCount = 3;
        }
    }


}
