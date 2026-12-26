using UnityEngine;
using UnityEngine.AI;

public class Zombiedata : MonoBehaviour
{
    public Transform player;
    public float speed = 2.5f;
    public float health = 100f;
    public float damage = 10f;
    public float attackDistance = 1.5f;
    public float attackCooldown = 1f;
    public AudioClip deathSound;
    public AudioSource audioSource;
    private NavMeshAgent agent;
    private float nextAttack;

    void Start()
    {
    agent = GetComponent<NavMeshAgent>();
    agent.speed = speed;
    }
    void Update()
    {
    if (player == null||!agent.enabled||!agent.isOnNavMesh)return;
    float distance = Vector3.Distance(transform.position, player.position);
    if(distance > attackDistance)agent.SetDestination(player.position);
    else
    {
    agent.ResetPath();
    if (Time.time >= nextAttack)
    {
    player.GetComponent<playerHP>()?.TakeDamage(damage);
    nextAttack = Time.time + attackCooldown;
    }
    }
    }
    public void TakeDamage(float amount)
    {
    health -= amount;
    if (health <= 0)
    Die();
    }
    void Die()
    {
    agent.enabled=false;
    GetComponent<Collider>().enabled=false;
    GameObject soundObject=new GameObject("DeathSound");
    AudioSource sound=soundObject.AddComponent<AudioSource>();
    sound.clip=audioSource.clip;
    sound.volume=audioSource.volume;
    sound.Play();
    Destroy(soundObject,sound.clip.length);
    FindFirstObjectByType<Wavemanager>().ZombieKilled();
    Destroy(gameObject);
    }
}
