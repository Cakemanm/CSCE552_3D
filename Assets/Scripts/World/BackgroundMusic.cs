using UnityEngine;
using UnityEngine.SceneManagement;

public class BackgroundMusic : MonoBehaviour
{
    [SerializeField] private AudioClip forestBGM;
    private AudioSource audioSource;

    void Awake()
    {
        if (audioSource == null)
        {
            audioSource = gameObject.GetComponent<AudioSource>();
        }

        if (SceneManager.GetActiveScene().name == "Forest_Proto")
            audioSource.clip = forestBGM;
        
        audioSource.Play();
        audioSource.loop = true;
    }
}
