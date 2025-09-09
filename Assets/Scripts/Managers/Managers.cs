using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Managers : MonoBehaviour
{
    static Managers _instance;

    InputManager     _inputManager    = new InputManager();
    ResourceManager  _resourceManager = new ResourceManager();
    UIManager        _uiManager       = new UIManager();
    SceneManagerEx   _sceneManager    = new SceneManagerEx();
    DataManager      _dataMnager      = new DataManager();
    BlockManager     _blockManager = new BlockManager();   
    SoundManager     _soundManager = new SoundManager();

    public static Managers          Instance { get { Init(); return _instance; } }
    public static InputManager      InputManager     { get { return Instance._inputManager; } }
    public static ResourceManager   ResourceManager  { get { return Instance._resourceManager; } }
    public static UIManager         UIManager { get { return Instance._uiManager; } }
    public static SceneManagerEx    SceneManagerEx { get { return Instance._sceneManager; } }
    public static DataManager       DataManager { get { return Instance._dataMnager; } }
    public static BlockManager      BlockManager { get { return Instance._blockManager; } }
    public static SoundManager      SoundManager { get { return Instance._soundManager; } }
    

    void Start()
    {
        Init();
    }

    void Update()
    {
        _inputManager.OnUpdate();
    }

    static void Init()
    {
        if (_instance == null)
        {
            GameObject go = GameObject.Find("Managers");

            if (go == null)
            {
                go = new GameObject { name = "Managers" };
                go.AddComponent<Managers>();
            }

            DontDestroyOnLoad(go);
            _instance = go.GetComponent<Managers>();

            _instance._dataMnager.Init();
            
        }
    }
}
