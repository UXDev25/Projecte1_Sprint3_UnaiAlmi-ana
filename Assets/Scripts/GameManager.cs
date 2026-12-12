using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Parameters")]
    [SerializeField] private float secondsToBattle = 2;

    [Header("Music clips")]
    //MUSIC
    public AudioClip menuMusic;
    public AudioClip selectMusic;
    public AudioClip finalMusic;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start() => AudioManager.Instance.PlayMusic(menuMusic);

    private void OnEnable()
    {
        GameEvents.OnAllThingsSelected += OnAllThingsSelected;
    }

    void OnDisable()
    {
        GameEvents.OnAllThingsSelected -= OnAllThingsSelected;
    }
    private void OnAllThingsSelected() => StartCoroutine(ChangeToBattleRoutine());

    private IEnumerator ChangeToBattleRoutine() 
    {
        yield return new WaitForSeconds(secondsToBattle);
        TransitionManager.Instance.LoadBattleScene();
    }
}
