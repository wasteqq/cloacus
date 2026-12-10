using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// Злой унитаз. Идёт к игроку и кусает. charger: делает рывок (перед ним краснеет).
// spits: плюётся кислотой и держит дистанцию. Выключенный враг появится позже (его включают зоны и предметы).
public class Enemy : MonoBehaviour
{
    public static List<Enemy> all = new List<Enemy>();     // для полосок здоровья
    public int hp = 5, maxHp;
    public float speed = 1.2f, seeDistance = 4f;
    public bool charger, spits;
    public GameObject spitPrefab;
    public UnityEvent onDeath = new UnityEvent();

    Rigidbody2D rb;
    SpriteRenderer sr;
    float biteTimer, spitTimer = 2, dashTimer = 2.5f, windup, dashing;
    Vector2 dashDir;

    void OnEnable() { all.Add(this); }
    void OnDisable() { all.Remove(this); }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        maxHp = hp;
    }

    void Update()
    {
        Vector2 toPlayer = Player.Me.transform.position - transform.position;
        if (toPlayer.magnitude > seeDistance || Player.Me.frozen) { rb.velocity = Vector2.zero; return; }
        Vector2 dir = toPlayer.normalized;
        sr.flipX = toPlayer.x > 0;
        biteTimer -= Time.deltaTime;

        if (charger)   // замах, потом рывок
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0 && windup <= 0 && dashing <= 0) windup = 0.5f;
            if (windup > 0)
            {
                windup -= Time.deltaTime; sr.color = Color.red; rb.velocity = Vector2.zero;
                if (windup <= 0) { dashing = 0.45f; dashDir = dir; dashTimer = 3.5f; sr.color = Color.white; }
                return;
            }
            if (dashing > 0) { dashing -= Time.deltaTime; rb.velocity = dashDir * speed * 4f; return; }
        }
        if (spits)
        {
            spitTimer -= Time.deltaTime;
            if (spitTimer <= 0)
            {
                spitTimer = 2.5f;
                GameObject b = Instantiate(spitPrefab, transform.position + Vector3.up * 0.6f, Quaternion.identity);
                b.GetComponent<Rigidbody2D>().velocity = dir * 3f;
                Destroy(b, 4f);
            }
            if (toPlayer.magnitude < 2.2f) dir = -dir;     // держит дистанцию
        }
        rb.velocity = dir * speed;
    }

    void OnCollisionStay2D(Collision2D other)
    {
        if (biteTimer > 0 || other.gameObject.GetComponent<Player>() == null) return;
        Player.Me.Hurt(10);
        biteTimer = 1f;
    }

    public void TakeHit()
    {
        if (--hp > 0) return;
        Player.Me.score += 150;
        onDeath.Invoke();
        Destroy(gameObject);
    }
}
