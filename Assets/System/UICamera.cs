using UnityEngine;

public class UICamera : MonoBehaviour


{

    Camera mainCamera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {

        transform.rotation = mainCamera.transform.rotation;
    }
}
