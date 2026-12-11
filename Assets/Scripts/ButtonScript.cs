using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Selectable))]
public class ButtonScript : MonoBehaviour
{
    [Header("UI Button Audio Settings")]
    public AudioSource audioSource;
    public AudioClip pressedSound;

    void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayPressedSound()
    {
        if (pressedSound != null)
        {
            if (audioSource != null) audioSource.PlayOneShot(pressedSound);
            else if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(pressedSound);
        }
    }
}
