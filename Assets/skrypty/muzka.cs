using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class muzka : MonoBehaviour
{
    private void Awake()
    {
        int instancjaLicznik = FindObjectsOfType<muzka>().Length;
        if (instancjaLicznik > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}
