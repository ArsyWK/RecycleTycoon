using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Collections;
using Unity.Mathematics;
using NUnit.Framework.Constraints;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;

public class Env_manager : MonoBehaviour
{
    public int sceneIndex=0;
    public Camera cam;
    public bool inBoost;
    public static Env_manager instance;
    public GameObject currentDragTrash;//currently dragged trash
    private float accumulatedPopUpTrash;
    private float maximumAccumulatedPopUpTrash = 30f;
    public List<GameObject> trashPrefab;//used for prefab, trash[0] = plastic, trash[1] = metal, trash[2] = glass, trash[3] = paper
    public List<GameObject> trashObjectPool; //for reusing asset instead of deleting it
    public List<GameObject> currentlyActiveTrash; //currenctly active popped up trash that can be dragged
    public List<GameObject> trashSpawnPoint; //for spawn point of trash, elements is rect then get the offsetXandY
    private bool spawnScheduled = false;
    private float spawnCooldown = 5f;
    private float spawnInterval = 2f;
    [SerializeField]private Dictionary<sceneState, Vector3> scenePosition = new Dictionary<sceneState, Vector3>()
    {
        {sceneState.onGameScene, new Vector3(0f, 0, -10)},
        {sceneState.onTrashBuyer, new Vector3(5.6f,0,-10)},
        {sceneState.onRecycleScene, new Vector3(11.3f,0,-10)}
    };
    
    [SerializeField]private List<sceneState> sceneOrder = new List<sceneState>()
    {
        sceneState.onGameScene,  
        sceneState.onTrashBuyer,
        sceneState.onRecycleScene      
    };
    void Update()
    {
        if (sceneIndex > 2) sceneIndex = 2;
        if (sceneIndex < 0) sceneIndex = 0;
        OnSceneLoaded();
        // print(GameState.instance.state);
        // print(GameState.instance.sceneState);

    }
    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
        addingObjectPool();
    }
    private void Start()
    {
        cam = Camera.main;
        StartCoroutine(CallRandomTrash());
        

    }
    private void addingObjectPool()
    {

        for (int i = 0; i < 20; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, trashPrefab.Count);
            var trash = Instantiate(trashPrefab[randomIndex]);
            trash.SetActive(false);
            trashObjectPool.Add(trash);
        }
    }

    private void spawnRandomTrashPool()
    {
        int randomIndex = UnityEngine.Random.Range(0, trashSpawnPoint.Count);
        var trashList = trashSpawnPoint[randomIndex];
        var spriteRenderer = trashList.GetComponent<SpriteRenderer>();
        var size = spriteRenderer.size;

        float offsetX = UnityEngine.Random.Range(-size.x / 2, size.x / 2);
        float offsetY = UnityEngine.Random.Range(-size.y / 2, size.y / 2);
        Vector3 localOffset = new Vector3(offsetX, offsetY, 0);
        Vector3 spawnPosition = trashList.transform.TransformPoint(localOffset);




        int randomTrash = UnityEngine.Random.Range(0, trashObjectPool.Count);
        var poolToActive = trashObjectPool[randomTrash];
        poolToActive.GetComponent<Trash>().isInBin = false;
        poolToActive.gameObject.SetActive(true);
        trashObjectPool.Remove(poolToActive);
        poolToActive.transform.position = spawnPosition;
        poolToActive.transform.rotation = Quaternion.identity;
        currentlyActiveTrash.Add(poolToActive);


    }

    void OnSceneLoaded()
    {
       
        foreach (var worker in Worker_manager.instance.activeWorker)
        {
            worker.SetActive(sceneIndex!=0);    
        }
        
    
    }
    public IEnumerator CallRandomTrash()
    {
        if (GameState.instance.sceneState == sceneState.onGameScene &&
        (GameState.instance.state == gameState.Playing))
        {
            accumulatedPopUpTrash = trashObjectPool.Count;
            spawnCooldown -= Time.deltaTime;
            if (spawnCooldown <= 0f && currentlyActiveTrash.Count < 20)
            {
                spawnRandomTrashPool();
                spawnCooldown = spawnInterval;
            }
            gameOverDetect();
            // print("isRunning");

        }
        if (!(GameState.instance.sceneState == sceneState.onGameScene)) WipeTrash();

        yield return null;
        StartCoroutine(CallRandomTrash());
    }
    public void WipeTrash()
    {
        
            currentlyActiveTrash.ForEach(obj =>
            {
                trashObjectPool.Add(obj);
                obj.gameObject.SetActive(false);
            });
            currentlyActiveTrash.Clear();
        

    }
    public void gameOverDetect()
    {
        if (accumulatedPopUpTrash == maximumAccumulatedPopUpTrash)
        {
            this.BroadcastMessage("Gameover");
        }
    }
    #region swiping
        public void MoveScene(bool toRight)
            {
                int direction = toRight ? sceneIndex++ :  sceneIndex--;
                if (sceneIndex < 0 || sceneIndex > 2)
                return;

                var newState = sceneOrder[sceneIndex];
                var targetPosition = scenePosition[newState];

                cam.transform.DOMove(targetPosition, 1f);
                GameState.instance.sceneState = newState;
            }
    #endregion
}
