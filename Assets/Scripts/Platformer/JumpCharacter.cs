using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class JumpCharacter : MonoBehaviour
{
    public float jumpDuration = 0.5f;
    public AnimationCurve jumpCurve;
    public float yOffset = 2f;

    private Transform[] jumpTargets;
    private int currentTargetIndex = 0;
    private bool isJumping = false;
    private GameObject initial; // Temporary GameObject to store the initial position

    public int CurrentLevel => currentTargetIndex;

    void Start()
    {
        initial = new GameObject("InitialJumpTarget");
        initial.transform.position = transform.position; // Use the current position as the initial target
    }

    public float getJumpDuration(){
        return jumpDuration;
    }

    public void SetJumpTargets(Transform[] targets)
    {
        jumpTargets = targets;
        currentTargetIndex = 0;
    }

    public void JumpUp(float worldOffset = 0f)
    {
        if (isJumping || currentTargetIndex >= jumpTargets.Length) return;

        Transform target = jumpTargets[currentTargetIndex];
        Vector3 targetPos = target.position;
        targetPos.y += worldOffset; // Adjust the target position based on the world offset
        StartCoroutine(JumpTo(targetPos));
        currentTargetIndex++;
    }

    public void FallDown()
    {
        if (isJumping || jumpTargets == null || currentTargetIndex == 0) return;
    
        Vector3 offset = new Vector3(0, yOffset, 0);
        currentTargetIndex = 0;
        StartCoroutine(JumpTo(initial.transform.localPosition - offset, fall: true));
    }

    private IEnumerator JumpTo(Vector3 targetPos, bool fall = false)
    {
        // TODO na co je fall variable?
        isJumping = true;

        Vector3 startPos = transform.position;
        targetPos.y += yOffset;

        float elapsed = 0f;

        while (elapsed < jumpDuration)
        {
            float t = elapsed / jumpDuration;
            float heightOffset = jumpCurve.Evaluate(t);
            Vector3 pos = Vector3.Lerp(startPos, targetPos, t);
            pos.y += heightOffset;
            transform.position = pos;

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPos;
        isJumping = false;
    }
}
