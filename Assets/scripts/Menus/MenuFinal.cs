using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuFinal : MonoBehaviour

{
  
    
    // activa el panel de creditos y desactiva el de cómo jugar por si acaso para evitar solapamiento
    public void Creditos()
    {
        //créditos finales del juego y agradecimientos
        
      
    }


    // Update is called once per frame
    public void Salir()
    {
        // sale del juego, sólo funciona en el ejecutable del juego, no desde el unity
        Application.Quit();
    }
}
