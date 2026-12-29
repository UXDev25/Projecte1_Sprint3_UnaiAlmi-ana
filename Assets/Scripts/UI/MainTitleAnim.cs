using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MainTitleAnim : MonoBehaviour
{
    Material mat;
    private static readonly int EmissionId = Shader.PropertyToID("_Emission");
    [SerializeField] private GameObject mainDeco;
    private float colorValue = 1;
    [SerializeField] private float lerpSpeed = 1f;
    void Start()
    {
        mat = GetComponent<Image>().material;
        mat.SetColor(EmissionId, Color.HSVToRGB(0, 0, colorValue));
    }

    public void SetEmissionToZero()
    {
        StartCoroutine(FadeEmissionCoroutine());
        mainDeco.SetActive(true);
    }

    private IEnumerator FadeEmissionCoroutine()
    {
        while (colorValue > 0f)
        {
            colorValue = Mathf.MoveTowards(colorValue, 0f, lerpSpeed * Time.deltaTime);
            mat.SetColor(EmissionId, Color.HSVToRGB(0, 0, colorValue));
            yield return null;
        }

        colorValue = 0f;
    }
}
