using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections; 

public class playerHP : MonoBehaviour
{
public float health = 100f;
public Slider healthBar;
public TMP_Text hpText;
public CanvasGroup damageEffect;
private float maxHealth;
private Coroutine damageRoutine;
public GameObject gameOvelPanel;
private bool isDead;
void Start()
{
maxHealth=health;
healthBar.maxValue=maxHealth;
healthBar.value=health;
UpdateHP();
damageEffect.alpha=0;
}
public void TakeDamage(float amount)
{
health-=amount;
health=Mathf.Clamp(health,0,maxHealth);
healthBar.value=health;
UpdateHP();
if(damageRoutine != null)
StopCoroutine(damageRoutine);
damageRoutine=StartCoroutine(DamageFlash());
if(health <=0 && !isDead)
{
isDead = true;
gameOvelPanel.SetActive(true);
Time.timeScale=0f;
Cursor.lockState=CursorLockMode.None;
Cursor.visible=true;
}
}
void UpdateHP()
{hpText.text = health.ToString("0");}
IEnumerator DamageFlash()
{
    damageEffect.alpha=0.7f;
    yield return new WaitForSeconds(0.2f);
    damageEffect.alpha = 0;
    damageRoutine = null;
}
}
