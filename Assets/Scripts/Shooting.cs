using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    public ParticleSystem fire;
    public float range = 100f;
    public float damage = 10f;
    public Camera mainCamera;
    public GameObject bulletEffectPrefab;
    private Sounds sounds;
    private GameManager gameManager;


    void Start()
    {
        sounds = GameObject.FindObjectOfType<Sounds>();
        gameManager = GameObject.FindObjectOfType<GameManager>();
    }


    void Update()
    {
        float vertical = Input.GetAxis("Vertical");
        if (Input.GetMouseButtonDown(0) && vertical == 0 && gameManager.bullets > 0 && gameManager.canShoot)
        {
            fire.Play();
            gameManager.bullets--;
            Debug.Log("Я потратил 1 патрон, У нас" + gameManager.bullets);
            gameManager.UpdateReloadText();
            Shoots();
            sounds.ShootSound();
        }
    }

    void Shoots()
    {
        RaycastHit hit;
        if (Physics.Raycast(mainCamera.transform.position, mainCamera.transform.forward, out hit, range))
        {
            Debug.Log(hit.transform.name);
            Target target = hit.transform.GetComponent<Target>();
            if (target != null)
            {
                target.TakeDamage(damage);
                sounds.DamageSound();
                Debug.Log("Минус 10 хпшек" + target.hp);
            }
            GameObject bulletEffect = Instantiate(bulletEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
            Destroy(bulletEffect, 2f);
        }
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(mainCamera.transform.position, mainCamera.transform.forward * 5);
    }
}
