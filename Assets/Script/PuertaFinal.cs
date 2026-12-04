
using System.Collections.Generic;
using UnityEngine;

public class PuertaFinal : MonoBehaviour
{
    [Header("Configuración")]
    public ControladorFinalNivel controlador;
    public string tagPermitido;

    private HashSet<Collider2D> jugadoresDentro =
        new HashSet<Collider2D>();

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.transform.root.CompareTag(tagPermitido))
            return;

        if (jugadoresDentro.Add(other))
        {
            if (jugadoresDentro.Count == 1)
                controlador.RegistrarEntrada(tagPermitido);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.transform.root.CompareTag(tagPermitido))
            return;

        if (jugadoresDentro.Remove(other))
        {
            if (jugadoresDentro.Count == 0)
                controlador.RegistrarSalida(tagPermitido);
        }
    }
}
