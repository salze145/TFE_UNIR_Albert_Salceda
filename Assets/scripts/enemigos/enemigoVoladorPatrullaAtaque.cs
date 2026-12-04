using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class enemigoVoladorPatrullaAtaque : MonoBehaviour
{
    private enum Estado { Patrullando, Persiguiendo }

    [Header("Puntos de patrulla (A y B)")]
    [SerializeField] private Transform puntoA;
    [SerializeField] private Transform puntoB;
    [SerializeField] private float velocidadPatrulla = 2.5f;
    [SerializeField] private float margenLlegada = 0.15f;

    [Header("Detección y persecución")]
    [SerializeField] private Transform jugador;
    [SerializeField] private string tagJugador = "Player";
    [SerializeField] private float distanciaDeteccion = 6f;
    [SerializeField] private float distanciaAbandono = 8.5f;
    [SerializeField] private float velocidadPersecucion = 4.5f;

    [Header("Orientación visual")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private bool mirarIzquierdaPorDefecto = true;

    private Rigidbody2D rb;
    private Estado estadoActual = Estado.Patrullando;
    private Vector2 destinoActual;
    private bool yendoHaciaB = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (jugador == null)
        {
            GameObject objJugador = GameObject.FindGameObjectWithTag(tagJugador);
            if (objJugador != null)
            {
                jugador = objJugador.transform;
            }
        }
    }

    private void Start()
    {
        if (puntoA != null && puntoB != null)
        {
            destinoActual = puntoB.position;
        }
        else
        {
            destinoActual = rb.position;
        }
    }

    private void Update()
    {
        if (jugador == null || puntoA == null || puntoB == null) return;

        float distanciaJugador = Vector2.Distance(rb.position, jugador.position);

        if (estadoActual == Estado.Patrullando)
        {
            if (distanciaJugador <= distanciaDeteccion)
            {
                estadoActual = Estado.Persiguiendo;
            }
        }
        else if (estadoActual == Estado.Persiguiendo)
        {
            if (distanciaJugador > distanciaAbandono)
            {
                estadoActual = Estado.Patrullando;
                ActualizarDestinoPatrullaMasCercano();
            }
        }

        ActualizarMirada();
    }

    private void FixedUpdate()
    {
        if (puntoA == null || puntoB == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (estadoActual == Estado.Persiguiendo && jugador != null)
        {
            MoverHacia(jugador.position, velocidadPersecucion);
        }
        else
        {
            if (Vector2.Distance(rb.position, destinoActual) <= margenLlegada)
            {
                yendoHaciaB = !yendoHaciaB;
                destinoActual = yendoHaciaB ? (Vector2)puntoB.position : (Vector2)puntoA.position;
            }

            MoverHacia(destinoActual, velocidadPatrulla);
        }
    }

    private void MoverHacia(Vector2 objetivo, float velocidad)
    {
        Vector2 direccion = (objetivo - rb.position).normalized;
        rb.linearVelocity = direccion * velocidad;
    }

    private void ActualizarDestinoPatrullaMasCercano()
    {
        float distA = Vector2.Distance(rb.position, puntoA.position);
        float distB = Vector2.Distance(rb.position, puntoB.position);

        yendoHaciaB = distB < distA;
        destinoActual = yendoHaciaB ? (Vector2)puntoB.position : (Vector2)puntoA.position;
    }

    private void ActualizarMirada()
    {
        if (spriteRenderer == null) return;

        float objetivoX = estadoActual == Estado.Persiguiendo && jugador != null
            ? jugador.position.x
            : destinoActual.x;

        float diffX = objetivoX - rb.position.x;
        if (Mathf.Abs(diffX) > 0.05f)
        {
            bool vaIzquierda = diffX < 0f;
            spriteRenderer.flipX = mirarIzquierdaPorDefecto ? !vaIzquierda : vaIzquierda;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (puntoA != null && puntoB != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(puntoA.position, puntoB.position);
            Gizmos.DrawWireSphere(puntoA.position, 0.2f);
            Gizmos.DrawWireSphere(puntoB.position, 0.2f);
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, distanciaDeteccion);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanciaAbandono);
    }
}