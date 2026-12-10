using UnityEngine;

// Дверь между локациями: переносит игрока и камеру в соседнюю комнату.
public class Door : MonoBehaviour
{
    public Transform spawnPoint, cameraPoint;     // куда встанет игрок и где будет камера
    public int roomIndex;                         // номер комнаты (для баннера)
    public string requiredItem = "";              // что нужно для открытия (пусто = открыто)
    public string lockedMessage = "";

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Player>() == null) return;
        if (requiredItem != "" && !Player.Me.items.Contains(requiredItem))
        {
            GameUI.Toast(lockedMessage != "" ? lockedMessage : "Заперто. Нужно: " + requiredItem);
            return;
        }
        GameUI.EnterRoom(roomIndex);
        Player.Me.transform.position = spawnPoint.position;
        Camera.main.transform.position = new Vector3(cameraPoint.position.x, cameraPoint.position.y, -10);
    }

    public void Unlock() { requiredItem = ""; }   // вызывается из событий (UnityEvent)
}
