
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ControladorFinalNivel : MonoBehaviour
{
    [Header("Siguiente nivel")]
    public string siguienteEscena = "Nivel3";

    private bool aldenDentro = false;
    private bool cedricDentro = false;
    private bool cambiandoNivel = false;

    private string mensaje = "¡Encuentren sus respectivas puertas!";
    private GUIStyle estilo;

    public void RegistrarEntrada(string jugador)
    {
        if (cambiandoNivel) return;

        if (jugador == "Alden")
        {
            aldenDentro = true;
            Debug.Log("Alden llegó a la puerta roja.");
        }

        if (jugador == "Cedric")
        {
            cedricDentro = true;
            Debug.Log("Cedric llegó a la puerta azul.");
        }

        ComprobarFinalizacion();
    }

    public void RegistrarSalida(string jugador)
    {
        if (cambiandoNivel) return;

        if (jugador == "Alden")
            aldenDentro = false;

        if (jugador == "Cedric")
            cedricDentro = false;

        mensaje = "¡Ambos deben permanecer en sus puertas!";
    }

    private void ComprobarFinalizacion()
    {
        if (aldenDentro && cedricDentro)
        {
            cambiandoNivel = true;

            mensaje = "¡NIVEL SUPERADO!\nAlden y Cedric escaparon juntos.\nCargando siguiente nivel...";

            Debug.Log("¡Ambos jugadores completaron el nivel!");

            StartCoroutine(CargarSiguienteNivel());
        }
        else if (aldenDentro)
        {
            mensaje = "¡ALDEN HA LLEGADO!\nEsperando a Cedric...";
        }
        else if (cedricDentro)
        {
            mensaje = "¡CEDRIC HA LLEGADO!\nEsperando a Alden...";
        }
    }

    private IEnumerator CargarSiguienteNivel()
    {
        yield return new WaitForSecondsRealtime(2.5f);

        SceneManager.LoadScene(siguienteEscena);
    }

    private void OnGUI()
    {
        if (string.IsNullOrEmpty(mensaje)) return;

        if (estilo == null)
        {
            estilo = new GUIStyle(GUI.skin.box);
            estilo.fontSize = 25;
            estilo.fontStyle = FontStyle.Bold;
            estilo.alignment = TextAnchor.MiddleCenter;
            estilo.wordWrap = true;
            estilo.normal.textColor = Color.white;
        }

        float ancho = Mathf.Min(650f, Screen.width - 30f);
        float alto = 115f;

        Rect panel = new Rect(
            (Screen.width - ancho) / 2f,
            35f,
            ancho,
            alto
        );

        GUI.Box(panel, mensaje, estilo);
    }
}
