using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Helper : MonoBehaviour
{
    GameManager gameManager;
    PlayerController player;
    [SerializeField]
    private float SensingDistance;

    [SerializeField]
    private GameObject ButtonDisplay;

    [SerializeField]
    private GameObject TalkCanvas;

    private bool TalkMode;

    private bool Decision;

    [TextArea(3, 10)]
    [SerializeField]
    private string[] TalkTexts;

    private int TalkNum;

    [SerializeField]
    private Text TalkTextNow;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        player = FindObjectOfType<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(player.transform.position, transform.position) <= SensingDistance && !TalkMode)
        {
            transform.LookAt(new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z));
            ButtonDisplay.SetActive(true);
            if (Decision)
            {
                gameManager.CameraChangeSub();
                TalkCanvas.SetActive(true);
                Decision = false;
                TalkMode = true;
                GameManager.PlayerLock();
            }
        }
        else if(!TalkMode)
        {
            Decision = false;
            ButtonDisplay.SetActive(false);
        }

        if (TalkMode)
        {
            ButtonDisplay.SetActive(false);
            player.transform.LookAt(new Vector3(transform.position.x, player.transform.position.y, transform.position.z));
            TalkTextNow.text = TalkTexts[TalkNum];
            if (Decision)
            {
                Decision = false;
                TalkNum++;
                if(TalkTexts.Length == TalkNum)
                {
                    gameManager.CameraChangeMain();
                    TalkMode=false;
                    TalkNum = 0; 
                    TalkCanvas.SetActive(false);
                    GameManager.PlayerUnLock();
                }
            }
        }


    }

    public void OnDecision(InputAction.CallbackContext context)
    {
        if(context.started)
        {
            Decision = true;
        }
    }


}
