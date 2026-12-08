using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class JuegoSueloController : MonoBehaviour
{
    /*
     * Cosas que faltan por hacer:
     * Efectos visuales cuando se dispara y cuando golpea un objeto
     */
    [SerializeField] GameObject prefabEnemigo;
    [SerializeField] GameObject prefabAmigo;
    [SerializeField] TextMeshProUGUI textoVidas;
    [SerializeField] TextMeshProUGUI textoBalas;
    [SerializeField] TextMeshProUGUI textoPuntos;
    [SerializeField] GameObject panelFinJuego;
    [SerializeField] TextMeshProUGUI textoPuntosFinJuego;
    public bool juegoActivo = false;
    private float rangoSpawn = 1.0f;
    private float alturaBolaCae = 3f;
    private int puntuacion = 0;
    private int vidas = 5;
    private bool juegoTerminado;
    public static JuegoSueloController instanciaJuego;

    void Start()
    {
        LanzadorProyectiles.ActualizaHUD += OnActualizarHUD;
    }

    private void Awake()
    {
        if (instanciaJuego == null)
        {
            instanciaJuego = this;
        }
    }

    public void IniciaJuego()
    {
        if (!juegoActivo && !juegoTerminado)
        {
            juegoActivo = true;
            StartCoroutine(GenerarObjetos());
        }
    }
    IEnumerator GenerarObjetos()
    {
        while (juegoActivo)
        {
            yield return new WaitForSeconds(1);

            GameObject prefabInstanciar = (UnityEngine.Random.value > 0.3f) ? prefabEnemigo : prefabAmigo;

            Vector3 posicionAleatoria = transform.position + new Vector3(UnityEngine.Random.Range(-rangoSpawn, rangoSpawn), alturaBolaCae, 3.0f);

            Instantiate(prefabInstanciar, posicionAleatoria, Quaternion.identity, transform);
        }
    }

    public void ChoqueSueloEnemigo()
    {
        if (juegoTerminado)
        {
            return;
        }

        vidas--;
        textoVidas.text = "Vidas: " + vidas;
        if (vidas <= 0)
        {
            juegoTerminado = true;
            juegoActivo = false;
            StopAllCoroutines();
            panelFinJuego.SetActive(true);
            textoPuntosFinJuego.text = "Puntuacion: " + puntuacion;
        }
    }
    public void ChoqueSueloAmigo()
    {
        if (juegoTerminado)
        {
            return;
        }

        puntuacion++;
        textoPuntos.text = "Puntuacion: " + puntuacion;
    }

    public void SalirJuego()
    {
        juegoActivo = false;
        StopAllCoroutines();
        Application.Quit();
    }

    public void OnActualizarHUD(int balas)
    {
        textoBalas.text = "Balas: " + balas + "/8";
    }

    void OnDisable()
    {
        LanzadorProyectiles.ActualizaHUD -= OnActualizarHUD;
    }
}