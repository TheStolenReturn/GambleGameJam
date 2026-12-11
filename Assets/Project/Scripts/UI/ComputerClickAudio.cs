using Project.Scripts.Core;
using UnityEngine;

namespace Project.Scripts.UI
{
    public class ComputerClickAudio : MonoBehaviour
    {
        [Header("Références")]
        [SerializeField] private TvCameraFocus tvCameraFocus;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip clickClip;

        [Header("Variation sonore")]
        [SerializeField] private Vector2 pitchRange = new Vector2(0.95f, 1.05f);

        private void Update()
        {
            if (tvCameraFocus == null || !tvCameraFocus.IsFocusedOnTv)
            {
                return;
            }

            if (Input.GetMouseButtonDown(0))
            {
                PlayClick();
            }
        }

        private void PlayClick()
        {
            if (audioSource == null || clickClip == null)
            {
                return;
            }

            audioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
            audioSource.PlayOneShot(clickClip);
        }
    }
}