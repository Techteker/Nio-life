using UnityEngine;

namespace NeoLife.Player
{
    /// <summary>
    /// Optional presentation layer for form changes. Assign particle systems and
    /// audio clips in the Inspector; gameplay switching still works without them.
    /// </summary>
    public sealed class NeoLifeTransformationFeedback : MonoBehaviour
    {
        [Header("Cooldown")]
        [SerializeField, Min(0f)] private float cooldownSeconds = 1.5f;

        [Header("Optional visual effects")]
        [SerializeField] private ParticleSystem humanEffect;
        [SerializeField] private ParticleSystem snakeEffect;
        [SerializeField] private ParticleSystem dragonEffect;

        [Header("Optional audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip humanClip;
        [SerializeField] private AudioClip snakeClip;
        [SerializeField] private AudioClip dragonClip;

        private float nextAllowedTime;

        public bool TryPlay(NeoLifeForm form)
        {
            if (Time.time < nextAllowedTime)
                return false;

            ParticleSystem effect = GetEffect(form);
            AudioClip clip = GetClip(form);

            if (effect != null)
            {
                effect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                effect.Play(true);
            }

            if (audioSource != null && clip != null)
                audioSource.PlayOneShot(clip);

            nextAllowedTime = Time.time + cooldownSeconds;
            return true;
        }

        private ParticleSystem GetEffect(NeoLifeForm form)
        {
            switch (form)
            {
                case NeoLifeForm.Human: return humanEffect;
                case NeoLifeForm.Snake: return snakeEffect;
                case NeoLifeForm.Dragon: return dragonEffect;
                default: return null;
            }
        }

        private AudioClip GetClip(NeoLifeForm form)
        {
            switch (form)
            {
                case NeoLifeForm.Human: return humanClip;
                case NeoLifeForm.Snake: return snakeClip;
                case NeoLifeForm.Dragon: return dragonClip;
                default: return null;
            }
        }
    }
}