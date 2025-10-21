using UnityEngine;

public class GruntScript : MonoBehaviour
{
    public string uniqueID; // 🔹 Identificador único del enemigo (ej. "Grunt1", "Grunt2", etc.)
    public GameObject BulletPrefab;
    public GameObject John;

    private float LastShoot;
    private int Health = 3;

    private void Start()
    {
        // 🔹 Si este enemigo ya fue derrotado, se desactiva al cargar la escena
        if (SaveManager.Instance != null &&
            SaveManager.Instance.CurrentProgress.defeatedEnemies.Contains(uniqueID))
        {
            gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (John == null) return;

        Vector3 direction = John.transform.position - transform.position;
        if (direction.x >= 0.0f)
            transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
        else
            transform.localScale = new Vector3(-1.0f, 1.0f, 1.0f);

        float distance = Mathf.Abs(John.transform.position.x - transform.position.x);

        if (distance < 1.0f && Time.time > LastShoot + 0.25f)
        {
            Shoot();
            LastShoot = Time.time;
        }
    }

    private void Shoot()
    {
        Vector3 direction;
        if (transform.localScale.x == 1.0f) direction = Vector2.right;
        else direction = Vector2.left;

        GameObject bullet = Instantiate(BulletPrefab, transform.position + direction * 0.1f, Quaternion.identity);
        bullet.GetComponent<BulletScript>().SetDirection(direction);
    }

    public void Hit()
    {
        Health -= 1;
        if (Health <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        // 🔹 Registra al enemigo como derrotado antes de destruirlo
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.RegisterDefeatedEnemy(uniqueID);
        }

        Destroy(gameObject);
    }
}
