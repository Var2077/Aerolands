using UnityEngine;

public class playerHP : MonoBehaviour
{
public float health = 100f;
public void TakeDamage(float amount)
{
health -= amount;
if (health <= 0)
{
health = 0;
}
}
}
