using UnityEngine;
using System.Collections;

public class ModoAuto : MonoBehaviour
{
    //Bloque de variables
    public GameObject[] bloquesColores;
    public GameObject botonesManual;
    private bool flag;

    //Corrutina
    private IEnumerator CorrutinaRotarAutomatico()
    {
        CambiarARojo();
        yield return new WaitForSeconds(2.5f);
        CambiarAAmarillo();
        yield return new WaitForSeconds(2.5f);
        CambiarAVerde();
        yield return new WaitForSeconds(2.5f);
        //cambio el flag para poder volver a entrar a la condición
        flag = false;
        RotarAutomatico();
    }

    //Función que llama a la corrutina
    public void RotarAutomatico()
    {
        //compruebo el flag
        if (flag == false)
        {
            //cambio el flag para evitar entradas repetidas
            flag = true;
            StartCoroutine(CorrutinaRotarAutomatico());
        }
    }

    //Botón AUTO: esconde los botones manuales y arranca el automático
    public void ActivarModoAuto()
    {
        botonesManual.SetActive(false);
        RotarAutomatico();
    }

    //Botón MODO MANUAL: para el automático, pone rojo y muestra solo el botón amarillo
    public void ActivarModoManual()
    {
        StopAllCoroutines();
        flag = false;
        CambiarARojo();
        botonesManual.SetActive(true);
        //dentro del grupo: 0 = Rojo, 1 = Amarillo, 2 = Verde
        botonesManual.transform.GetChild(0).gameObject.SetActive(false);
        botonesManual.transform.GetChild(1).gameObject.SetActive(true);
        botonesManual.transform.GetChild(2).gameObject.SetActive(false);
    }

    public void CambiarARojo()
    {
        bloquesColores[0].SetActive(true);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(false);
    }

    public void CambiarAAmarillo()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(true);
        bloquesColores[2].SetActive(false);
    }

    public void CambiarAVerde()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(true);
    }
}