using System.Collections.Generic;
using UnityEngine;

public class ToggleLights : MonoBehaviour
{
    [SerializeField] Light[] getLights;
    [SerializeField] AudioClip[] lightOn;
    [SerializeField] AudioClip lightOff;
    [SerializeField] AudioSource audioSource;

    void Start()
    {
        if (audioSource == null&& GetComponent<AudioSource>() != null)
        {
            audioSource = GetComponent<AudioSource>(); 
        }
    }
    
    void OnMouseDown()
    {
        foreach (Light light in getLights)
        {

            light.enabled = !light.enabled;
            if (light.enabled)
            {
                if (lightOn.Length == 0) continue;
                int randomIndex = Random.Range(0, lightOn.Length);
                if (lightOn[randomIndex] == null) continue;
                audioSource.PlayOneShot(lightOn[randomIndex]);
            }
            else
            {
                if (lightOff == null) continue;
                audioSource.PlayOneShot(lightOff);
            }
        }
    }
}