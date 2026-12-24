using UnityEngine;
using System.Collections;

public class Wavemanager : MonoBehaviour
{
public GameObject zombiePrefab;
public Transform player;
public Transform[] spawnPoints;
public TMPro.TMP_Text wavesText;
public TMPro.TMP_Text zombiesText;
public float spawnDelay=0.5f;
public float nextWaveDelay=5f;
private int stage=0;
private int zombiesToSpawn;
private int zombiesAlive;
private int zombiesLeftToSpawn;
void Start()
{StartCoroutine(StartNextWave());}
void UpdateUI()
{wavesText.text = "Wave: "+stage;
zombiesText.text = "Zombies: "+(zombiesAlive + zombiesLeftToSpawn);
}

IEnumerator StartNextWave()
{
stage++;
zombiesToSpawn=stage <=4 ? new int[] {10,20,35,50}[stage-1]:50+(stage-4)*15;
zombiesLeftToSpawn=zombiesToSpawn;
zombiesAlive = 0;
UpdateUI();
for(int i=0; i <zombiesToSpawn; i++)

{
Debug.Log("Spawning zombie number: "+(i+1));
SpawnZombie();
yield return new WaitForSeconds(spawnDelay);
}

}

void SpawnZombie()
{
Transform point=spawnPoints[Random.Range(0,spawnPoints.Length)];
GameObject zombie = Instantiate(zombiePrefab,point.position,point.rotation);
Debug.Log("Zombie Spawned total spawned this wave: " + (zombiesAlive + 1));
zombie.GetComponent<Zombiedata>().player=player;
zombiesAlive++;
zombiesLeftToSpawn--;
UpdateUI();
}
public void ZombieKilled()
{
zombiesAlive--;
UpdateUI();
if(zombiesAlive<=0 && zombiesLeftToSpawn<=0)
StartCoroutine(NextWave());
}
IEnumerator NextWave()
{
yield return new WaitForSeconds(nextWaveDelay);
StartCoroutine(StartNextWave());
}
}
