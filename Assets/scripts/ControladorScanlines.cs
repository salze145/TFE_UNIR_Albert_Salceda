using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class ControlScanlines : MonoBehaviour
{
    public static ControlScanlines Instance;

    [Header("Referencias")]
    [SerializeField] private RawImage rawImageScanlines;
    [SerializeField] private TextMeshProUGUI textoAviso; 

    [Header("Controles y Ajustes")]
    [SerializeField] private KeyCode teclaAlternar = KeyCode.F6;
    [SerializeField] private int alturaCicloPixeles = 4;
    [SerializeField] private float duracionAviso = 2f;

    private bool activado = true;
    private int ultimaAlturaPantalla = -1;
    private Coroutine corrutinaAviso;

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
            return;
        }

        activado = PlayerPrefs.GetInt("ScanlinesActivadas", 1) == 1;
        AplicarEstado();
        AjustarEscalaExacta();

        if (textoAviso != null)
        {
            textoAviso.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(teclaAlternar))
        {
            AlternarScanlines();
        }

        if (Screen.height != ultimaAlturaPantalla)
        {
            AjustarEscalaExacta();
        }
    }

    private void AjustarEscalaExacta()
    {
        if (rawImageScanlines == null || alturaCicloPixeles <= 0) return;

        ultimaAlturaPantalla = Screen.height;
        float repeticionesExactas = (float)Screen.height / alturaCicloPixeles;
        rawImageScanlines.uvRect = new Rect(0f, 0f, 1f, repeticionesExactas);
    }

    public void AlternarScanlines()
    {
        activado = !activado;
        PlayerPrefs.SetInt("ScanlinesActivadas", activado ? 1 : 0);
        PlayerPrefs.Save();
        AplicarEstado();

        // Mostrar el aviso temporal en pantalla
        MostrarAviso(activado ? "Scanlines activadas" : "Scanlines desactivadas");
    }

    private void AplicarEstado()
    {
        if (rawImageScanlines != null)
        {
            rawImageScanlines.gameObject.SetActive(activado);
        }
    }

    private void MostrarAviso(string mensaje)
    {
        if (textoAviso == null) return;

        // Si ya hay aviso en pantalla, reiniciamos su cuenta atrass
        if (corrutinaAviso != null)
        {
            StopCoroutine(corrutinaAviso);
        }

        corrutinaAviso = StartCoroutine(RutinaMostrarAviso(mensaje));
    }

    private IEnumerator RutinaMostrarAviso(string mensaje)
    {
        textoAviso.text = mensaje;
        textoAviso.gameObject.SetActive(true);

        // Usamos Realtime para que el aviso también desaparezca si el juego está en pausa (Time.timeScale = 0)
        yield return new WaitForSecondsRealtime(duracionAviso);

        textoAviso.gameObject.SetActive(false);
        corrutinaAviso = null;
    }
}