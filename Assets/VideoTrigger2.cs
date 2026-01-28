using UnityEngine;
using UnityEngine.Video;

public class VideoTrigger2 : MonoBehaviour
{
    VideoPlayer vp;

    void Start()
    {
        vp = GetComponent<VideoPlayer>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            vp.Play();
        }
    }
}
