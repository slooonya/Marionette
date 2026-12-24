using System.Collections;
using UnityEngine;

public class CameraController : MonoBehaviour {

    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform screenTarget;
    [SerializeField] private Transform lookLeftTarget;

    private Coroutine driftRoutine;

    private IEnumerator RotateTo(Vector3 targetPos, float duration) {
        Quaternion startRot = playerCamera.transform.rotation;
        Quaternion targetRot = Quaternion.LookRotation(targetPos - playerCamera.transform.position);

        float time = 0;

        while (time < duration) {
            time += Time.deltaTime;

            float t = time / duration;
            t = Mathf.SmoothStep(0f, 1f, t);
            t += Mathf.Sin(t * Mathf.PI) * 0.05f;

            playerCamera.transform.rotation =
                Quaternion.Slerp(startRot, targetRot, t);

            yield return null;
        }
    }

    public IEnumerator GetUp() {
        Vector3 startPos = playerCamera.transform.localPosition;
        Vector3 endPos = startPos + new Vector3(0, 0.8f, 0);

        Quaternion startRot = playerCamera.transform.localRotation;
        Quaternion endRot = Quaternion.Euler(10f, 0f, 0f);

        float time = 0;

        while (time < 3f) {
            time += Time.deltaTime;

            playerCamera.transform.localPosition =
                Vector3.Lerp(startPos, endPos, time / 3f);

            playerCamera.transform.localRotation =
                Quaternion.Slerp(startRot, endRot, time / 3f);

            yield return null;
        }
    }

    public IEnumerator LookAround() {
        yield return RotateTo(lookLeftTarget.position, 2.5f);
        yield return RotateTo(playerCamera.transform.position + playerCamera.transform.forward * 2f, 0.5f);
        yield return new WaitForSeconds(0.3f);
    }

    public IEnumerator WalkToComputer() {
        Vector3 startPos = playerCamera.transform.position;
        Vector3 targetPos = screenTarget.position;

        float duration = 3f;
        float time = 0;

        while (time < duration) {
            time += Time.deltaTime;

            float t = time / duration;
            t = Mathf.SmoothStep(0f, 1f, t);
            t = Mathf.Lerp(0f, t, 0.8f);

            Vector3 pos = Vector3.Lerp(startPos, targetPos, t);

            float bob = Mathf.Sin(time * 6f) * 0.02f;
            pos.y += bob;

            playerCamera.transform.position = pos;

            yield return null;
        }
    }

    public IEnumerator PanToComputer() {
        yield return RotateTo(screenTarget.position, 4f);
    }

    public void StartDrift() {
        if (driftRoutine != null) StopCoroutine(driftRoutine);
        driftRoutine = StartCoroutine(CameraDrift());
    }

    public void StopDrift() {
        if (driftRoutine != null) StopCoroutine(driftRoutine);
    }

    private IEnumerator CameraDrift() {
        while (true) {
            Vector3 offset = Random.insideUnitSphere * 0.002f;
            playerCamera.transform.localPosition += offset;
            yield return null;
        }
    }

    public void CameraJitter(float duration, float intensity) {
        StartCoroutine(JitterRoutine(duration, intensity));
    }

    public IEnumerator JitterRoutine(float duration, float intensity) {
        float time = 0;
        Vector3 originalPos = playerCamera.transform.localPosition;

        while (time < duration) {
            time += Time.deltaTime;

            Vector3 offset = Random.insideUnitSphere * intensity;
            playerCamera.transform.localPosition = originalPos + offset;

            yield return null;
        }

        playerCamera.transform.localPosition = originalPos;
    }

}
