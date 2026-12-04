using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class InGameUIController: MonoBehaviour
{

    public GameObject healthContainer;
    public GameObject ammoContainer;
    public TMP_Text scoreText;

    public static int score = 0;

    private int health = 0;
    private int ammoCount = 0;
    private GameObject player;
    private PlayerController playerController;

    void Start()
    {
        score = 0; // Reset score per level
        player = GameObject.Find("Player");
        if (player != null) playerController = player.GetComponent<PlayerController>();
    }

    void Update()
    {
        UpdatePlayerInfo();

        if (healthContainer != null && healthContainer.transform.childCount != health) MaintainHealthMeter();
        if (ammoContainer != null && ammoContainer.activeSelf) MaintainAmmoCountMeter();

        ShowAmmoCount();
        UpdateScoreDisplay();
    }

    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    public static void AddScore(int amount)
    {
        score += amount;
    }

    public static void SaveScoreIfBest()
    {
        int best = PlayerPrefs.GetInt("BestScore", 0);
        if (score > best)
        {
            PlayerPrefs.SetInt("BestScore", score);
            PlayerPrefs.Save();
        }
    }

    private void ShowAmmoCount()
    { 
        if (playerController.currentPlayerState.Equals(PlayerController.PlayerStates.WITHGUN)) 
            ammoContainer.SetActive(true);
        else 
            ammoContainer.SetActive(false);
    }

    private void MaintainHealthMeter()
    {
        for (int i = 0; i < 3; i++)
        {
            healthContainer
                .transform
                .GetChild(i)
                .gameObject
                .SetActive((i + 1 <= health));
        }
    }

    private void MaintainAmmoCountMeter()
    {
        TMP_Text text = ammoContainer.transform.GetChild(1).GetComponent<TMP_Text>();
        text.text = ammoCount.ToString();
    }

    private void UpdatePlayerInfo()
    {
        health = playerController.playerHealth;
        ammoCount = playerController.currentAmmoCount;
    }

}
