using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class smierc : MonoBehaviour
{
    AudioSource audioSource;
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "piłka")
        {
            Destroy(other.gameObject);
            audioSource.Play();
        }
    }
}
