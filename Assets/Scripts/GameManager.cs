using UnityEngine;
using System.Collections.Generic;
using TextMeshProGUI = TMPro.TextMeshProUGUI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject heartObject;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private GameObject[] GoodPrefabs;
    [SerializeField] private GameObject[] BadPrefabs;
    private List<GameObject> spawnedPrefabs;
    private List<int> indexOfUsedGoodPrefabs;
    private List<int> indexOfUsedBadPrefabs;
    int numberOfAbsorbedBadOnes;
    int numberOfBadOnes;
    int previousNumberOfBadOnes = 2;
    public Timer timer;
    [SerializeField] private TextMeshProGUI LoseText;
    Heart heart;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        heart = heartObject.GetComponent<Heart>();
        timer = GetComponent<Timer>();
        spawnedPrefabs = new List<GameObject>();
        indexOfUsedGoodPrefabs = new List<int>();
        indexOfUsedBadPrefabs = new List<int>();
        spawnPrefabs();
        timer.enabled = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(timer.TimerOver == true)
        {
            if(!heart.AGoodObjectWasDestroyed)
            {
                LoseText.text = "You Lose! because you didn't absorb any good object on time!";
                timer.enabled = false;
                return;
            }
            
            destroySpawnedPrefabs();
            heart.didCollideWithGoodObject = false;
            heart.AGoodObjectWasDestroyed = false;
            spawnPrefabs();
            timer.restartTimer(timer.gameTime);
            return;
        }
        else 
        {
            if(heart.isFadindAnObject == false)
            {
                if(allSpawnedPrefabsAreBad())
                {
                    if(spawnedPrefabs.Count == 8)
                    {
                        timer.enabled = false;
                        LoseText.text = "You Lose! because all objects are bad!";
                    }
                    else
                    {
                        destroySpawnedPrefabs();
                        heart.didCollideWithGoodObject = false;
                        heart.AGoodObjectWasDestroyed = false;
                        spawnPrefabs();
                        timer.restartTimer(timer.gameTime);
                    }
                }
            }
        }
    }
    void spawnPrefabs()
    {
        calculateNumberOfBadOnes();
        int numberOfRandomBadOnes = numberOfBadOnes;
        bool isBadOne = false;
        int randomNumber;
        foreach (Transform transform in spawnPoints)
        {
            Vector3 pos = transform.position;
                    pos.z = 0;
                    transform.position = pos;
            randomNumber = -1;
            if(numberOfRandomBadOnes > 0)
            {
                isBadOne = Random.value > 0.5f;
                if(isBadOne)
                {
                    while(indexOfUsedBadPrefabs.Contains(randomNumber) || randomNumber == -1)
                    {
                        randomNumber = Random.Range(0, BadPrefabs.Length);
                    }
                    indexOfUsedBadPrefabs.Add(randomNumber);
                    randomNumber = Random.Range(0, BadPrefabs.Length);
                    spawnedPrefabs.Add(Instantiate(
                        BadPrefabs[randomNumber], 
                        transform.position, 
                        Quaternion.identity));
                    numberOfRandomBadOnes--;
                }
                else{
                        while(indexOfUsedGoodPrefabs.Contains(randomNumber) || randomNumber == -1)
                        {
                            randomNumber = Random.Range(0, GoodPrefabs.Length);
                        } 
                        indexOfUsedGoodPrefabs.Add(randomNumber);
                    spawnedPrefabs.Add(Instantiate(
                        GoodPrefabs[randomNumber], 
                        transform.position, 
                        Quaternion.identity));
                }
            }
            else{
                    while(indexOfUsedGoodPrefabs.Contains(randomNumber) || randomNumber == -1)
                            {
                                randomNumber = Random.Range(0, GoodPrefabs.Length);
                            } 
                            indexOfUsedGoodPrefabs.Add(randomNumber);
                spawnedPrefabs.Add(Instantiate(
                    GoodPrefabs[randomNumber], 
                    transform.position, 
                    Quaternion.identity));
            }
        }
        indexOfUsedGoodPrefabs.Clear();
        indexOfUsedBadPrefabs.Clear();
    }
    void calculateNumberOfBadOnes()
    {
        numberOfBadOnes = previousNumberOfBadOnes + (numberOfAbsorbedBadOnes / 2);
        previousNumberOfBadOnes = numberOfBadOnes;
    }

    void destroySpawnedPrefabs()
    {
        foreach (GameObject prefab in spawnedPrefabs)
        {
            Destroy(prefab);
        }
        spawnedPrefabs.Clear();
    }

    bool allSpawnedPrefabsAreBad()
    {
        foreach (GameObject prefab in spawnedPrefabs)
        {
            if(prefab.CompareTag("Good"))
            {
                return false;
            }
        }
        return true;
    }
    public void NotifyObjectDestroyed(GameObject obj)
    {
        spawnedPrefabs.Remove(obj);
    }
    
}
