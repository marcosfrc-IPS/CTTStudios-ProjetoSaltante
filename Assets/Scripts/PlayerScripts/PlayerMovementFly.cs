using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementFly : MonoBehaviour
{
    [Header("Speed")]
    [SerializeField] private float maxSpeed; // Velocidade máxima permitida para o jogador

    [Header("Input")]
    // Referência à ação Move do Input Actions Asset
    [SerializeField] private InputActionReference moveAction;

    // Taxas de aceleração e desaceleração calculadas no Awake
    private float acceleration;
    private float deceleration;

    // Referência ao componente de física e entrada vertical atual
    private Rigidbody2D body;
    private float moveInput;

    private void Awake()
    {
        // Valores de suavização de movimento: dão sempre o mesmo tempo para atingir
        // a velocidade máxima, independentemente da maxSpeed.
        acceleration = maxSpeed * 5.625f;    // aproximadamente 0.18s para atingir velocidade máxima
        deceleration = maxSpeed * 3.125f;    // aproximadamente 0.32s para parar totalmente

        body = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        // Ativa a leitura do input quando o objeto fica ativo
        if (moveAction != null && moveAction.action != null)
        {
            moveAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        // Desativa a leitura do input quando o objeto fica inativo
        if (moveAction != null && moveAction.action != null)
        {
            moveAction.action.Disable();
        }
    }

    private void Update()
    {
        // Lê o eixo vertical (y) da ação
        if (moveAction != null && moveAction.action != null)
        {
            moveInput = moveAction.action.ReadValue<Vector2>().y;
        }
        else
        {
            moveInput = 0f;
        }
    }

    private void FixedUpdate()
    {
        // Margem mínima para ignorar ruído ou toques residuais no input
        float validInputValue = 0.01f;
        // Velocidade vertical pretendida com base no input e na velocidade máxima
        float targetSpeed = moveInput * maxSpeed;
        // Indica se há input significativo
        bool hasInput = Mathf.Abs(moveInput) > validInputValue;
        // Taxa de variação de velocidade a aplicar neste ciclo de física
        float accelerationLocal = hasInput ? acceleration : deceleration;

        // Lê as velocidades atuais para atualizar apenas o eixo vertical
        float currentHorizontalSpeed = body.linearVelocity.x;
        float currentVerticalSpeed = body.linearVelocity.y;
        // Variação de velocidade máxima permitida neste passo da física
        float maxSpeedChange = accelerationLocal * Time.fixedDeltaTime;
        // Calcula a nova velocidade vertical aproximando do alvo sem ultrapassar
        float newY = Mathf.MoveTowards(currentVerticalSpeed, targetSpeed, maxSpeedChange);
        // Aplica a nova velocidade vertical mantendo a velocidade horizontal atual
        body.linearVelocity = new Vector2(currentHorizontalSpeed, newY);
    }
}