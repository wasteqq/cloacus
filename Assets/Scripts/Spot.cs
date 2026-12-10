using UnityEngine;
using UnityEngine.Events;

public enum Kind { Item, Talk, Code, Valve }

// Всё, что делается кнопкой E: предмет или записка, разговор, кодовый замок, вентиль.
// Нужен Collider 2D с галочкой Is Trigger.
public class Spot : MonoBehaviour
{
    public Kind kind;
    public string label = "обыскать";       // подсказка «E: ...»
    [TextArea] public string text;          // текст находки или записки
    public string itemName = "";            // plunger, key, wrench, krot, sponge
    public bool isNote, keep;               // записка сюжета; не исчезать после обыска
    public int paper, ammo;                 // сколько бумаги и заряда даёт
    public string[] lines;                  // для разговора: «Имя: текст»
    public string code = "424";             // для кодового замка
    public Door door;                       // какую дверь открывает замок
    public int number;                      // номер вентиля
    public UnityEvent onDone = new UnityEvent();   // что случится потом (включить врага, открыть дверь...)

    public static int valveStep;            // сколько вентилей уже верно повернули
    static int[] valveOrder = { 3, 1, 4, 2 };
    bool inside;

    void OnTriggerEnter2D(Collider2D o) { if (o.GetComponent<Player>() != null) inside = true; }
    void OnTriggerExit2D(Collider2D o) { if (o.GetComponent<Player>() != null) inside = false; }

    void Update()
    {
        if (!inside || GameUI.Busy || Player.Me.frozen) return;
        GameUI.hint = "E: " + label;
        if (!Input.GetKeyDown(KeyCode.E) || Time.frameCount == GameUI.closeFrame) return;

        if (kind == Kind.Talk) GameUI.StartDialog(lines, () => onDone.Invoke());
        else if (kind == Kind.Code) GameUI.AskCode(code, () => { door.requiredItem = ""; GameUI.Toast("Щёлк! Код подошёл."); });
        else if (kind == Kind.Valve) Turn();
        else Take();
    }

    void Take()
    {
        Player p = Player.Me;
        if (itemName != "") { p.items.Add(itemName); GameUI.Toast("Найдено: " + itemName); }
        if (isNote) p.notes++;
        p.paper += paper;
        p.ammo += ammo;
        if (!keep) p.score += 100;
        if (text != "") GameUI.Note(text);
        onDone.Invoke();
        if (!keep) Destroy(gameObject);
    }

    void Turn()
    {
        if (!Player.Me.items.Contains("wrench")) { GameUI.Toast("Вентиль заржавел. Нужен гаечный ключ."); return; }
        if (valveOrder[valveStep] != number)
        {
            valveStep = 0;
            GameUI.Toast("Не тот порядок! Пар обжигает. Всё сначала.");
            Player.Me.Hurt(12);
            return;
        }
        valveStep++;
        GameUI.Toast("Вентиль поддался: " + valveStep + " из 4.");
        if (valveStep == 4) { Player.Me.score += 500; onDone.Invoke(); }
    }
}
