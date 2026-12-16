using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Title : MonoBehaviour
{

    [SerializeField]
    private Image BlackOut;
    private bool SceneMove;

    [SerializeField]
    private Text StartText;
    private float BlinkTime = 0.5f;
    private float BlinkCount;

    [SerializeField]
    private GameObject SelectObject;

    [SerializeField] private GameObject[] TextCanvas;

    [SerializeField]
    private GameObject SelectArrowObject;
    [SerializeField]
    private GameObject[] ArrowPos;
    private int SelectNum;
    private bool Yes;

    [SerializeField]
    private GameObject StartCanvas;

    private bool Select;
    private Vector2 InputVec;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Select = false;
    }

    // Update is called once per frame
    void Update()
    {
        Blink();
    }


    private void Blink()
    {
        BlinkCount += Time.deltaTime;
        if (SceneMove)
        {
            BlinkCount += Time.deltaTime * 2;
        }
        if (BlinkCount >= BlinkTime)
        {
            Color TextColor = StartText.color;
            BlinkCount = 0;
            if (TextColor.a != 0)
            {
                TextColor.a = 0;
            }
            else
            {
                TextColor.a = 1;
            }

            StartText.color = TextColor;
        }
    }

    public void StartPush(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if (!SceneMove)
            {
                SceneMove = true;
                StartCoroutine(StartSceneMove());
            }
            if (Select)
            {
                Select = false;
            }
        }

    }

    private IEnumerator StartSceneMove()
    {
        float WaitTime = 1;
        float MoveTime = 1;
        float MoveCount = 0;
        Color colorB = BlackOut.color;

        yield return new WaitForSeconds(WaitTime);

        while (MoveCount < MoveTime)
        {
            MoveCount += Time.deltaTime;
            colorB.a = MoveCount;
            BlackOut.color = colorB;
            yield return null;
        }

        yield return new WaitForSeconds(WaitTime);


        Yes = false;
        StartCanvas.SetActive(true);
        SelectObject.SetActive(true);
        TextCanvas[0].SetActive(true);
        SelectArrowObject.transform.position = ArrowPos[1].transform.position;
        Select = true;

        while (Select)
        {
            yield return null;
        }

        SelectObject.SetActive(false);
        TextCanvas[0].SetActive(false);

        if (Yes)
        {
            SelectArrowObject.SetActive(false);
            TextCanvas[1].SetActive(true);
        }
        else
        {
            Yes = true;
            SelectArrowObject.transform.position = ArrowPos[0].transform.position;
            TextCanvas[2].SetActive(true);
            SelectObject.SetActive(true);
            Select = true;
        } 


        while (Select)
        {
            yield return null;
        }
        if (TextCanvas[1].activeSelf)
        {
            yield return new WaitForSeconds(WaitTime);
            SceneManager.LoadScene("Tutoreal");
        }
        else
        {
            if (Yes)
            {
                SelectObject.SetActive(false);
                SelectArrowObject.SetActive(false);
                TextCanvas[2].SetActive(false);
                TextCanvas[1].SetActive(true);
                yield return new WaitForSeconds(WaitTime);
                SceneManager.LoadScene("Tutoreal");
            }
            else
            {
                SceneManager.LoadScene("PlayScene");
            }
        }



    }
    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.ReadValue<Vector2>().magnitude <= 0.2f)
        {
            InputVec = Vector2.zero;
            return;
        }
        InputVec = context.ReadValue<Vector2>();

        if (InputVec.x <= -0.8f)
        {

            Yes = true;
            SelectArrowObject.transform.position =  ArrowPos[0].transform.position;

        }
        else if (InputVec.x >= 0.8f)
        {
            Yes = false; 
            SelectArrowObject.transform.position = ArrowPos[1].transform.position;
        }

    }
}
