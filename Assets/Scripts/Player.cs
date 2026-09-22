using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControladorJugador : MonoBehaviour
{
    [Header("Configuración de Velocidad")]
    public float velocidadCaminar = 4f;
    public float velocidadCorrer = 7f;

    [Header("Tiempo de Espera para Reposo")]
    [Tooltip("Segundos que espera el personaje antes de volver a la animación Repose")]
    public float tiempoEsperaReposo = 0.5f;

    private float velocidadActual;
    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 entradaMovimiento;
    private bool quiereCorrer = false;
    private Coroutine corrutinaEspera;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        velocidadActual = velocidadCaminar;

        // CORRECCIÓN VISUAL CRUCIAL POR CÓDIGO:
        // Asegura que el Rigidbody2D use interpolación física para eliminar el jittering
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    public void OnMove(InputValue value)
    {
        entradaMovimiento = value.Get<Vector2>();
    }

    void Update()
    {
        // Leer el Shift Izquierdo de forma continua
        if (Keyboard.current != null)
        {
            quiereCorrer = Keyboard.current.leftShiftKey.isPressed;
        }

        // 1. Si el usuario se ESTÁ MOVIENDO
        if (entradaMovimiento.sqrMagnitude > 0.01f) // Cambiado a 0.01f para evitar errores de precisión decimal
        {
            if (corrutinaEspera != null)
            {
                StopCoroutine(corrutinaEspera);
                corrutinaEspera = null;
            }

            animator.SetFloat("moveX", entradaMovimiento.x);
            animator.SetFloat("moveY", entradaMovimiento.y);
            animator.SetBool("isWalking", true);

            if (quiereCorrer)
            {
                velocidadActual = velocidadCorrer;
                animator.SetBool("isRunning", true);
            }
            else
            {
                velocidadActual = velocidadCaminar;
                animator.SetBool("isRunning", false);
            }
        }
        // 2. Si el usuario SE DETUVO
        else
        {
            velocidadActual = 0f;
            animator.SetBool("isRunning", false);

            if (corrutinaEspera == null && gameObject.activeInHierarchy)
            {
                corrutinaEspera = StartCoroutine(EsperarParaReposo());
            }
        }
    }

    IEnumerator EsperarParaReposo()
    {
        yield return new WaitForSeconds(tiempoEsperaReposo);
        animator.SetBool("isWalking", false);
        corrutinaEspera = null;
    }

    void FixedUpdate()
    {
        // CORRECCIÓN DE MOVIMIENTO:
        // 1. Al usar rb.MovePosition se debe usar la dirección normalizada AQUÍ para no romper la física.
        // 2. Quitamos el condicional de velocidad para que la física responda instantáneamente al joystick/teclas.
        Vector2 direccionMover = entradaMovimiento.normalized;

        // Calculamos la nueva posición física usando la velocidad asignada por el Update
        Vector2 nuevaPosicion = rb.position + direccionMover * velocidadActual * Time.fixedDeltaTime;

        rb.MovePosition(nuevaPosicion);
    }
}
