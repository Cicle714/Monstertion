using UnityEngine;

public class CheckGround : MonoBehaviour
{
    
    void Start()
    {
        PlayerController controller = GetComponent<PlayerController>();
        controller.transform.parent = transform;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            PlayerStatus.IsGround = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            PlayerStatus.IsGround = false;
        }
    }
}
