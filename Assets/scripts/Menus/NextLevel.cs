using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class NextLevel : MonoBehaviour
{

    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {

           
            SiguienteNivel();

        }
    }


    public void SiguienteNivel()
    {
        Time.timeScale = 1f;
        // aqui tendré que comprobar que no sea el ultimo nivel. si lo fuera mostrariamos la última escena de victoria del juego!!
        int siguienteIndice = SceneManager.GetActiveScene().buildIndex + 1;
        if (siguienteIndice < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(siguienteIndice);
        }
        else
        {
            // DE MOMENTO VAMOS AL MENU
            SceneManager.LoadScene("MenuPrincipal");
        }
        
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

}
