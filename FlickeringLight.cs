using UnityEngine;

public class FlickeringLight : MonoBehaviour
{
    private Light museumLight;
    private float timer;

    void Start()
    {
        museumLight = GetComponent<Light>();
        timer = 2f;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            museumLight.intensity = Random.Range(1f, 7f);
            timer = Random.Range(0.3f, 2f);
        }
    }
}
