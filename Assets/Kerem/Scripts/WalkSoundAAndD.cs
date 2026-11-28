using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class WalkSoundAAndD : MonoBehaviour
{
    [Header("Ses Ayarları")]
    [SerializeField] private AudioClip walkClip;
    [SerializeField] private float stepInterval = 0.35f; // İki adım arası süre (saniye)

    [Header("İsteğe Bağlı: Sadece Yerdeyken Çalsın")]
    [SerializeField] private bool onlyWhenGrounded = false;

    private AudioSource _audioSource;
    private PlayerMovementController2D _movement;
    private float _stepTimer;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.playOnAwake = false;
        _movement = GetComponent<PlayerMovementController2D>();
    }

    private void Update()
    {
        if (walkClip == null) return;

        bool pressingAD = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D);
        bool canWalk = pressingAD;

        if (onlyWhenGrounded && _movement != null)
        {
            canWalk = canWalk && _movement.IsGrounded;
        }

        if (!canWalk)
        {
            // Tuş bırakıldığında bir sonraki basışta hemen ilk adım sesi gelsin
            _stepTimer = 0f;
            return;
        }

        _stepTimer -= Time.deltaTime;
        if (_stepTimer <= 0f)
        {
            _audioSource.PlayOneShot(walkClip);
            _stepTimer = stepInterval;
        }
    }
}