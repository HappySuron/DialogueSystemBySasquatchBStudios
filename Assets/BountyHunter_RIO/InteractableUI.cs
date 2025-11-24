using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractableUI : MonoBehaviour
{
    public GameObject player;          // Игрок
    public float interactDistance = 3f; // Расстояние для взаимодействия
    public GameObject promptE;         // UI с "E"

    void Update()
    {
        float distance = Vector3.Distance(player.transform.position, transform.position);

        if (distance <= interactDistance)
        {
            promptE.SetActive(true);

            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                Interact();
            }
        }
        else
        {
            promptE.SetActive(false);
        }
    }

    void Interact()
    {
        Debug.Log("Взаимодействие с объектом!");
        //gameObject.GetComponent<DialogueManager>().StartConvo();
    }

}