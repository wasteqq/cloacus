using UnityEngine;

// Зона (триггер): когда в неё входит игрок, просыпаются спрятанные враги.
// Если quiet включён, враги просыпаются только от шума: нужно ходить без Shift.
public class Zone : MonoBehaviour
{
    public GameObject[] enemies;
    public string message = "Засада!";
    public bool quiet;
    float noise;
    bool inside, done;

    void OnTriggerEnter2D(Collider2D o) { if (o.GetComponent<Player>() != null) inside = true; }
    void OnTriggerExit2D(Collider2D o) { if (o.GetComponent<Player>() != null) inside = false; }

    void Update()
    {
        if (done || !inside) return;
        if (quiet)
        {
            bool loud = Player.Me.Moving && !Player.Me.Sneaking;
            noise = Mathf.Max(0, noise + (loud ? Time.deltaTime : -Time.deltaTime));
            if (noise < 2f) return;
        }
        done = true;
        foreach (GameObject e in enemies) e.SetActive(true);
        if (message != "") GameUI.Toast(message);
    }
}
