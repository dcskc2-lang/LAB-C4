using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine;

public class Skip : MonoBehaviour
{
    [SerializeField] private GameObject endUI;      // UI hiện khi video kết thúc
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private Button skipButton;

    void OnEnable()
    {
        skipButton.onClick.AddListener(SkipVideo);
        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.loopPointReached += OnVideoFinished;
        videoPlayer.Prepare();
    }
    void OnDisable()
    {
        skipButton.onClick.RemoveListener(SkipVideo);
        videoPlayer.prepareCompleted -= OnVideoPrepared;
        videoPlayer.loopPointReached -= OnVideoFinished;
    }

    void SkipVideo()
    {
        videoPlayer.Stop();
        if (endUI != null)
        {
            endUI.SetActive(true);
        }
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        Debug.Log("Video prepared!");
        vp.Play();
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("Video finished!");
        if (endUI != null)
        {
            endUI.SetActive(true);
        }
    }
}
