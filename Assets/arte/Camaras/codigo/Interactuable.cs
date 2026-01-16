using UnityEngine;

public class Interactuable : MonoBehaviour
{
    public bool interactuable;

    public void Interact()
    {
        if (interactuable == false)
        { 
            return; 
        }
        //Aqui va el codigo de que hace al interactuar con el
    }
}
