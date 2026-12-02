using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyBeacon : MonoBehaviour
{
    [Tooltip("Hauteur du centre du pilier (la moitié de sa hauteur totale)")]
    [SerializeField] private float height = 10f;

    [Tooltip("Nom exact de la seule scène où le beacon doit apparaître")]
    [SerializeField] private string onlyInScene = "Niveau 2";

    private NPCFollower follower;
    private Transform enemy;
    private Transform player;

    private void Awake()
    {
        // Hors du niveau choisi, le pilier est caché dès le départ
        if (SceneManager.GetActiveScene().name != onlyInScene)
        {
            gameObject.SetActive(false);
            return;
        }

        follower = GetComponentInParent<NPCFollower>();
        if (follower == null)
        {
            Debug.LogWarning("EnemyBeacon : ce pilier doit être enfant d'un ennemi (NPCFollower).", this);
            enabled = false;
            return;
        }

        enemy = follower.transform;

        Health health = enemy.GetComponent<Health>();
        if (health != null) health.onDeath.AddListener(Hide);
    }

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    private void LateUpdate()
    {
        transform.SetPositionAndRotation(enemy.position + Vector3.up * height, Quaternion.identity);

        if (player != null &&
            Vector3.Distance(enemy.position, player.position) <= follower.DetectionRadius)
            Hide();
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}