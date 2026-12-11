using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private bool pris;

    public bool OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Players"))
        {// Cela peut-être autre chose donc à voir
            pris = true;
        }
        return pris;
    }

    public bool OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Players"))
        {// Cela peut-être autre chose donc à voir
            pris = false;
        }
        return pris;
    }
}
