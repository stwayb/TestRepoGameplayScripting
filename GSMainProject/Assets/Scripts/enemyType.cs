using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Enemies/Enemy Type")]
public class enemyType : ScriptableObject 
{
    public string enemyName;
    public float health;
    public float shield;
    public Sprite EnemyIcon; 
}