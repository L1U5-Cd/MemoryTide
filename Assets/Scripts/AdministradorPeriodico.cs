using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public class AdministradorPeriodico : MonoBehaviour
{
    public static AdministradorPeriodico Instancia { get; private set; }

    [Header("Referencias de la Interfaz")]
    public GameObject objetoVentanaUI;
    public GameObject fondoOscuro;
    public Image componenteFondoVentana;

    [Header("Slots disponibles en este diseño de ventana")]
    public Image[] slotsImagenes;
    public TextMeshProUGUI[] slotsTextos;

    [HideInInspector]
    public bool ventanaAbierta = false;

    void Awake()
    {
        if (Instancia == null) Instancia = this;
        else { Destroy(gameObject); return; }

        if (objetoVentanaUI != null) objetoVentanaUI.SetActive(false);
    }

    void Update()
    {
        if (ventanaAbierta && Keyboard.current != null)
        {
            bool presionoE = Keyboard.current.eKey.wasPressedThisFrame;
            bool presionoEscape = Keyboard.current.escapeKey.wasPressedThisFrame;

            if (presionoE || presionoEscape)
            {
                CerrarVentana();
            }
        }
    }

    public void AbrirVentana(Sprite diseñoFondo, Sprite[] imagenes, string[] textos)
    {
        ventanaAbierta = true;
        objetoVentanaUI.SetActive(true);
        if (fondoOscuro != null) fondoOscuro.SetActive(true);

        if (diseñoFondo != null && componenteFondoVentana != null)
            componenteFondoVentana.sprite = diseñoFondo;

        for (int i = 0; i < slotsImagenes.Length; i++)
        {
            bool tieneImagen = imagenes != null && i < imagenes.Length && imagenes[i] != null;
            slotsImagenes[i].gameObject.SetActive(tieneImagen);
            if (tieneImagen) slotsImagenes[i].sprite = imagenes[i];
        }

        for (int i = 0; i < slotsTextos.Length; i++)
        {
            bool tieneTexto = textos != null && i < textos.Length && !string.IsNullOrEmpty(textos[i]);
            slotsTextos[i].gameObject.SetActive(tieneTexto);
            if (tieneTexto) slotsTextos[i].text = textos[i];
        }
    }

    public void CerrarVentana()
    {
        ventanaAbierta = false;
        objetoVentanaUI.SetActive(false);
        if (fondoOscuro != null) fondoOscuro.SetActive(false);
    }
}