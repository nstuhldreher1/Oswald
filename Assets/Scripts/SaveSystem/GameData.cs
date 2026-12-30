using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameData
{
    public Vector2 playerPosition;
    public int playerHealth;
    public int playerAttack;
    public int playerSpeed;
    public int maxPlayerHealth;
    public int experienceToNextLevel;
    public int playerLevel;
    public int playerExperience;
    public int playerGold;
    public Weapons equippedWeapon;
}