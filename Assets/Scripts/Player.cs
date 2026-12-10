using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Главный герой: ходит (Shift: красться), стреляет вантузом в сторону мыши, лечится бумагой.
public class Player : MonoBehaviour
{
    public static Player Me;
    public GameObject bulletPrefab;
    public float speed = 3f;
    public int hp = 100, ammo = 30, paper = 0, notes = 0, score = 0;
    public List<string> items = new List<string>();      // plunger, key, wrench, krot, sponge
    public bool frozen;                                  // true во время катсцены

    Rigidbody2D rb;
    SpriteRenderer sr;
    float shootTimer, hurtTimer, regenTimer;

    public bool Moving { get { return rb.velocity.magnitude > 0.1f; } }
    public bool Sneaking { get { return Input.GetKey(KeyCode.LeftShift); } }

    void Awake()
    {
        Me = this;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        Spot.valveStep = 0;
    }

    void Update()
    {
        if (frozen || GameUI.Busy) { rb.velocity = Vector2.zero; return; }
        Vector2 move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        rb.velocity = move.normalized * (Sneaking ? speed / 2 : speed);

        // целимся мышкой
        Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 aim = new Vector2(mouse.x - transform.position.x, mouse.y - transform.position.y - 0.5f).normalized;
        sr.flipX = aim.x < 0;

        shootTimer -= Time.deltaTime;
        regenTimer += Time.deltaTime;
        hurtTimer -= Time.deltaTime;
        if (regenTimer > 0.6f && ammo < 10) { ammo++; regenTimer = 0; }     // заряд медленно восстанавливается

        if ((Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0)) && items.Contains("plunger") && ammo > 0 && shootTimer <= 0)
        {
            shootTimer = 0.3f; ammo--;
            GameObject b = Instantiate(bulletPrefab, transform.position + new Vector3(aim.x * 0.4f, 0.5f + aim.y * 0.4f, 0), Quaternion.identity);
            b.GetComponent<Rigidbody2D>().velocity = aim * 6f;
            Destroy(b, 2f);
        }
        if (Input.GetKeyDown(KeyCode.H) && paper > 0 && hp < 100) { paper--; hp = Mathf.Min(100, hp + 40); }
        if (Input.GetKeyDown(KeyCode.Q) && items.Contains("krot")) UseKrot();
    }

    void UseKrot()   // «КРОТ» растворяет броню Клоакуса
    {
        Boss boss = FindObjectOfType<Boss>();
        if (boss == null || !boss.armored) { GameUI.Toast("«КРОТ» пригодится против Клоакуса."); return; }
        boss.armored = false;
        items.Remove("krot");
        GameUI.Toast("Броня растворена! Бейте!");
    }

    public void Hurt(int damage)
    {
        if (hurtTimer > 0) return;                       // после удара короткая неуязвимость
        hurtTimer = 0.8f;
        hp -= damage;
        GameUI.flash = 0.35f;
        if (hp <= 0) SceneManager.LoadScene(SceneManager.GetActiveScene().name);   // смерть: начать заново
    }
}
