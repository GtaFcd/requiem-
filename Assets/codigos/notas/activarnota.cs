using UnityEngine;

public class activarnota : MonoBehaviour
{
    public GameObject notaVisual;
    public bool activa;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F)&& activa == true)
        {
            notaVisual.SetActive(true);
        }

        if (Input.GetKeyDown(KeyCode.Escape) && activa == true) 
        {
            notaVisual.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player") 
        {
            activa = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            activa = false;
        }
    }
}
