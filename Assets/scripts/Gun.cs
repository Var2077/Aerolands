using UnityEngine;
using TMPro;
public class Gun : MonoBehaviour
{
public Camera playerCamera;
public TMP_Text ammoText;
public TMP_Text reloadText;
public AudioSource audioSource;
public AudioClip gunshotSound;
public AudioClip reloadSound;
public int maxAmmo = 30;
public float damage = 100f;
public float range = 100f;
public float fireRate = 0.2f;
private int ammo;
private float nextShot;
void Start()
{ammo = maxAmmo;
UpdateAmmo();
reloadText.gameObject.SetActive(false);
}
void Update()
{
if (ammo <= 0)
{reloadText.gameObject.SetActive(true);
if(Input.GetKeyDown(KeyCode.R))
{ammo = maxAmmo;
UpdateAmmo();
reloadText.gameObject.SetActive(false);
audioSource.PlayOneShot(reloadSound);
}
return;
}
if(Input.GetMouseButtonDown(0) && Time.time >= nextShot &&ammo > 0)
{
Shoot();
nextShot = Time.time + fireRate;
}
}
void Shoot()
{
ammo--; UpdateAmmo();
audioSource.PlayOneShot(gunshotSound);
RaycastHit hit;
if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward,out hit,range))
{
Zombiedata zombie = hit.collider.GetComponentInParent<Zombiedata>();
if (zombie != null)
zombie.TakeDamage(damage);
}
}
void UpdateAmmo()
{
    ammoText.text = "Ammo: "+ ammo;
}
}
