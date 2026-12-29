using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TransitionManager : MonoBehaviour
{
    public static TransitionManager Instance;

    // -- SceneNames
    public const string START_MENU_SCENE = "StartMenu";
    public const string GAME_SCENE = "SelectScreen";

    public const string BATTLE_SCENE = "BattleScene";

    // -- Components
    [SerializeField] private Slider progressSlider;
    [SerializeField] private GameObject transitionItem;

    // -- Load time
    [SerializeField] private float animationWaitTime = 0.5f;
    [SerializeField] private float initialProgressTime = 1f;
    private bool failedLoad = false;

    private Animator transitionAnimator;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Init();
        DontDestroyOnLoad(gameObject);
    }

    void Init()
    {
        failedLoad = false;
        transitionAnimator = transitionItem.GetComponent<Animator>();
    }

    private void OnEnable()
    {
        GameEvents.OnLoadBattleFailed += OnLoadBattleFailed;
    }
    private void OnDisable()
    {
        GameEvents.OnLoadBattleFailed -= OnLoadBattleFailed;
    }


    // -- Scene Loading
    public void LoadScene(string sceneName, AudioClip musicPlayed)
    {
        Time.timeScale = 1f;
        StartCoroutine(LoadRoutine(sceneName, musicPlayed));
    }

    private IEnumerator LoadRoutine(string sceneName, AudioClip musicPlayed)
    {
        transitionItem.SetActive(true);
        transitionAnimator.SetBool("HasLoaded", false);
        yield return new WaitForSeconds(animationWaitTime);

        progressSlider.gameObject.SetActive(true);

        UpgradeProgressValue(0f);
        yield return new WaitForSeconds(initialProgressTime);
        var sceneAsync = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);

        while (!sceneAsync.isDone)
        {
            UpgradeProgressValue(sceneAsync.progress);
            yield return null;
        }
        UpgradeProgressValue(1);
        progressSlider.gameObject.SetActive(false);
        transitionAnimator.SetBool("HasLoaded", true);


        // FIRST AUDIO PLAYED ON SCENE (its here to make sure its played after loading screen)
        AudioManager.Instance.StopMusic();
        AudioManager.Instance.PlayMusic(musicPlayed);

        if (failedLoad) 
        {
            AudioManager.Instance.PlaySound(GameManager.Instance.errorSfx);
            failedLoad = false;
        } 
        yield return new WaitForSeconds(animationWaitTime);
        transitionAnimator.SetBool("HasLoaded", false);
        transitionItem.SetActive(false);
    }

    
    void UpgradeProgressValue(float progressValue) => progressSlider.value = progressValue;


    private void OnLoadBattleFailed() => failedLoad = true;
    public void LoadGameScene() => LoadScene(GAME_SCENE, GameManager.Instance.selectMusic);
    public void LoadBattleScene() => LoadScene(BATTLE_SCENE, GameManager.Instance.finalMusic);
    public void LoadMenuScene() => LoadScene(START_MENU_SCENE, GameManager.Instance.menuMusic);
    public void ExitGame() => Application.Quit();


    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1f;
    }

    
}
