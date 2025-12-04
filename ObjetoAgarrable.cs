using UnityEngine;

public class ObjetoAgarrable : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clipInteraccion;


    public void ActivarObjeto()
    {
        if (audioSource != null && clipInteraccion != null)
        {
            audioSource.PlayOneShot(clipInteraccion);
        }
        else
        {
            Debug.LogWarning("AudioSource o AudioClip no asignado en: " + gameObject.name);
        }
    }
}