using UnityEngine;
using UnityEngine.SceneManagement;

public class JohnMovement : MonoBehaviour
{
    public GameObject BulletPrefab;
    public float Speed;
    public float JumpForce;
    public int startingLives = 5; // Número de vidas al reiniciar
    public Vector2 startPosition = Vector2.zero; // 🔹 Punto inicial del jugador



    private Rigidbody2D Rigidbody2D;
    private Animator Animator;
    private float Horizontal;
    private bool Grounded;
    private float LastShoot;

    private int Health;
    private bool isDead = false; // 🔹 Evita recibir daño tras morir

    void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();

        // 🔹 Cargar las vidas guardadas o asignar las iniciales
        Health = (SaveManager.Instance != null)
            ? SaveManager.Instance.CurrentProgress.lives
            : PlayerPrefs.GetInt("lives", startingLives);



        // 🔹 Restaurar posición guardada (si existe y el jugador tiene vidas)
        if (SaveManager.Instance != null && SaveManager.Instance.CurrentProgress.lives > 0)
        {
            Vector2 savedPosition = SaveManager.Instance.GetSavedPlayerPosition();

            // Solo mover si la posición guardada es distinta del (0,0)
            if (savedPosition != Vector2.zero)
                transform.position = savedPosition;
        }

        // 🔹 Si las vidas estaban en 0 (por error o reinicio anterior), restablecerlas
        if (Health <= 0)
        {
            Health = startingLives;
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.CurrentProgress.lives = startingLives;
                SaveManager.Instance.SaveData();
            }
            else
            {
                PlayerPrefs.SetInt("lives", startingLives);
                PlayerPrefs.Save();
            }
        }

        // 🔹 Actualizar UI al inicio
        FindFirstObjectByType<LifeUI>()?.UpdateUI();
        FindFirstObjectByType<CoinUI>()?.UpdateUI();

        // 🔹 Reiniciar posición guardada al morir completamente
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.CurrentProgress.positionX = 0f; // posición inicial X
            SaveManager.Instance.CurrentProgress.positionY = 0f; // posición inicial Y
            SaveManager.Instance.SaveData();
        }

    }

    void Update()
    {
        if (isDead) return; // 🔹 Si está "muerto", no puede moverse ni disparar

        Horizontal = Input.GetAxisRaw("Horizontal");

        // Animación y dirección
        if (Horizontal < 0.0f)
            transform.localScale = new Vector3(-1.0f, 1.0f, 1.0f);
        else if (Horizontal > 0.0f)
            transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);

        Animator.SetBool("running", Horizontal != 0.0f);

        // Detección de suelo
        Debug.DrawRay(transform.position, Vector3.down * 0.1f, Color.red);
        Grounded = Physics2D.Raycast(transform.position, Vector3.down, 0.1f);

        // Saltar
        if (Input.GetKeyDown(KeyCode.W) && Grounded)
            Jump();

        // Disparar
        if (Input.GetKey(KeyCode.Space) && Time.time > LastShoot + 0.25f)
        {
            Shoot();
            LastShoot = Time.time;
        }

        // 🔹 Guardar posición actual continuamente
        if (SaveManager.Instance != null && !isDead)
        {
            SaveManager.Instance.SavePlayerPosition(transform.position);
        }


    }

    private void Jump()
    {
        Rigidbody2D.AddForce(Vector2.up * JumpForce, ForceMode2D.Impulse);
    }

    private void Shoot()
    {
        Vector3 direction = transform.localScale.x == 1.0f ? Vector2.right : Vector2.left;
        GameObject bullet = Instantiate(BulletPrefab, transform.position + direction * 0.15f, Quaternion.identity);
        bullet.GetComponent<BulletScript>().SetDirection(direction);
    }

    private void FixedUpdate()
    {
        if (isDead) return; // 🔹 Evita movimiento al morir
        Rigidbody2D.linearVelocity = new Vector2(Horizontal * Speed, Rigidbody2D.linearVelocity.y);
    }

    // 🔹 Cuando John recibe daño
    public void Hit()
    {
        if (isDead) return; // 🔹 Evita que reciba daño si ya está muriendo

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.LoseLife(1);
            Health = SaveManager.Instance.CurrentProgress.lives;
        }
        else
        {
            int lives = PlayerPrefs.GetInt("lives", startingLives);
            lives = Mathf.Max(0, lives - 1);
            PlayerPrefs.SetInt("lives", lives);
            PlayerPrefs.Save();
            Health = lives;
        }

        // Actualizar UI
        FindFirstObjectByType<LifeUI>()?.UpdateUI();


        //
        // 🔹 Si John se queda sin vidas
        if (Health <= 0)
        {
            Debug.Log("John ha perdido todas sus vidas. Reiniciando...");

            // 🔹 Marcar que está muerto e impedir más daño o movimiento
            isDead = true;
            Rigidbody2D.linearVelocity = Vector2.zero;
            GetComponent<Collider2D>().enabled = false;

            if (SaveManager.Instance != null)
            {
                // 🔹 Restablecer vidas, monedas y progreso del nivel
                SaveManager.Instance.CurrentProgress.lives = startingLives;
                SaveManager.Instance.CurrentProgress.coins = 0;
                SaveManager.Instance.ResetLevelProgress();

                // 🔹 Reiniciar posición guardada a la posición inicial
                SaveManager.Instance.CurrentProgress.positionX = startPosition.x;
                SaveManager.Instance.CurrentProgress.positionY = startPosition.y;

                SaveManager.Instance.SaveData();
            }
            else
            {
                PlayerPrefs.SetInt("lives", startingLives);
                PlayerPrefs.SetInt("coins", 0);
                PlayerPrefs.Save();
            }

            // 🔹 Actualiza la UI inmediatamente
            FindFirstObjectByType<LifeUI>()?.UpdateUI();
            FindFirstObjectByType<CoinUI>()?.UpdateUI();

            // 🔹 Reinicia la escena después de 2 segundos
            StartCoroutine(RestartScene());
        }
    }



    public void Respawn(Vector2 position)
    {
        transform.position = position;
        FindFirstObjectByType<LifeUI>()?.UpdateUI();
    }

    // 🔹 Método para manejar la caída y reaparición
    public void FallAndRespawn(float fallPositionX)
    {
        if (isDead) return; // Si ya está muerto, no hacer nada

        // Pierde una vida
        Hit();

        // Si aún tiene vidas, reaparece
        if (Health > 0)
        {
            Transform respawnPoint = null;

            // Decide el punto de respawn más cercano según dónde cayó
            float leftDistance = Mathf.Abs(fallPositionX - GameObject.Find("RespawnLeft").transform.position.x);
            float rightDistance = Mathf.Abs(fallPositionX - GameObject.Find("RespawnRight").transform.position.x);

            if (leftDistance < rightDistance)
                respawnPoint = GameObject.Find("RespawnLeft").transform;
            else
                respawnPoint = GameObject.Find("RespawnRight").transform;

            // 🔹 Reposiciona a John
            transform.position = respawnPoint.position;

            // 🔹 Restaura movimiento y colisión
            Rigidbody2D.linearVelocity = Vector2.zero;
            GetComponent<Collider2D>().enabled = true;
            isDead = false;

            // 🔹 Actualiza la UI
            FindFirstObjectByType<LifeUI>()?.UpdateUI();
        }
    }

    // 🔹 Corrutina para reiniciar la escena después de 2 segundos
    private System.Collections.IEnumerator RestartScene()
    {
        yield return new WaitForSeconds(2f); // Espera 2 segundos antes de reiniciar
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
