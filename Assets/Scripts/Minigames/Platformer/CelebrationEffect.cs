using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CelebrationEffect : MonoBehaviour
{
    public GameObject confettiPrefab;
    public Transform characterTransform;

    public IEnumerator CelebrationAnimation()
    {
        int confettiCount = 3;
        float spreadRadius = 60.0f;
        float flyDuration = 2.5f;

        for (int i = 0; i < confettiCount; i++)
        {
            // Spawn around the character with small offsets
            Vector3 randomDirection = Random.insideUnitCircle.normalized;
            Vector3 spawnPos = characterTransform.position + randomDirection * 0.3f;

            GameObject confetti = Instantiate(confettiPrefab, spawnPos, Quaternion.identity, transform);
            // var button = Instantiate(confettiPrefab, characterTransform);


            // Animate flying outward
            Vector3 targetPos = spawnPos + randomDirection * spreadRadius;
            //float elapsed = 0f;
            float rotateSpeed = Random.Range(180f, 360f) * (Random.value > 0.5f ? 1 : -1);

            // Use coroutine inside coroutine for animation
            StartCoroutine(AnimateConfetti(confetti.transform, targetPos, flyDuration, rotateSpeed));
        }

        yield return new WaitForSeconds(flyDuration + 0.2f); // Wait for all confetti to finish
    }

    private IEnumerator AnimateConfetti(Transform confetti, Vector3 target, float duration, float rotationSpeed)
    {
        Vector3 start = confetti.position;
        Quaternion startRot = confetti.rotation;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;

            confetti.position = Vector3.Lerp(start, target, t);
            confetti.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);

            elapsed += Time.deltaTime;
            yield return null;
        }

        Destroy(confetti.gameObject); // Clean up
    }


}
