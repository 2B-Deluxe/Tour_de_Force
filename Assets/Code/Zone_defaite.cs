using UnityEngine;

public class ZoneDefaite : MonoBehaviour
{
    public GameObject joueur;
    private bool estElimine = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            estElimine = true;
            Debug.Log("Un joueur est éliminé");
        }
    }
}
