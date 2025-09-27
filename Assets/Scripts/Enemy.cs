using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Transform playerTransform;
    private float attackDistance = 7f;
    private float range = 7f;
    private GameManager gameManager;
    private bool canShoot = true;
    private Animator animator;
    private Vector3 direction;
    public Transform firePoint;
    private Transform hitPoint;
    public ParticleSystem fire;
    public Sounds sounds;
    private float rotationSpeed = 10f;
    public float reloadEnemyTime = 3f;


    void Start()
    {
        hitPoint = GameObject.Find("Player").transform.transform.Find("Hit Point");
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        animator = GetComponent<Animator>();
        sounds = GameObject.FindObjectOfType<Sounds>();

    }

    void Update()
    {
        float distance = Vector3.Distance(firePoint.position, hitPoint.position);
        direction = (hitPoint.position - firePoint.position).normalized;
        direction.y = 0;
        Quaternion rotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Lerp(transform.rotation, rotation, Time.deltaTime * rotationSpeed);
        if (distance < attackDistance && canShoot)
        {
            canShoot = false;
            animator.SetTrigger("Strelba");
            Debug.Log("Я тебя вижу");
            fire.Play();
            sounds.ShootSound();
            EnemyShooting();
        }
    }

    void EnemyShooting()
    {

        RaycastHit hit;
        if (Physics.Raycast(firePoint.position, direction, out hit, range))
        {
            if (hit.collider.CompareTag("Player"))
            {

                gameManager.TakeDamage(10f);
                sounds.DamageSound();
                StartCoroutine(ShootingPause());
            }
        }
    }

    IEnumerator ShootingPause()
    {
        Debug.Log("Дяденька енеми перезаряжается");
        yield return new WaitForSeconds(reloadEnemyTime);
        canShoot = true;
        Debug.Log("Я перезарядился, ура!");
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(firePoint.position, firePoint.position + direction * 5);
    }
}
