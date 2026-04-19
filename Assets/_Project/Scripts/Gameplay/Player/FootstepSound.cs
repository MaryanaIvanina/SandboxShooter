using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(AudioSource))]
public class FootstepSound : MonoBehaviour
{
    private AudioSource audioSource;
    private CharacterController characterController;

    [SerializeField] private List<AudioClip> stepSounds;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        characterController = GetComponent<CharacterController>();
    }

    public void PlayStep()
    {
        if (characterController.isGrounded && characterController.velocity.magnitude > 0)
        {
            AudioClip clip = stepSounds[Random.Range(0, stepSounds.Count)];

            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.volume = Random.Range(0.8f, 1.0f);

            audioSource.PlayOneShot(clip);
        }
    }
}