using Fungus;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerSingleton : MonoBehaviour
{
    public static GameManagerSingleton Instance;

    public int LoopNumber;

    public string PromDate;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        Debug.Log("Loaded");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoopNumber = 1;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnSceneLoaded(Scene loadedScene, LoadSceneMode mode)
    {
        Debug.Log("Scene Loaded: " + loadedScene.name);

        if (loadedScene.name == "Prom Scene")
        {
            Flowchart dateFlowchart = GameObject.Find("DateFlowchart").GetComponent<Flowchart>();

            dateFlowchart.SetStringVariable("DateName", PromDate);
        }
    }
}
