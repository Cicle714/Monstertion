using UnityEngine;
using UnityEngine.UI;

public class SPAttension : MonoBehaviour
{
    [SerializeField]
    private Text attenuationText;

    Color attenuationColor;

    Camera mainCamera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;
        Destroy(gameObject,3f);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * 2;
        attenuationColor = attenuationText.color;
        attenuationColor.a -= Time.deltaTime;
        attenuationText.color = attenuationColor;
        transform.rotation = mainCamera.transform.rotation;
    }
}
