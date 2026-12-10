using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Весь интерфейс рисуется кодом: полоски, предметы, цель, баннеры, записки, диалоги, замок, концовки.
// Другие скрипты просто вызывают GameUI.Toast(...), GameUI.Note(...) и т.д.
public class GameUI : MonoBehaviour
{
    public Sprite hero, miroslav, kloakus, plunger, key, wrench, krot, sponge;
    public Sprite[] banners;                                   // по одному на комнату (0 туалет ... 5 улица)

    public static string hint = "";
    public static int bossHp, bossMax, room, closeFrame;
    public static bool bossArmored;
    public static float flash;                                 // красная вспышка при ударе

    static string note = "", toast = "", title = "", subtitle = "", ending = "", typed = "", rightCode = "";
    static float toastTime, titleTime, bannerTime;
    static string[] lines; static int lineIndex, openFrame; static Action afterLines, onRight;
    static bool askCode, choice;

    public static bool Busy { get { return note != "" || lines != null || askCode || choice || ending != ""; } }
    public static void Note(string text) { note = text; openFrame = Time.frameCount; }
    public static void Toast(string text) { toast = text; toastTime = 3f; }
    public static void Title(string big, string small, float seconds) { title = big; subtitle = small; titleTime = seconds; }
    public static void StartDialog(string[] l, Action after) { lines = l; lineIndex = 0; afterLines = after; openFrame = Time.frameCount; }
    public static void AskCode(string code, Action done) { rightCode = code; onRight = done; typed = ""; askCode = true; openFrame = Time.frameCount; }
    public static void Choice() { choice = true; }
    public static void EnterRoom(int i) { room = i; bannerTime = 4f; }

    void Start()
    {
        note = toast = title = ending = ""; lines = null; askCode = choice = false; bossHp = room = 0; flash = 0; bannerTime = 4f;
        Note("Общежитие №5. 03:07 ночи.\nАртём проснулся от звука смыва, который никто не нажимал. Койка соседа Лёхи пуста.\n\n" +
             "Управление: WASD или стрелки: ходьба, Shift: красться,\nE: осмотреть, мышь или Пробел: стрелять вантузом,\nH: бумага лечит, Q: бросить «КРОТ».");
    }

    void Update()
    {
        toastTime -= Time.deltaTime; titleTime -= Time.deltaTime; bannerTime -= Time.deltaTime;
        flash = Mathf.Max(0, flash - Time.deltaTime);
        bool next = (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return)) && Time.frameCount != openFrame;

        if (note != "" && next) { note = ""; closeFrame = Time.frameCount; }
        if (lines != null && next && ++lineIndex >= lines.Length)
        {
            lines = null; closeFrame = Time.frameCount;
            afterLines();
        }
        if (!askCode) return;
        foreach (char c in Input.inputString) if (char.IsDigit(c)) typed += c;
        if (Input.GetKeyDown(KeyCode.Backspace) && typed.Length > 0) typed = typed.Substring(0, typed.Length - 1);
        if (Input.GetKeyDown(KeyCode.Escape)) { askCode = false; closeFrame = Time.frameCount; }
        if (typed.Length >= rightCode.Length)
        {
            askCode = false; closeFrame = Time.frameCount;
            if (typed == rightCode) onRight(); else Toast("Замок пищит. Неверный код.");
        }
    }

    // ---------- рисование ----------

    static Color dark = new Color(0.08f, 0.08f, 0.12f, 0.88f), gold = new Color(0.85f, 0.7f, 0.25f);

    static void Fill(Rect r, Color c) { GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white; }

    static void Panel(Rect r, Color fill, Color edge)
    {
        Fill(new Rect(r.x - 3, r.y - 3, r.width + 6, r.height + 6), edge);
        Fill(r, fill);
    }

    static void Text(Rect r, string s, int size, Color col, TextAnchor a = TextAnchor.UpperLeft)
    {
        GUIStyle st = new GUIStyle(GUI.skin.label) { fontSize = size, wordWrap = true, alignment = a, fontStyle = FontStyle.Bold };
        st.normal.textColor = Color.black;
        GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), s, st);       // тень
        st.normal.textColor = col;
        GUI.Label(r, s, st);
    }

    static void Bar(Rect r, float value, Color fill, string label)
    {
        Fill(new Rect(r.x - 2, r.y - 2, r.width + 4, r.height + 4), Color.black);
        Fill(new Rect(r.x, r.y, r.width * Mathf.Clamp01(value), r.height), fill);
        if (label != "") Text(r, label, 16, Color.white, TextAnchor.MiddleCenter);
    }

    static void Icon(Sprite s, Rect r) { if (s != null) GUI.DrawTexture(r, s.texture, ScaleMode.ScaleToFit); }

    static string Goal(Player p)
    {
        if (room == 0) return !p.items.Contains("plunger") ? "Обыщите туалет и найдите вантуз" : !p.items.Contains("key") ? "Одолейте кровожадный унитаз и найдите ключ" : "Откройте дверь внизу";
        if (room == 1) return "Поговорите с Мирославом и найдите код от двери";
        if (room == 2) return !p.items.Contains("wrench") ? "Найдите гаечный ключ" : "Крутите вентили по порядку из записки";
        if (room == 3) return "Прочтите все записки и поговорите с Мирославом";
        if (room == 4) return !p.items.Contains("krot") ? "Крадитесь (Shift) и найдите «КРОТ»" : "Выходите на улицу";
        return "Победите Клоакуса";
    }

    void OnGUI()
    {
        float k = Screen.height / 720f, w = Screen.width / k;       // рисуем в условных 1280x720
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1));
        Player p = Player.Me;

        // панель игрока: здоровье, заряд, очки, предметы
        Panel(new Rect(12, 12, 360, 178), dark, gold);
        Bar(new Rect(24, 22, 336, 24), p.hp / 100f, new Color(0.8f, 0.15f, 0.15f), "Здоровье " + p.hp);
        bool gun = p.items.Contains("plunger");
        Bar(new Rect(24, 54, 336, 18), gun ? p.ammo / 30f : 0, new Color(0.25f, 0.55f, 0.95f), gun ? "Заряд " + p.ammo : "Заряд: нужен вантуз");
        Text(new Rect(24, 78, 340, 24), "Очки: " + p.score + "    Записки: " + p.notes + "/10", 18, Color.white);
        Text(new Rect(24, 102, 340, 24), "Бумага (H): " + p.paper, 16, new Color(0.9f, 0.9f, 0.6f));
        string[] names = { "plunger", "key", "wrench", "krot", "sponge" };
        Sprite[] icons = { plunger, key, wrench, krot, sponge };
        for (int i = 0; i < 5; i++)
        {
            Rect slot = new Rect(24 + i * 68, 134, 58, 46);
            Fill(slot, new Color(1, 1, 1, 0.08f));
            if (p.items.Contains(names[i])) Icon(icons[i], slot);
        }

        // цель и баннер комнаты
        Panel(new Rect(w / 2 - 330, 12, 660, 40), dark, gold);
        Text(new Rect(w / 2 - 320, 14, 640, 36), "ЦЕЛЬ: " + Goal(p), 19, new Color(1f, 0.9f, 0.5f), TextAnchor.MiddleCenter);
        if (bannerTime > 0 && banners != null && room < banners.Length)
        {
            GUI.color = new Color(1, 1, 1, Mathf.Clamp01(bannerTime));
            Icon(banners[room], new Rect(w / 2 - 210, 62, 420, 150));
            GUI.color = Color.white;
        }

        // полоски врагов и босса
        foreach (Enemy e in Enemy.all)
        {
            Vector3 sp = Camera.main.WorldToScreenPoint(e.transform.position + Vector3.up * 1.1f);
            Bar(new Rect(sp.x / k - 25, (Screen.height - sp.y) / k, 50, 6), (float)e.hp / Mathf.Max(1, e.maxHp), new Color(0.9f, 0.3f, 0.2f), "");
        }
        if (bossHp > 0)
        {
            Panel(new Rect(w / 2 - 320, 640, 640, 44), dark, new Color(0.7f, 0.1f, 0.1f));
            Bar(new Rect(w / 2 - 310, 650, 620, 24), (float)bossHp / bossMax, bossArmored ? Color.gray : new Color(0.75f, 0.1f, 0.5f),
                "КЛОАКУС " + bossHp + (bossArmored ? "   БРОНЯ! Бросьте КРОТ (Q)" : ""));
        }

        // подсказка, сообщения, заголовок
        if (hint != "" && !Busy) { Panel(new Rect(w / 2 - 110, 590, 220, 36), dark, gold); Text(new Rect(w / 2 - 110, 590, 220, 36), hint, 20, Color.white, TextAnchor.MiddleCenter); }
        if (Event.current.type == EventType.Repaint) hint = "";
        if (toastTime > 0) { Panel(new Rect(w / 2 - 400, 530, 800, 50), dark, gold); Text(new Rect(w / 2 - 390, 530, 780, 50), toast, 21, Color.white, TextAnchor.MiddleCenter); }
        if (titleTime > 0)
        {
            Text(new Rect(0, 190, w, 120), title, 96, new Color(0.9f, 0.1f, 0.1f), TextAnchor.MiddleCenter);
            Text(new Rect(0, 310, w, 50), subtitle, 28, Color.white, TextAnchor.MiddleCenter);
        }

        if (note != "")   // записка на бумаге
        {
            Panel(new Rect(w / 2 - 340, 90, 680, 500), new Color(0.93f, 0.86f, 0.68f), new Color(0.4f, 0.28f, 0.1f));
            Text(new Rect(w / 2 - 310, 110, 620, 430), note, 22, new Color(0.15f, 0.1f, 0.05f));
            Text(new Rect(w / 2 - 340, 550, 680, 30), "E или Enter: закрыть", 16, new Color(0.4f, 0.3f, 0.2f), TextAnchor.MiddleCenter);
        }

        if (lines != null)   // диалог с портретом: строки вида «Имя: текст»
        {
            string line = lines[lineIndex];
            int c = line.IndexOf(':');
            string who = line.Substring(0, c), said = line.Substring(c + 1).Trim();
            Panel(new Rect(60, 500, w - 120, 190), dark, gold);
            Icon(who == "Мирослав" ? miroslav : who == "Клоакус" ? kloakus : hero, new Rect(80, 512, 150, 166));
            Text(new Rect(250, 510, 400, 30), who, 24, who == "Клоакус" ? new Color(0.9f, 0.3f, 0.3f) : new Color(1f, 0.85f, 0.4f));
            Text(new Rect(250, 545, w - 340, 110), said, 24, Color.white);
            Text(new Rect(w - 300, 655, 220, 30), "E: дальше", 16, Color.gray, TextAnchor.MiddleRight);
        }

        if (askCode)   // кодовый замок
        {
            Panel(new Rect(w / 2 - 220, 200, 440, 250), dark, gold);
            Text(new Rect(w / 2 - 220, 215, 440, 40), "КОДОВЫЙ ЗАМОК", 28, Color.white, TextAnchor.MiddleCenter);
            for (int i = 0; i < rightCode.Length; i++)
            {
                Rect d = new Rect(w / 2 - 160 + i * 110, 280, 90, 100);
                Fill(d, new Color(0, 0, 0, 0.8f));
                Text(d, i < typed.Length ? typed.Substring(i, 1) : "_", 64, new Color(0.3f, 1f, 0.4f), TextAnchor.MiddleCenter);
            }
            Text(new Rect(w / 2 - 220, 405, 440, 30), "Введите цифры. Esc: отойти", 18, Color.gray, TextAnchor.MiddleCenter);
        }

        if (choice)   // выбор концовки
        {
            Fill(new Rect(0, 0, w, 720), new Color(0, 0, 0, 0.7f));
            Icon(kloakus, new Rect(w / 2 - 110, 20, 220, 210));
            Text(new Rect(w / 2 - 400, 235, 800, 80), "Клоакус повержен и смотрит на вас снизу вверх.\nЧто вы сделаете?", 26, Color.white, TextAnchor.MiddleCenter);
            if (GUI.Button(new Rect(w / 2 - 380, 360, 360, 140), "СМЫТЬ\nпокончить со злом навсегда"))
                Finish("КОНЦОВКА: БОЛЬШОЙ СМЫВ\n\nАрмия тубзиков замерла и снова стала обычной сантехникой. Лёху нашли в подвале, живого и очень молчаливого.\n\nНо в 03:07 следующей ночи кто-то опять нажал на смыв...");
            bool can = p.items.Contains("sponge") && p.notes >= 10;
            GUI.enabled = can;
            if (GUI.Button(new Rect(w / 2 + 20, 360, 360, 140), can ? "ОТМЫТЬ\nзолотая губка и «спасибо»" : "ОТМЫТЬ\nнужны губка и все 10 записок (" + p.notes + "/10)"))
                Finish("ИСТИННАЯ КОНЦОВКА: СПАСИБО\n\nАрмия разошлась по своим кабинкам. В общаге №5 теперь график дежурств, и после каждого смыва вежливо говорят «спасибо».\n\nМирослав и его брат стоят рядом. Близнецов больше не разлучают.");
            GUI.enabled = true;
        }
        if (ending != "")
        {
            Fill(new Rect(0, 0, w, 720), new Color(0, 0, 0, 0.85f));
            Text(new Rect(w / 2 - 400, 110, 800, 360), ending + "\n\nОчки: " + p.score, 26, Color.white, TextAnchor.MiddleCenter);
            if (GUI.Button(new Rect(w / 2 - 120, 520, 240, 56), "Играть снова")) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        if (flash > 0) Fill(new Rect(0, 0, w, 720), new Color(0.8f, 0, 0, flash * 0.6f));   // вспышка при ударе
    }

    static void Finish(string text) { choice = false; ending = text; }
}
