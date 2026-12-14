using UnityEngine;

public class ShadowBehaviour : MonoBehaviour
{
    private Renderer shadowRenderer;
    private Transform player;

    private float timer = 8f;
    private bool visible = false;

    private Vector3[] locations =
    {
        new Vector3(7f, 1.3f, 7f),
        new Vector3(-7f, 1.3f, -4f),
        new Vector3(-20f, 1.3f, -4f),
        new Vector3(5f, 1.3f, 25f),
        new Vector3(-5f, 1.3f, 18f)
    };

    void Start()
    {
        shadowRenderer = GetComponent<Renderer>();
        player = GameObject.Find("Player").transform;
        shadowRenderer.enabled = false;
    }

    void Update()
    {
        bool blackout = RenderSettings.ambientLight.maxColorComponent < 0.1f;

        if (!blackout)
        {
            shadowRenderer.enabled = false;
            visible = false;
            timer = 8f;
            return;
        }

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            if (!visible)
            {
                int index = Random.Range(0, locations.Length);
                transform.position = locations[index];

                shadowRenderer.enabled = true;
                visible = true;
                timer = 3f;
            }
            else
            {
                shadowRenderer.enabled = false;
                visible = false;
                timer = Random.Range(5f, 12f);
            }
        }

        if (visible && player != null)
        {
            if (Vector3.Distance(transform.position,
                player.position) < 2f)
            {
                shadowRenderer.enabled = false;
                visible = false;
                timer = 8f;
            }
        }
    }
}
