using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Parameters")]
    [SerializeField] private float secondsToBattle = 2;
    [SerializeField] private float secondsInBattle = 8;
    [SerializeField] private float secondsToStart = 1;
    public float JotaroDespawnSeconds = 1;

    [Header("Music clips")]
    //MUSIC
    public AudioClip menuMusic;
    public AudioClip selectMusic;
    public AudioClip finalMusic;

    [Header("Sfx Clips")]
    public AudioClip errorSfx;
    public AudioClip jotaroInitTalk;
    public AudioClip menuSpark;
    public AudioClip selectCharacter;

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

    private void Start() 
    {
        AudioManager.Instance.PlayMusic(menuMusic);
        StartCoroutine(StartSoundRoutine());
    } 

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
        yield return new WaitForSeconds(secondsInBattle);
        GameEvents.LoadBattleFailed();
        TransitionManager.Instance.LoadMenuScene();
    }

    public IEnumerator StartSoundRoutine()
    {
        yield return new WaitForSeconds(secondsToStart);
        AudioManager.Instance.PlaySound(jotaroInitTalk);
        AudioManager.Instance.PlaySound(menuSpark);
    }

}
