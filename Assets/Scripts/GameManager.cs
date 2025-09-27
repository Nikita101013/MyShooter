using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public float maxPlayerHP = 100f;
    public float playerHP = 100f;
    public Slider sliderHP;
    public GameObject losePanel;
    public bool gameOver = false;
    public Sounds sounds;
    public int maxBullets;
    public int bullets;
    public TextMeshProUGUI reloadText;
    public GameObject settingsPanel;
    public bool canShoot = true;
    public int killEnemies = 0;
    public TextMeshProUGUI enemiesText;
    public int maxEnemiesToWin = 30;
    public GameObject winPanel;
    private Image fillImage;
    void Start()
    {
        sliderHP.value = playerHP;
        losePanel.SetActive(false);
        gameOver = false;
        sounds = GameObject.FindObjectOfType<Sounds>();
        settingsPanel.SetActive(false);
        winPanel.SetActive(false);
        Time.timeScale = 1f;
        fillImage = sliderHP.transform.Find("Fill Area/Fill").GetComponent<Image>();
    }


    void Update()
    {

    }

    public void TakeDamage(float damage)
    {
        playerHP -= damage;
        sliderHP.value = playerHP;
        if (playerHP <= 0)
        {
            LoseGame();
            sounds.DieSound();
        }

        if (playerHP < maxPlayerHP * 0.4f)
        {
            fillImage.color = Color.red;
        }
        else
        {
            fillImage.color = Color.green;
        }
    }

    public void Heallochka()
    {
        playerHP = maxPlayerHP;
        sliderHP.value = playerHP;
        fillImage.color = Color.green;
    }


    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void LoseGame()
    {
        gameOver = true;
        losePanel.SetActive(true);
    }

    public void UpdateReloadText()
    {
        reloadText.text = maxBullets.ToString() + "/" + bullets.ToString();
    }

    public void KillEnemy()
    {
        killEnemies++;
        enemiesText.text = killEnemies.ToString() + "/" + maxEnemiesToWin.ToString();
        if (killEnemies >= maxEnemiesToWin)
        {
            Time.timeScale = 0;
            winPanel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
        canShoot = false;
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
        canShoot = true;
    }

}
