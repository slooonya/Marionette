using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PeripheralMessageController : MonoBehaviour {

    [SerializeField] private TextMeshProUGUI textPrefab;
    [SerializeField] private RectTransform canvasRect;

    private int currentStep;
    private bool isSpawning = false;
    private Dictionary<int, Queue<string>> messagePools = new Dictionary<int, Queue<string>>();
    private List<TextMeshProUGUI> activeMessages = new List<TextMeshProUGUI>();

    private string[] softPressure = {
        "KEEP GOING", "JUST ONE MORE", "DON’T STOP NOW"
    };

    private string[] gaslighting = {
        "THIS IS FINE", "YOU AGREED TO THIS", "IT’S YOUR CHOICE"
    };

    private string[] internalConflict = {
        "STOP THINKING", "DON’T THINK ABOUT IT", "YOU’RE OVERTHINKING", "JUST DO IT"
    };

    private string[] comparison = {
        "EVERYONE ELSE CAN", "WHY CAN’T YOU", "THEY’RE DOING BETTER", "YOU’RE FALLING BEHIND"
    };

    private string[] entrapment = {
        "YOU CAN’T STOP", "IT'S TOO LATE", "YOU BELONG HERE", "WHAT ELSE WOULD YOU DO"
    };

    private string[] breaking = {
        "THIS NEVER ENDS", "YOU ARE REPLACEABLE", "YOU ARE PART OF IT"
    };

    private void Start() {
        InitializePools();
    }

    public void SetStep(int step) {
        currentStep = step;
    }

    private void InitializePools() {
        messagePools[0] = CreateShuffledQueue(softPressure);
        messagePools[1] = CreateShuffledQueue(gaslighting);
        messagePools[2] = CreateShuffledQueue(internalConflict);
        messagePools[3] = CreateShuffledQueue(comparison);
        messagePools[4] = CreateShuffledQueue(entrapment);
        messagePools[5] = CreateShuffledQueue(breaking);
    }

    private Queue<string> CreateShuffledQueue(string[] source) {
        List<string> list = new List<string>(source);

        for (int i = 0; i < list.Count; i++) {
            int rand = Random.Range(i, list.Count);
            (list[i], list[rand]) = (list[rand], list[i]);
        }

        return new Queue<string>(list);
    }

    public void StartSpawningMessages() {
        StartCoroutine(SpawnMessages());
    }

    public void StopSpawningMessages() {
        isSpawning = false;

        foreach (var msg in activeMessages)
            if (msg != null) Destroy(msg.gameObject);

        activeMessages.Clear();
    }

    private IEnumerator SpawnMessages() {

        isSpawning = true;

        while (isSpawning) {
            yield return new WaitForSeconds(Random.Range(0.8f, 1.2f));

            var text = Instantiate(textPrefab, canvasRect);
            text.text = GetMessage(currentStep);

            activeMessages.Add(text);

            PositionMessage(text);
            StartCoroutine(AnimateMessage(text));
        }
    }

    private string GetMessage(int step) {
        int key = Mathf.Clamp(step, 0, 5);

        if (!messagePools.ContainsKey(key) || messagePools[key].Count == 0) {
            InitializePools();
        }

        return messagePools[key].Dequeue();
    }

    private void PositionMessage(TextMeshProUGUI text) {
        RectTransform rect = text.rectTransform;

        float halfWidth = canvasRect.rect.width / 2;
        float halfHeight = canvasRect.rect.height / 2;

        text.ForceMeshUpdate();
        Vector2 size = text.GetRenderedValues(false);

        float margin = 40f;

        int side = Random.Range(0, 4);

        Vector2 pos = Vector2.zero;

        switch (side) {
            case 0: // top
                pos = new Vector2(Random.Range(-halfWidth + size.x, halfWidth - size.x), halfHeight - size.y - margin);
                break;

            case 1: // bottom
                pos = new Vector2(Random.Range(-halfWidth + size.x, halfWidth - size.x), -halfHeight + size.y + margin);
                break;

            case 2: // left
                pos = new Vector2(-halfWidth + size.x, Random.Range(-halfHeight + size.y, halfHeight - size.y) - margin);
                break;

            case 3: // right
                pos = new Vector2(halfWidth - size.x, Random.Range(-halfHeight + size.y, halfHeight - size.y) + margin);
                break;
        }

        rect.anchoredPosition = pos;
    }

    private IEnumerator AnimateMessage(TextMeshProUGUI text) {
        float duration = Random.Range(0.8f, 2f);
        float time = 0;

        Color baseColor = text.color;

        while (time < duration) {
            if (text == null) yield break;

            time += Time.deltaTime;

            text.rectTransform.anchoredPosition += Random.insideUnitCircle * 2f;

            float scale = Mathf.Lerp(0.8f, 1.2f, time / duration);
            text.rectTransform.localScale = Vector3.one * scale;

            text.rectTransform.rotation = Quaternion.Euler(0, 0, Random.Range(-5f, 5f));

            float alpha = Mathf.Lerp(0f, 0.6f, time / duration);
            alpha *= Random.Range(0.7f, 1f);

            text.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);

            yield return null;
        }

        if (text != null) {
            activeMessages.Remove(text);
            Destroy(text.gameObject);
        }
    }
}




