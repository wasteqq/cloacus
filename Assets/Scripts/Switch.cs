using UnityEngine;

// Включает или выключает свой объект. Нужен для событий (UnityEvent): «после X включить врага».
public class Switch : MonoBehaviour
{
    public void TurnOn() { gameObject.SetActive(true); }
    public void TurnOff() { gameObject.SetActive(false); }
}
