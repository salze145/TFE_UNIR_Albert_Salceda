using TMPro;
using UnityEngine;

public class FPS: MonoBehaviour
{
    [SerializeField] private TMP_Text fpsTexto;
    [SerializeField] private float intervalo = 0.5f;

    private int frames;
    private float tiempo;

    // se ejecuta 60 veces por segundo
    private void Update()
    {
        frames++;
        tiempo += Time.unscaledDeltaTime;

        if (tiempo >= intervalo)
        {
            float fps = frames / tiempo;
            fpsTexto.text = $"{Mathf.RoundToInt(fps)} FPS";
            frames = 0;
            tiempo = 0f;
        }
    }
}
