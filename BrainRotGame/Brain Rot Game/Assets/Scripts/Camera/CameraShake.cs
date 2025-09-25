using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Numerics;


public class CameraShake : MonoBehaviour
{
    public float duration = 0.15f; 
    public float strength = 0.4f;

    void Start()
    {
        
        StartCoroutine(AutoShake());
    }

    private IEnumerator AutoShake()
    {
        while (true) // infinite loop
        {
            yield return StartCoroutine(Shake(duration, strength));
        }
    }
    public IEnumerator Shake(float duration, float strength)
    {
        UnityEngine.Vector3 originalPosition = transform.localPosition;

        float time = 0.0f;

        while (time < duration)
        {
            float x = Random.Range(-1f, 1f) * strength;
            float y = Random.Range(-1f, 1f) * strength;

            transform.localPosition = new UnityEngine.Vector3(x, y, originalPosition.z);

            time += Time.deltaTime;

            yield return null;
        }
        transform.localPosition = originalPosition;

    }

}
