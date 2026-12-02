using UnityEngine;

public class EnemyBeacon : MonoBehaviour
{
    [Tooltip("Hauteur du centre du pilier (la moitié de sa hauteur totale)")]
    [SerializeField] private float height = 10f;

    private NPCFollower follower;
    private Transform enemy;
    private Transform player;

    private void Awake()
    {
        // L'ennemi est le parent de ce pilier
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
        // Le pilier reste au-dessus de l'ennemi, bien droit
        transform.SetPositionAndRotation(enemy.position + Vector3.up * height, Quaternion.identity);

        // Retiré pour de bon quand le joueur entre dans la zone de détection
        if (player != null &&
            Vector3.Distance(enemy.position, player.position) <= follower.DetectionRadius)
            Hide();
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}