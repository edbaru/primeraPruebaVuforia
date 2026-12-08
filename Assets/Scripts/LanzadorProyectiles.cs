using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class LanzadorProyectiles : MonoBehaviour
{
    [SerializeField] GameObject prefabProyectil;
    [SerializeField] GameObject arma;
    [SerializeField] AudioSource sonidoDisparo;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip[] sonidoRecarga;
    [SerializeField] Transform salidaDisparo;
    [SerializeField] private ParticleSystem efectoDisparo;
    private Animator animator;
    private int balasActuales = 8;
    private bool intentandoRecargar = false;
    public static event Action<int> ActualizaHUD;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (JuegoSueloController.instanciaJuego == null || !JuegoSueloController.instanciaJuego.juegoActivo)
        {
            return;
        }

        Vector2 posicionPantalla;

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            if (balasActuales > 0)
            {
                posicionPantalla = Touchscreen.current.primaryTouch.position.ReadValue();

                Ray rayo = Camera.main.ScreenPointToRay(posicionPantalla);
                arma.transform.LookAt(rayo.GetPoint(10f));

                Vector3 posicionSalida = salidaDisparo.position;

                GameObject bala = Instantiate(prefabProyectil, posicionSalida, Quaternion.LookRotation(rayo.direction));
                Instantiate(efectoDisparo, salidaDisparo.position, salidaDisparo.rotation);

                Rigidbody rb = bala.GetComponent<Rigidbody>();
                rb.AddForce(rayo.direction * 100, ForceMode.Impulse);
                sonidoDisparo.Play();
                BalaDisparada();
            }
            else
            {
                if (intentandoRecargar == false)
                {
                    StartCoroutine(RecargarBalas());
                }
            }
        }
    }

    public void BalaDisparada()
    {
        balasActuales--;
        ActualizarHUD();
    }

    public void ActualizarHUD()
    {
        ActualizaHUD?.Invoke(balasActuales);
    }

    IEnumerator RecargarBalas()
    {
        // Evitar que se inicie otra recarga
        intentandoRecargar = true;

        // Bajar el arma
        animator.SetBool("intentandoRecargar", true);

        // Reproducir los cuatro sonidos consecutivamente
        foreach (AudioClip clip in sonidoRecarga)
        {
            audioSource.PlayOneShot(clip);
            yield return new WaitForSeconds(clip.length);
        }

        // Esperar 2 segundos adicionales
        yield return new WaitForSeconds(2f);

        // Recargar las balas
        balasActuales = 8;
        ActualizarHUD();

        // Subir el arma
        animator.SetBool("intentandoRecargar", false);

        // Permitir volver a recargar
        intentandoRecargar = false;
    }
}