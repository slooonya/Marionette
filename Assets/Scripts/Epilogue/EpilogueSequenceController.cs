using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


public class EpilogueSequenceController : MonoBehaviour {

    [SerializeField] private CameraController cameraController;
    [SerializeField] private TextController textController;
    [SerializeField] private PeripheralMessageController messageController;
    [SerializeField] private ScreenEffectController screenFXController;
    [SerializeField] private LightController lightController;

    private void Start() {
        StartCoroutine(Sequence());
    }

    private IEnumerator Sequence() {
        yield return screenFXController.Blink(2);
        yield return cameraController.GetUp();
        yield return cameraController.LookAround();
        yield return cameraController.PanToComputer();
        yield return cameraController.WalkToComputer();
        yield return RunNarrative();

        SceneManager.LoadScene("Main Menu");
    }

    private IEnumerator RunNarrative() {
        string[] lines = new string[]
        {
            "THE REAL NIGHTMARES HAPPEN\nWHEN YOU ARE WIDE AWAKE",
            "You followed every instruction.\nYou completed every task.",
            "Did exactly what was expected of you.\n",
            "Now you understand.",
            "There is no escape.\nOnly obedience.",
            "It continues...\n because of you."
        };

        for (int i = 0; i < lines.Length; i++) {
            string line = lines[i];

            if (i == 1) messageController.StartSpawningMessages();
            messageController.SetStep(i);

            yield return textController.TypeLine(line, i);
            yield return lightController.Intensify(i);

            if (i == 1) cameraController.StartDrift();
            if (i == 4) cameraController.CameraJitter(15f, 0.01f);

            float pause = Mathf.Lerp(0.5f, 0.8f, i / 5f);
            yield return new WaitForSeconds(pause);
        }

        yield return new WaitForSeconds(0.5f);

        textController.ClearScreen();
        messageController.StopSpawningMessages();
        yield return new WaitForSeconds(0.5f);

        cameraController.StopDrift();
        textController.ClearScreen();

        yield return screenFXController.FadeToBlack(2f);
        
        textController.ShowFinal();

        yield return textController.TypeFinalLine("WILL YOU DARE TO KEEP YOUR EYES OPEN?");
        yield return new WaitForSeconds(4f);
    }
}