using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PrimaryFiring : MonoBehaviour
{


    private InputAction primaryFire;
    public GameObject bocks;
    private GameObject bocksk;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        primaryFire = InputSystem.actions.FindAction("Primary Fire");
        primaryFire.performed += s;
        
    }

    // Update is called once per frame
    void Update()
    {

        
    }


    private void s(InputAction.CallbackContext ctx)
    {

        GetComponent<Animator>().Play("SwordTemp", 0, 0f);

        bocksk = Instantiate(bocks);
        bocksk.transform.rotation = transform.parent.rotation;
        bocksk.transform.parent = transform.parent;
        bocksk.transform.position = transform.parent.parent.position + transform.parent.forward * 2;

    }

}