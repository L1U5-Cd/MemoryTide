using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GestorTransicionEscena : MonoBehaviour
{
    public static GestorTransicionEscena Instancia { get; private set; }
    public static string proximoPuntoSpawn = "";

    [Header("Panel negro de fundido (con CanvasGroup)")]
    public CanvasGroup panelFundido;
    public float duracionFundido = 0.5f;

    void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
            DontDestroyOnLoad(gameObject);
            if (panelFundido != null)
            {
                panelFundido.alpha = 0f;
                panelFundido.blocksRaycasts = false;
            }   
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void IrAEscena(string nombreEscena, string idPuntoSpawn)
    {
        proximoPuntoSpawn = idPuntoSpawn;
        StartCoroutine(TransicionCorrutina(nombreEscena));
    }

    private IEnumerator TransicionCorrutina(string nombreEscena)
    {
        yield return StartCoroutine(Fundir(1f));
        yield return SceneManager.LoadSceneAsync(nombreEscena);
        yield return StartCoroutine(Fundir(0f));
    }

    private IEnumerator Fundir(float alphaObjetivo)
    {
        panelFundido.blocksRaycasts = true;
        float alphaInicial = panelFundido.alpha;
        float tiempo = 0f;
        while (tiempo < duracionFundido)
        {
            tiempo += Time.deltaTime;
            panelFundido.alpha = Mathf.Lerp(alphaInicial, alphaObjetivo, tiempo / duracionFundido);
            yield return null;
        }
        panelFundido.alpha = alphaObjetivo;
        panelFundido.blocksRaycasts = alphaObjetivo > 0;
    }
}