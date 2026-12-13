using Project.Scripts.Tickets;
using UnityEngine;

namespace Project.Scripts.Core
{
    public class TvCameraFocus : MonoBehaviour
    {
        [Header("Positions Caméra (Locales dans CameraHolder)")]
        [SerializeField] private Transform tableViewPoint;
        [SerializeField] private Transform tvViewPoint;
        [SerializeField] private float moveSpeed = 8f;

        [Header("Détection TV")]
        [SerializeField] private Camera mainCamera;
        [SerializeField] private Collider tvCollider;
        [SerializeField] private ScratchController scratchController;

        [Header("Audio TV")]
        [SerializeField] private AudioSource tvAudioSource;
        [SerializeField] private AudioClip tvAmbienceClip;
        [SerializeField] private bool loopTvSound = true;

        private bool isFocusedOnTv;
        public bool IsFocusedOnTv => isFocusedOnTv;

        private void Awake()
        {
            if (mainCamera == null) mainCamera = GetComponent<Camera>();
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.State == GameState.GameOver)
            {
                if (isFocusedOnTv)
                {
                    FocusTable();
                }
                return;
            }

            bool hasTicket = scratchController != null && scratchController.HasInspectedTicket;

            if (!hasTicket && Input.GetMouseButtonDown(0) && !isFocusedOnTv && tvCollider != null)
            {
                Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
                if (tvCollider.Raycast(ray, out _, 20f))
                {
                    FocusTv();
                }
            }

            if (Input.GetMouseButtonDown(1) && isFocusedOnTv)
            {
                FocusTable();
            }

            Transform target = isFocusedOnTv ? tvViewPoint : tableViewPoint;
            if (target != null)
            {
                transform.position = Vector3.Lerp(transform.position, target.position, Time.deltaTime * moveSpeed);
                transform.rotation = Quaternion.Slerp(transform.rotation, target.rotation, Time.deltaTime * moveSpeed);
            }
        }

        public void FocusTv()
        {
            if (isFocusedOnTv) return;
            isFocusedOnTv = true;

            if (tvAudioSource != null)
            {
                if (tvAmbienceClip != null)
                {
                    tvAudioSource.clip = tvAmbienceClip;
                }
                tvAudioSource.loop = loopTvSound;

                if (tvAudioSource.clip != null && !tvAudioSource.isPlaying)
                {
                    tvAudioSource.Play();
                }
            }
        }

        public void FocusTable()
        {
            if (!isFocusedOnTv) return;
            isFocusedOnTv = false;

            if (tvAudioSource != null && tvAudioSource.isPlaying)
            {
                tvAudioSource.Stop();
            }
        }
    }
}