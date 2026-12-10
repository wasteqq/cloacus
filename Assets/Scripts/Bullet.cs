using UnityEngine;

// Пуля: своя бьёт врагов и босса, вражеская (enemyBullet) бьёт игрока.
public class Bullet : MonoBehaviour
{
    public bool enemyBullet;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (enemyBullet)
        {
            if (other.GetComponent<Player>() == null) return;
            Player.Me.Hurt(10);
        }
        else
        {
            Enemy e = other.GetComponent<Enemy>();
            Boss b = other.GetComponent<Boss>();
            if (e == null && b == null) return;
            if (e != null) e.TakeHit(); else b.TakeHit();
        }
        Destroy(gameObject);
    }
}
