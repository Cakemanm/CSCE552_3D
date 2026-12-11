using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class ImageSlideshow : MonoBehaviour
{
    [Header("Setup")]

    // The UI Image on your Canvas
    public Image displayImage;

    // The pictures shown in order
    public Sprite[] slides;

    // Exact name of the scene to load after the final slide
    public string nextSceneName;

    private int currentIndex = 0;

    private void Start()
    {
        if (displayImage == null)
        {
            Debug.LogWarning("ImageSlideshow: Display Image has not been assigned.");
            return;
        }

        if (slides == null || slides.Length == 0)
        {
            Debug.LogWarning("ImageSlideshow: No slides have been assigned.");
            return;
        }

        // Show the first picture when the scene starts
        displayImage.sprite = slides[0];
    }

    private void Update()
    {
        // Detects a left mouse click or a screen tap using
        // Unity's newer Input System.
        if (Pointer.current != null &&
            Pointer.current.press.wasPressedThisFrame)
        {
            AdvanceSlide();
        }
    }

    private void AdvanceSlide()
    {
        currentIndex++;

        if (currentIndex < slides.Length)
        {
            // Show the next picture
            displayImage.sprite = slides[currentIndex];
        }
        else
        {
            // Load the next scene after the final picture
            if (string.IsNullOrEmpty(nextSceneName))
            {
                Debug.LogWarning(
                    "ImageSlideshow: No next scene name has been assigned."
                );

                return;
            }

            SceneManager.LoadScene(nextSceneName);
        }
    }
}