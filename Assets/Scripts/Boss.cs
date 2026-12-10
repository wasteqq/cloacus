using System.Collections;
using UnityEngine;

// Клоакус. Выключен, пока игрок не войдёт в зону на улице: тогда катсцена (он поднимается из-под земли),
// потом бой. Сначала бронирован: нужно бросить «КРОТ» (Q).
public class Boss : MonoBehaviour
{
    public int hp = 60;
    public bool armored = true;
    public GameObject spitPrefab, minion;       // кислота и слуга (префабы)
    public Transform army;                      // армия отодвигается при появлении
    public string[] lines;                      // диалог после появления

    int maxHp;
    bool fighting;
    float attackTimer = 2, biteTimer, minionTimer = 6;

    void OnEnable() { StartCoroutine(Intro()); }

    IEnumerator Intro()
    {
        maxHp = hp;
        Player.Me.frozen = true;
        Transform cam = Camera.main.transform;
        Vector3 camPos = cam.position, size = transform.localScale, armyPos = army.position;
        transform.localScale = new Vector3(size.x, 0, size.z);

        GameUI.Toast("Тишина... Армия тубзиков смотрит прямо на вас.");
        yield return new WaitForSeconds(2f);
        foreach (string s in new[] { "КЛО!", "А!", "КУС!" })           // они зовут его по слогам
        {
            GameUI.Title(s, "", 0.9f);
            for (float t = 0; t < 0.9f; t += Time.deltaTime) { cam.position = camPos + (Vector3)(Random.insideUnitCircle * 0.04f); yield return null; }
        }
        for (float t = 0; t < 3.5f; t += Time.deltaTime)                 // поднимается, земля трясётся
        {
            army.position = armyPos + Vector3.right * 1.05f * Mathf.Min(1, t / 1.75f);
            transform.localScale = new Vector3(size.x, size.y * t / 3.5f, size.z);
            cam.position = camPos + (Vector3)(Random.insideUnitCircle * 0.07f);
            yield return null;
        }
        transform.localScale = size;
        cam.position = camPos;
        GameUI.Title("КЛОАКУС", "Повелитель Стоков. Тот, кого не смыть.", 3f);
        yield return new WaitForSeconds(3f);
        GameUI.StartDialog(lines, () => { Player.Me.frozen = false; fighting = true; });
    }

    void Update()
    {
        if (!fighting) return;
        GameUI.bossHp = hp; GameUI.bossMax = maxHp; GameUI.bossArmored = armored;
        bool rage = hp < maxHp / 2;
        Vector3 me = Player.Me.transform.position;
        transform.position = Vector3.MoveTowards(transform.position, me, (armored ? 0.3f : rage ? 0.8f : 0.5f) * Time.deltaTime);

        biteTimer -= Time.deltaTime;
        if (biteTimer <= 0 && Vector2.Distance(transform.position, me) < 1.2f) { Player.Me.Hurt(15); biteTimer = 1f; }

        minionTimer -= Time.deltaTime;                                   // со второй трети боя зовёт слуг
        if (minionTimer <= 0 && hp < maxHp * 2 / 3 && Enemy.all.Count < 3)
        {
            minionTimer = 8;
            Instantiate(minion, transform.position + new Vector3(Random.insideUnitCircle.x * 3, 0.5f, 0), Quaternion.identity);
            GameUI.Toast("Клоакус зовёт слугу!");
        }

        attackTimer -= Time.deltaTime;                                   // кольцо кислоты
        if (attackTimer > 0) return;
        attackTimer = rage ? 1.5f : 2.5f;
        int n = rage ? 16 : 10;
        for (int i = 0; i < n; i++)
        {
            float a = i * Mathf.PI * 2 / n;
            GameObject b = Instantiate(spitPrefab, transform.position + Vector3.up * 1.2f, Quaternion.identity);
            b.GetComponent<Rigidbody2D>().velocity = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 2.5f;
            Destroy(b, 5f);
        }
    }

    public void TakeHit()
    {
        if (!fighting) return;
        if (armored) { GameUI.Toast("Броня! Бросьте «КРОТ» (Q)."); return; }
        if (--hp > 0) return;
        Player.Me.score += 3000;
        GameUI.bossHp = 0;
        GameUI.Choice();                     // выбор концовки
        Destroy(gameObject);
    }
}
