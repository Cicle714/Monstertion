using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DummySpawner : MonoBehaviour
{
    PlayerController player;
    public int EnemyNum;
    [SerializeField]
    private int EnemyMaxNum = 10;

    [SerializeField]
    private float EnemySpawnTime = 2;
    private float EnemySpawnCount;

    public bool EnemyGenerating;

    [SerializeField]
    private List<GameObject> EnemyObjects;
    [SerializeField]
    private List<float> SpawProbability;

    public List<GameObject> Enemys = new List<GameObject>();

    [SerializeField]
    private Text DisplayLevel;
    [SerializeField]
    private int SpawLevel;

    void Start()
    {
        player = FindObjectOfType<PlayerController>();

        EnemyNum++;
        GameObject cloneEnemy = Instantiate(EnemyObjects[0], transform.position,transform.rotation);
        cloneEnemy.GetComponentInChildren<EnemyStatus>().SpawParent = gameObject;
        cloneEnemy.transform.parent = transform;
        Enemys.Add(cloneEnemy);
    }

    // Update is called once per frame
    void Update()
    {
        EnemySpawn();
    }


    void EnemySpawn()
    {
            EnemyGenerating = true; 
            if (EnemyMaxNum > EnemyNum)
                EnemySpawnCount += Time.deltaTime;
            else if (EnemySpawnCount != 0)
            {
                EnemySpawnCount = 0;
            }
            if (EnemySpawnCount > EnemySpawnTime)
            {

            EnemySpawnCount -= EnemySpawnTime;

            EnemyNum++;
                GameObject cloneEnemy = Instantiate(EnemyObjects[0], transform.position, transform.rotation);
                cloneEnemy.GetComponentInChildren<EnemyStatus>().SpawParent = gameObject;
                cloneEnemy.transform.parent = transform;
                Enemys.Add(cloneEnemy);

            }
        }
    }



