using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Tutoreal : MonoBehaviour
{

    public static int TutorealNum = -1;

    [SerializeField]
    [TextArea(3, 10)]
    private List<string> TutorealTexts;

    [SerializeField]
    private Text TutorealText;

    private bool next;

    public static List<float> TutorealCount = new List<float>();

    [SerializeField]
    private GameObject[] TutorealButton;
    [SerializeField]
    private Image[] imageColor;
    [SerializeField]
    private Text[] ButtonName;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            TutorealCount.Add(0f);
        }
        GameManager.Tutoreal = true;
        StartCoroutine(TutorealEvent());
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Push(InputAction.CallbackContext context)
    {
        next = true;
    }
    private IEnumerator TutorealEvent()
    {

        TutorealText.text = TutorealTexts[0];
        while (!next)
        {
            yield return null;
        }
        TutorealText.text = TutorealTexts[1];
        while (!next)
        {
            yield return null;
        }
        TutorealNum++; //0
        TutorealText.text = TutorealTexts[2];
        while (TutorealCount[0] < 3) //ˆÚ“®‚·‚é
        {
            yield return null;
        }
        TutorealNum++; //1
        TutorealText.text = TutorealTexts[3]; //ƒ_ƒbƒVƒ…‚·‚é
        while (TutorealCount[1] < 3)
        {
            yield return null;
        }
        TutorealNum++; //2

        ButtonName[0].text = "RB";
        TutorealButton[0].SetActive(true);

        TutorealText.text = TutorealTexts[4]; //Šp‚ðL‚Î‚·
        while (TutorealCount[2] < 3)
        {
            yield return null;
        }
        imageColor[0].color = Color.white;
        imageColor[1].color = Color.white;
        TutorealButton[0].SetActive(false);
        TutorealNum++; //3
        ButtonName[1].text = "X";
        TutorealButton[1].SetActive(true);
        TutorealText.text = TutorealTexts[5]; //ŽO‰ñ‰ñ‚é
        while (TutorealCount[3] < 3)
        {
            yield return null;
        }
        imageColor[0].color = Color.white;
        imageColor[1].color = Color.white;
        TutorealNum++;//4
        TutorealButton[0].SetActive(true);
        TutorealText.text = TutorealTexts[6];
        while (TutorealCount[4] < 1) //“G‚ð“|‚·
        {
            yield return null;
        }
        imageColor[0].color = Color.white;
        imageColor[1].color = Color.white;
        TutorealNum++; //5
        TutorealButton[0].SetActive(false);
        TutorealText.text = TutorealTexts[7];
        while (TutorealCount[5] < 1) //ŽO‰ñ‘f‘‚­‰ñ“]‚³‚¹‚é
        {
            yield return null;
        }
        imageColor[0].color = Color.white;
        imageColor[1].color = Color.white;
        TutorealButton[1].SetActive(false);
        TutorealNum++; //6
        ButtonName[0].text = "LB";
        TutorealButton[0].SetActive(true);
        TutorealText.text = TutorealTexts[8];
        while (TutorealCount[6] < 2) //ƒƒbƒNƒIƒ“ó‘Ô‚ÅUŒ‚
        {
            yield return null;
        }
        imageColor[0].color = Color.white;
        imageColor[1].color = Color.white;
        TutorealNum++; //7
        ButtonName[0].text = "LT";
        TutorealButton[1].SetActive(true);
        TutorealText.text = TutorealTexts[9];
        while (TutorealCount[7] < 1) //‰¡Œü‚«‚ÅUŒ‚
        {
            yield return null;
        }
        TutorealButton[0].SetActive(false);
        imageColor[0].color = Color.white;
        imageColor[1].color = Color.white;
        TutorealNum++; //8
        TutorealButton[1].SetActive(true);
        ButtonName[1].text = "Y";
        TutorealText.text = TutorealTexts[10];
        while (TutorealCount[8] < 1) //ƒr[ƒ€‚ðŒ‚‚Â‚Ü‚Å
        {
            yield return null;
        }
        imageColor[0].color = Color.white;
        imageColor[1].color = Color.white;
        TutorealNum++; //9
        ButtonName[1].text = "A";
        TutorealText.text = TutorealTexts[11];
        yield return null; while
            (TutorealCount[9] < 1) //–Ú“I’n‚É’…‚­‚Ü‚Å
        {
            yield return null;
        }
        imageColor[0].color = Color.white;
        imageColor[1].color = Color.white;

        TutorealButton[0].SetActive(false);
        TutorealButton[1].SetActive(false);
        TutorealNum++;
        TutorealText.text = TutorealTexts[12];
        yield return new WaitForSeconds(2f);
        GameManager.Tutoreal = false;
        SceneManager.LoadScene("PlayScene");

    }
    public void PushX(InputAction.CallbackContext context)
    {
        if (TutorealNum >= 3 && TutorealNum <= 5 || TutorealNum == 7)
        {
            if (context.started)
                imageColor[1].color = Color.red;
            if (context.canceled)
            {
                imageColor[1].color = Color.white;
            }
        }
    }
    public void PushY(InputAction.CallbackContext context)
    {
        if (TutorealNum == 8)
        {
            if (context.started)
                imageColor[1].color = Color.red;
            if (context.canceled)
            {
                imageColor[1].color = Color.white;
            }
        }
    }
    public void PushA(InputAction.CallbackContext context)
    {
        if (TutorealNum == 9)
        {
            if (context.started)
                imageColor[1].color = Color.red;
            if (context.canceled)
            {
                imageColor[1].color = Color.white;
            }
        }
    }
    public void PushRB(InputAction.CallbackContext context)
    {
      
        if (context.started)
            if (TutorealNum == 5 || TutorealNum == 2 || TutorealNum == 4)
            {
                imageColor[0].color = Color.red;
            }
        if (context.canceled)
        {
            imageColor[0].color = Color.white;
        }
    }
    public void PushLB(InputAction.CallbackContext context)
    {
        if ( TutorealNum == 6)
        {
            if (context.started)
                imageColor[0].color = Color.red;
            if (context.canceled)
            {
                imageColor[0].color = Color.white;
            }
        }
    }
    public void PushLT(InputAction.CallbackContext context)
    {
        if (TutorealNum == 7)
        {
            if (context.started)
                imageColor[0].color = Color.red;
            if (context.canceled)
            {
                imageColor[0].color = Color.white;
            }
        }
    }
}
