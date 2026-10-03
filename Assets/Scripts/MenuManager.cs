using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public class MenuManager : MonoBehaviour
{
    [Tooltip("Debe coincidir exactamente con el nombre del archivo de tu escena de juego")]
    public string nombreEscenaJuego = "SampleScene";

    public void JugarPartida()
    {
        SceneManager.LoadScene(nombreEscenaJuego);
    }

    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();

#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#endif
    }

    // ---- Esta parte SOLO existe en el editor, nunca en el build final ----
#if UNITY_EDITOR
    [InitializeOnLoad]
    private static class ForzarEscenaDeInicio
    {
        static ForzarEscenaDeInicio()
        {
            // Ajusta esta ruta si guardaste la escena en otra carpeta
            string rutaEscenaMenu = "Assets/Scenes/MenuPrincipal.unity";

            SceneAsset escenaMenu = AssetDatabase.LoadAssetAtPath<SceneAsset>(rutaEscenaMenu);

            if (escenaMenu != null)
            {
                EditorSceneManager.playModeStartScene = escenaMenu;
            }
            else
            {
                Debug.LogWarning("No se encontró la escena en: " + rutaEscenaMenu + ". Revisa la ruta.");
            }
        }
    }
#endif
}