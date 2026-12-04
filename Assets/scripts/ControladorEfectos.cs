using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class coontroladorEfectos : MonoBehaviour
{
    public static coontroladorEfectos Instance;

    [Header("Referencias")]
    [SerializeField] private RawImage rawImageScanlines;
    [SerializeField] private RawImage rawImagePantallaCRT; // Pantalla_CRT con RawImage y Material_CRT
    [SerializeField] private RenderTexture rtCRT;          // Asigna aquí RT_CRT
    [SerializeField] private Camera camaraCRT;             // Opcional: si lo dejas vacío usa Camera.main
    [SerializeField] private Image imagenVineta;
    [SerializeField] private Material materialCRT;       // Mantenido por compatibilidad en el Inspector
    [SerializeField] private TextMeshProUGUI textoAviso;

    [Header("Teclas de Control")]
    [SerializeField] private KeyCode teclaScanlines = KeyCode.F6;
    [SerializeField] private KeyCode teclaVineta = KeyCode.F7;
    [SerializeField] private KeyCode teclaAnimacionLineas = KeyCode.F8;

    [Header("Ajustes Generales")]
    [SerializeField] private int alturaCicloPixeles = 4;
    [SerializeField] private float duracionAviso = 2f;

    [Header("Ajustes de Efecto de Líneas (F8)")]
    [SerializeField] private float velocidadDesplazamiento = 0.25f;
    [SerializeField] private float opacidadBaseScanlines = 0.14f;
    [SerializeField] private float intensidadParpadeo = 0.015f;

    private bool scanlinesActivas = false;
    private bool vinetaActiva = false;
    private bool animacionLineasActiva = false;

    private int ultimaAlturaPantalla = -1;
    private Coroutine corrutinaAviso;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += AlCargarEscena;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        ResolverCamara();

        // Por defecto empiezan apagados (0) para evitar que arranque con CRT o "No cameras rendering"
        scanlinesActivas = PlayerPrefs.GetInt("Efecto_Scanlines", 0) == 1;
        vinetaActiva = PlayerPrefs.GetInt("Efecto_Vineta", 0) == 1;
        animacionLineasActiva = PlayerPrefs.GetInt("Efecto_AnimacionLineas", 0) == 1;

        AplicarEstados();
        AjustarEscalaExacta();

        if (textoAviso != null)
        {
            textoAviso.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
        }
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        ResolverCamara();
        AplicarEstados();
    }

    private void ResolverCamara()
    {
        if (camaraCRT == null)
        {
            camaraCRT = Camera.main;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(teclaScanlines))
        {
            AlternarScanlines();
        }
        if (Input.GetKeyDown(teclaVineta))
        {
            AlternarVineta();
        }
        if (Input.GetKeyDown(teclaAnimacionLineas))
        {
            AlternarAnimacionLineas();
        }

        if (Screen.height != ultimaAlturaPantalla)
        {
            AjustarEscalaExacta();
        }

        ActualizarAnimacionLineas();
    }

    private void ActualizarAnimacionLineas()
    {
        if (!scanlinesActivas || rawImageScanlines == null) return;

        if (animacionLineasActiva)
        {
            Rect rect = rawImageScanlines.uvRect;
            rect.y = (rect.y + Time.unscaledDeltaTime * velocidadDesplazamiento) % 1f;
            rawImageScanlines.uvRect = rect;

            Color c = rawImageScanlines.color;
            float parpadeo = Mathf.Sin(Time.unscaledTime * 35f) * intensidadParpadeo;
            c.a = Mathf.Clamp01(opacidadBaseScanlines + parpadeo);
            rawImageScanlines.color = c;
        }
        else
        {
            Rect rect = rawImageScanlines.uvRect;
            if (rect.y != 0f)
            {
                rect.y = 0f;
                rawImageScanlines.uvRect = rect;
            }

            Color c = rawImageScanlines.color;
            c.a = opacidadBaseScanlines;
            rawImageScanlines.color = c;
        }
    }

    private void AjustarEscalaExacta()
    {
        if (rawImageScanlines == null || alturaCicloPixeles <= 0) return;

        ultimaAlturaPantalla = Screen.height;
        float repeticionesExactas = (float)Screen.height / alturaCicloPixeles;
        Rect rect = rawImageScanlines.uvRect;
        rect.height = repeticionesExactas;
        rawImageScanlines.uvRect = rect;
    }

    public void AlternarScanlines()
    {
        scanlinesActivas = !scanlinesActivas;
        PlayerPrefs.SetInt("Efecto_Scanlines", scanlinesActivas ? 1 : 0);
        PlayerPrefs.Save();
        AplicarEstados();

        MostrarAviso(scanlinesActivas ? "Scanlines activadas" : "Scanlines desactivadas");
    }

    public void AlternarVineta()
    {
        vinetaActiva = !vinetaActiva;
        PlayerPrefs.SetInt("Efecto_Vineta", vinetaActiva ? 1 : 0);
        PlayerPrefs.Save();
        AplicarEstados();

        MostrarAviso(vinetaActiva ? "CRT activado" : "CRT desactivado");
    }

    public void AlternarAnimacionLineas()
    {
        animacionLineasActiva = !animacionLineasActiva;

        if (animacionLineasActiva && !scanlinesActivas)
        {
            scanlinesActivas = true;
            PlayerPrefs.SetInt("Efecto_Scanlines", 1);
            AplicarEstados();
        }

        PlayerPrefs.SetInt("Efecto_AnimacionLineas", animacionLineasActiva ? 1 : 0);
        PlayerPrefs.Save();

        MostrarAviso(animacionLineasActiva ? "Efecto de líneas activado" : "Efecto de líneas desactivado");
    }

    private void AplicarEstados()
    {
        ResolverCamara();

        if (rawImageScanlines != null)
        {
            rawImageScanlines.gameObject.SetActive(scanlinesActivas);
        }

        if (rawImagePantallaCRT != null)
        {
            rawImagePantallaCRT.gameObject.SetActive(vinetaActiva);

            if (vinetaActiva && rtCRT != null)
            {
                rawImagePantallaCRT.texture = rtCRT;
            }
        }

        if (camaraCRT != null)
        {
            if (vinetaActiva && rtCRT != null)
            {
                camaraCRT.targetTexture = rtCRT;
            }
            else if (camaraCRT.targetTexture == rtCRT)
            {
                camaraCRT.targetTexture = null;
            }
        }

        if (imagenVineta != null)
        {
            imagenVineta.gameObject.SetActive(vinetaActiva);
        }
    }

    private void MostrarAviso(string mensaje)
    {
        if (textoAviso == null) return;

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

        yield return new WaitForSecondsRealtime(duracionAviso);

        textoAviso.gameObject.SetActive(false);
        corrutinaAviso = null;
    }
}