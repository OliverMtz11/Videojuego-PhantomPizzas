using UnityEngine;

public class ShowDialogue : MonoBehaviour
{
    public GameObject panel;
    public float interactionDistance = 3f;

    private Transform player;

    void Start()
    {
        panel.SetActive(false);

        // Busca automáticamente el jugador por tag
        GameObject p = GameObject.FindGameObjectWithTag("Player");

        if (p != null)
        {
            player = p.transform;
        }
        else
        {
            Debug.LogError("No se encontró ningún objeto con tag 'Player'");
        }
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(player.position, transform.position);

        if (distance <= interactionDistance)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                panel.SetActive(!panel.activeSelf);
            }
        }
        else
        {
            panel.SetActive(false);
        }
    }
}
