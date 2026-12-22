using UnityEngine;

public class Materiau : MonoBehaviour
{
    public bool pris; // Est ce que l'objet est pris ??

    public void OnPris() // On prend l'objet
    {
        pris = true;
        Debug.Log(name + " a été pris");
    }
    public void OnPose() // On pose l'objet
    {
        pris = false;
        Debug.Log(name + " a été posé");
    }
}
