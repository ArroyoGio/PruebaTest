using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Prefab del Jugador")]
    public GameObject playerPrefab;

    [Header("Posiciones de Spawn")]
    public Transform spawn1;  // Jugador 1 - izquierda
    public Transform spawn2;  // Jugador 2 - derecha

    private GameObject player1, player2;
    private bool player1Created = false;
    private bool player2Created = false;

    void Update()
    {
        // JUGADOR 1 - Se crea con ESPACIO
        if (!player1Created && Input.GetKeyDown(KeyCode.Space))
        {
            CreatePlayer(1, spawn1.position);
            player1Created = true;
            Debug.Log("✅ JUGADOR 1 CREADO");
        }

        // JUGADOR 2 - Se crea con ENTER o A del mando
        if (!player2Created && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.JoystickButton0)))
        {
            CreatePlayer(2, spawn2.position);
            player2Created = true;
            Debug.Log("✅ JUGADOR 2 CREADO");
        }
    }

    void CreatePlayer(int playerNumber, Vector3 position)
    {
        if (playerPrefab == null)
        {
            Debug.LogError("❌ No hay playerPrefab asignado!");
            return;
        }

        // Instanciar el jugador
        GameObject player = Instantiate(playerPrefab, position, Quaternion.identity);
        player.name = "Player_" + playerNumber;

        // Configurar cámara para split screen
        Camera playerCamera = player.GetComponentInChildren<Camera>();
        if (playerCamera != null)
        {
            if (playerNumber == 1)
            {
                playerCamera.rect = new Rect(0, 0, 0.5f, 1);  // Mitad izquierda
            }
            else
            {
                playerCamera.rect = new Rect(0.5f, 0, 0.5f, 1);  // Mitad derecha
            }
        }

        // Configurar color
        Renderer renderer = player.GetComponentInChildren<Renderer>();
        if (renderer != null)
        {
            if (playerNumber == 1)
                renderer.material.color = Color.blue;
            else
                renderer.material.color = Color.red;
        }

        // Asignar referencia
        if (playerNumber == 1)
            player1 = player;
        else
            player2 = player;
    }
}