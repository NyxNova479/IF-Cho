using UnityEngine;

/// <summary>
/// Particles, sounds and color of the player. Must be a child of the player.
/// </summary>
public class PlayerFeedback : MonoBehaviour
{
    [Header("Particles")]
    [SerializeField, Tooltip("Cold air under the jetpack while thrusting.")]
    private ParticleSystem _ThrustParticles;
    [SerializeField, Tooltip("Steam coming out of the player while overheated.")]
    private ParticleSystem _SteamParticles;
    [SerializeField, Tooltip("Flakes around the player while cooling down.")]
    private ParticleSystem _CoolParticles;
    [SerializeField, Tooltip("Cloud left where the player died.")]
    private ParticleSystem _DeathParticles;
    [SerializeField, Tooltip("Cloud when the player comes back.")]
    private ParticleSystem _RespawnParticles;
    [SerializeField, Tooltip("Dust on hard landings.")]
    private ParticleSystem _LandingParticles;

    [Header("Sounds")]
    [SerializeField, Tooltip("Looping sound of the jetpack.")]
    private AudioSource _ThrustSource;
    [SerializeField, Tooltip("Looping alarm while overheated.")]
    private AudioSource _AlarmSource;
    [SerializeField, Tooltip("Plays the short sounds.")]
    private AudioSource _ShortSource;
    [SerializeField] private AudioClip _DeathClip;
    [SerializeField] private AudioClip _RespawnClip;
    [SerializeField] private AudioClip _CheckpointClip;
    [SerializeField] private AudioClip _SwitchClip;
    [SerializeField] private AudioClip _LandingClip;

    [Header("Settings")]
    [SerializeField, Tooltip("Color of the player at maximum heat.")]
    private Color _HotColor = new Color(1f, 0.15f, 0.05f);
    [SerializeField] private float _ThrustVolume = 0.35f;
    [SerializeField, Tooltip("Fall speed needed for the landing effect.")]
    private float _MinLandingSpeed = 8f;

    private PlayerMovement _Movement;
    private PlayerTemperature _Temperature;
    private PlayerRespawn _Respawn;
    private Material _Material;
    private Color _NormalColor;
    private float _LastTemperature;
    private float _LastFallSpeed;

    private void Awake()
    {
        _Movement = GetComponentInParent<PlayerMovement>();
        _Temperature = GetComponentInParent<PlayerTemperature>();
        _Respawn = GetComponentInParent<PlayerRespawn>();
        _Material = _Movement.GetComponent<Renderer>().material;
        _NormalColor = _Material.color;
    }

    private void OnEnable()
    {
        _Respawn.OnDied += ShowDeath;
        _Respawn.OnRespawned += ShowRespawn;
        _Respawn.OnCheckpoint += PlayCheckpoint;
        ObjectSwitch.OnPressed += PlaySwitch;
    }

    private void OnDisable()
    {
        _Respawn.OnDied -= ShowDeath;
        _Respawn.OnRespawned -= ShowRespawn;
        _Respawn.OnCheckpoint -= PlayCheckpoint;
        ObjectSwitch.OnPressed -= PlaySwitch;
    }

    private void LateUpdate()
    {
        if (Time.timeScale == 0f) return;

        UpdateThrust();
        UpdateHeat();
        UpdateLanding();
    }

    /// <summary>
    /// The jetpack blows cold air, and sounds higher and higher as it heats up.
    /// </summary>
    private void UpdateThrust()
    {
        SetPlaying(_ThrustParticles, _Movement.IsThrusting);

        float volume = _Movement.IsThrusting ? _ThrustVolume : 0f;
        _ThrustSource.volume = Mathf.MoveTowards(_ThrustSource.volume, volume, 3f * Time.deltaTime);
        _ThrustSource.pitch = Mathf.Lerp(0.9f, 1.5f, GetHeat());
    }

    private void UpdateHeat()
    {
        // The temperature is frozen while the player is dead.
        bool isOverheated = _Temperature.enabled && _Temperature.IsOverheated;
        bool isCooling = _Temperature.CurrentTemperature < _LastTemperature;
        _LastTemperature = _Temperature.CurrentTemperature;

        SetPlaying(_SteamParticles, isOverheated);
        SetPlaying(_CoolParticles, isCooling);
        _AlarmSource.mute = !isOverheated;

        // Starts turning red halfway.
        _Material.color = Color.Lerp(_NormalColor, _HotColor, Mathf.InverseLerp(0.5f, 1f, GetHeat()));
    }

    private void UpdateLanding()
    {
        if (_Movement.IsGrounded && _LastFallSpeed > _MinLandingSpeed)
        {
            _LandingParticles.Play();
            _ShortSource.PlayOneShot(_LandingClip, 0.4f);
        }

        _LastFallSpeed = _Movement.IsGrounded ? 0f : -_Movement.VerticalVelocity;
    }

    private void ShowDeath()
    {
        _DeathParticles.Play();
        _ShortSource.PlayOneShot(_DeathClip);
        _LastFallSpeed = 0f;
    }

    private void ShowRespawn()
    {
        _RespawnParticles.Play();
        _ShortSource.PlayOneShot(_RespawnClip);
    }

    private void PlayCheckpoint() => _ShortSource.PlayOneShot(_CheckpointClip);
    private void PlaySwitch() => _ShortSource.PlayOneShot(_SwitchClip);

    private float GetHeat()
    {
        return _Temperature.CurrentTemperature / PlayerTemperature.MaxTemperature;
    }

    private static void SetPlaying(ParticleSystem particles, bool isPlaying)
    {
        if (isPlaying && !particles.isEmitting) particles.Play();
        else if (!isPlaying && particles.isEmitting) particles.Stop();
    }
}
