using Unity.Cinemachine;
using UnityEngine;

namespace ScorchSoft
{
    [RequireComponent(typeof(CinemachineCamera))]
    public class PlayerCamera : MonoBehaviour
    {
        private static PlayerCamera instance;
        public CinemachineCamera cinemachineCamera;

        [SerializeField] private PlayerManager _player;
        [SerializeField] private Transform _playerTransform;

        public static PlayerCamera Instance { get => instance; set => instance = value; }

        private void Awake() 
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }

            cinemachineCamera = GetComponent<CinemachineCamera>();
        }

        private void Start()
        {
            DontDestroyOnLoad(gameObject);
        }

        public void SetPlayer(PlayerManager player)
        {
            _player = player;
            _playerTransform = player.transform;
            cinemachineCamera.Follow = player.transform;
        }
    }
}