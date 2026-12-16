using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i = 0;i < 10; i++)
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
    private IEnumerator TutorealEvent(){

        TutorealText.text = TutorealTexts[0];
        while (!next) { 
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
        TutorealText.text = TutorealTexts[4]; //Šp‚ðL‚Î‚·
        while (TutorealCount[2] < 3)
        {
            yield return null;
        }
        TutorealNum++; //3
        TutorealText.text = TutorealTexts[5]; //ŽO‰ñ‰ñ‚é
        while (TutorealCount[3] < 3) 
        {
            yield return null;
        }
        TutorealNum++;//4
        TutorealText.text = TutorealTexts[6];
        while (TutorealCount[4] < 1) //“G‚ð“|‚·
        {
            yield return null;
        }
        TutorealNum++; //5
        TutorealText.text = TutorealTexts[7];
        while (TutorealCount[5] < 3) //ŽO‰ñ‘f‘‚­‰ñ“]‚³‚¹‚é
        {
            yield return null;
        }
        TutorealNum++; //6
        TutorealText.text = TutorealTexts[8];
        while (TutorealCount[6] < 2) //ƒƒbƒNƒIƒ“ó‘Ô‚ÅUŒ‚
        {
            yield return null;
        }
        TutorealNum++; //7
        TutorealText.text = TutorealTexts[9];
        while (TutorealCount[7] < 3) //‰¡Œü‚«‚ÅUŒ‚
        {
            yield return null;
        }
        TutorealNum++; //8
        TutorealText.text = TutorealTexts[10];
        while (TutorealCount[8] < 1) //ƒr[ƒ€‚ðŒ‚‚Â‚Ü‚Å
        {
            yield return null;
        }
        TutorealNum++; //9
        TutorealText.text = TutorealTexts[11];
        yield return null; while
            (TutorealCount[9] < 1) //–Ú“I’n‚É’…‚­‚Ü‚Å
        {
            yield return null;
        }
        TutorealNum++;
        TutorealText.text= TutorealTexts[12];
        yield return new WaitForSeconds(2f);
        GameManager.Tutoreal = false;
        SceneManager.LoadScene("PlayScene");

    }


}
