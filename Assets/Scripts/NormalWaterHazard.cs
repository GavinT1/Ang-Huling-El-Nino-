using UnityEngine;
using UnityEngine.Audio;

public class NormalWaterHazard : MonoBehaviour
{
    [Header("Water Death Audio")]
    [Tooltip("Drag your water splash / death sound clip directly here")]
    public AudioClip waterDeathClip;
    [Tooltip("Drag your SFX AudioMixerGroup from MainMixer here")]
    public AudioMixerGroup sfxMixerGroup;
    [Range(0f, 1f)] public float deathVolume = 0.9f;

    private static float lastWaterDeathTime = -10f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerHealth health = collision.GetComponent<PlayerHealth>();

        if (health != null)
        {
            PlayWaterDeathSound();
            health.InstantDeath();
        }
    }

    private void PlayWaterDeathSound()
    {
        if (waterDeathClip == null) return;
        if (Time.unscaledTime - lastWaterDeathTime < 0.4f) return; // Prevents double sound if player touches two water colliders
        lastWaterDeathTime = Time.unscaledTime;

        GameObject sfxObj = new GameObject("Area1_WaterDeathSFX");
        AudioSource source = sfxObj.AddComponent<AudioSource>();
        source.clip = waterDeathClip;
        source.outputAudioMixerGroup = sfxMixerGroup;
        source.volume = deathVolume;
        source.spatialBlend = 0f; // 2D sound so camera snapping back to SPAWNPOINT never fades it out
        source.ignoreListenerPause = true;
        source.Play();

        Destroy(sfxObj, waterDeathClip.length + 0.1f);
    }
}