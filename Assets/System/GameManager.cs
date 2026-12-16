using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    PlayerController player;
    public static bool GameOver = false;

    public static bool Tutoreal = false;

    [SerializeField]
    private GameObject GameOverObject;

    private bool Retry;

    public static float CoolDown;


    void Start()
    {
        player = FindObjectOfType<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(!GameOver && CoolDown > 0)
        {
            CoolDown -= Time.deltaTime;
        }
        if (PlayerStatus.HP <= 0 || player.transform.position.y < -30f)
        {
            if (!GameOver)
            {
                CoolDown = 1;
                player.gameObject.GetComponent<PlayerController>().enabled = false;
                player.gameObject.GetComponent<PlayerSkill>().enabled = false;
                GameOver = true;
                StartCoroutine(OnGameOver());
            }
        }if((PlayerStatus.HP > 0 && player.transform.position.y > -30f) && GameOver)
        {
            player.gameObject.GetComponent<PlayerController>().enabled = true;
            player.gameObject.GetComponent<PlayerSkill>().enabled = true;
            GameOver = false;
            GameOverObject.SetActive(false);
        }

        PlayerSystem.TimeFullnessDecrease();
    }

    IEnumerator OnGameOver()
    {
        GameOverObject.SetActive(true);
        while (!Retry)
        {
            yield return null;
        }

        Retry = false;
        GameOverObject.SetActive(false);
        PlayerRestart();
        yield return null;
    }

    private void PlayerRestart()
    {
        player.gameObject.GetComponent<PlayerController>().enabled = true;
        player.gameObject.GetComponent<PlayerSkill>().enabled = true;
        PlayerStatus.HP = PlayerStatus.FinalMaxHP;
        PlayerStatus.SP = PlayerStatus.FinalMaxSP;
        PlayerStatus.Fullness = PlayerStatus.FullnessMax;
        player.transform.position = PlayerStatus.RespawnPos;
        GameOver = false;
    }
    public void OnRetry(InputAction.CallbackContext context)
    {
        if (context.started && GameOver)
        {
            Retry = true;
        }
            

    }

}
