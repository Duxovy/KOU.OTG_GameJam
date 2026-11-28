using UnityEngine;

public class WalkSound : MonoBehaviour
{
    public AudioSource walkAudio;
    public bool isGrounded = true; // Zýplama/zemin kontrolü deðiþkenini buraya baðla

    void Update()
    {
        // A ve D tuþlarýný (ve yön tuþlarýný) kontrol eder.
        // Ýki tuþa ayný anda basýldýðýnda 0 döner, böylece karakter dururken ses çalmaz.
        float moveInput = Input.GetAxisRaw("Horizontal");
        bool isMoving = moveInput != 0;

        if (isMoving && isGrounded)
        {
            // Ses zaten çalýyorsa tekrar Play() çaðýrma, yoksa ses sürekli baþa sarar.
            if (!walkAudio.isPlaying)
            {
                walkAudio.Play();
            }
        }
        else
        {
            if (walkAudio.isPlaying)
            {
                walkAudio.Stop();
            }
        }
    }
}