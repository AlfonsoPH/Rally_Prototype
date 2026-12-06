
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
public class ButtonHoverSound : MonoBehaviour,
    IPointerEnterHandler
{
    public AudioSource hoverSound;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!button.IsInteractable())
            return;

        if (hoverSound != null && hoverSound.clip != null)
        {
            hoverSound.PlayOneShot(hoverSound.clip);
        }
    }
}
