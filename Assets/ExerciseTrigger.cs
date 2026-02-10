using UnityEngine;

public class ExerciseTrigger : MonoBehaviour
{
    public GameObject popupUI;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            popupUI.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            popupUI.SetActive(false);
        }
    }
}
