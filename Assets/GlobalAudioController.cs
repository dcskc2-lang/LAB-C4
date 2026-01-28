using UnityEngine;

public class GlobalAudioController : MonoBehaviour
{
    private bool isMuted = false;
    private bool isPaused = false;

    void Update()
    {
        // Mute / Unmute
        if (Input.GetKeyDown(KeyCode.M))
        {
            isMuted = !isMuted;
            AudioListener.volume = isMuted ? 0f : 1f;
        }

        // Pause / Resume toàn bộ audio
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (!isPaused)
            {
                AudioListener.pause = true;
                isPaused = true;
            }
            else
            {
                AudioListener.pause = false;
                isPaused = false;
            }
        }
    }
}
