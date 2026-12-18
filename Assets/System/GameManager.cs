using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{

    [SerializeField]
    private List<GameObject> Cameras;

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
                PlayerStatus.rb.linearVelocity = Vector2.zero;
                CoolDown = 1;
                PlayerLock();
                GameOver = true;
                StartCoroutine(OnGameOver());
            }
        }if((PlayerStatus.HP > 0 && player.transform.position.y > -30f) && GameOver)
        {
            PlayerUnLock();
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
        PlayerStatus.rb.linearVelocity = Vector2.zero;
        PlayerUnLock();
        PlayerStatus.HP = PlayerStatus.FinalMaxHP;
        PlayerStatus.SP = PlayerStatus.FinalMaxSP;
        if(PlayerStatus.Fullness < PlayerStatus.FullnessMax / 2)
        PlayerStatus.Fullness = PlayerStatus.FullnessMax/2;
        player.transform.position = PlayerStatus.RespawnPos;
        GameOver = false;
    }

    public static void FirstPlayer()
    {
        PlayerStatus.rb.linearVelocity = Vector2.zero;
        PlayerUnLock();
        PlayerStatus.HP = 50;
        PlayerStatus.SP = 50;
        PlayerStatus.GetEXP = 0;
        PlayerStatus.PlayerLevel = 1;
        PlayerStatus.NeedEXP = 5;
        PlayerStatus.Fullness = PlayerStatus.FullnessMax;
        GameOver = false;
    }


    public void OnRetry(InputAction.CallbackContext context)
    {
        if (context.started && GameOver)
        {
            Retry = true;
        }
            

    }

    public static void PlayerLock()
    {
        PlayerController player = FindObjectOfType<PlayerController>();

        player.gameObject.GetComponent<PlayerController>().enabled = false;
        player.gameObject.GetComponent<PlayerSkill>().enabled = false;


    }
    public static void PlayerUnLock()
    {
        PlayerController player = FindObjectOfType<PlayerController>();

        player.gameObject.GetComponent<PlayerController>().enabled = true;
        player.gameObject.GetComponent<PlayerSkill>().enabled = true;


    }

    public void CameraChangeSub()
    {
        Cameras[1].SetActive(true);
        Cameras[0].SetActive(false);
    } public void CameraChangeMain()
    {
        Cameras[0].SetActive(true);
        Cameras[1].SetActive(false);
    }


}
