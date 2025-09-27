using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Target : MonoBehaviour
{
    public float hp = 50f;
    public Slider sliderEnemyHP;
    private Animator animator;
    private Sounds sounds;
    private GameManager gameManager;
    void Start()
    {
        sliderEnemyHP.value = hp;
        animator = GetComponent<Animator>();
        sounds = GameObject.FindObjectOfType<Sounds>();
        gameManager = GameObject.FindObjectOfType<GameManager>();
    }

    public void TakeDamage(float damage)
    {
        hp -= damage;
        sliderEnemyHP.value = hp;
        if (hp <= 0)
        {
            Invoke("Die", 2f);
            animator.SetTrigger("Die");
            sounds.DieSound();
            gameManager.KillEnemy();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
    
    
}
