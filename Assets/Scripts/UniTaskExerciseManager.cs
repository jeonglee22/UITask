using Cysharp.Threading.Tasks;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UniTaskExerciseManager : MonoBehaviour
{
    public Button timerStartButton;
    public Button timerStopButton;
    public Button timerResumeButton;
    public Button timerResetButton;
    public TMP_InputField timerInputField;

    public Button sceneLoadButton;
    public GameObject fadePanelCanvas;
    private static Image fadeImage;
    private static Slider sceneLoadSlider;
    private static TextMeshProUGUI loadingText;

    public Button loadResourceButton;
    public Button cancelResourceButton;
    public Slider[] progressBar;
    public Slider progressBarTotal;
    public Image testImage;

    public Button animationStartButton;
    public Button animationResetButton;
    public Button animationCancelButton;
    public GameObject animationImage;

    public Button saveButton;
    public TMP_InputField dataInputField;

    public TextMeshProUGUI[] explainTexts;

    private static bool isFirst = true; 

    private void Awake()
    {
        if (!isFirst)
        {
            Destroy(fadePanelCanvas);
            return;
        }

        fadeImage = fadePanelCanvas.GetComponentInChildren<Image>();
        sceneLoadSlider = fadePanelCanvas.GetComponentInChildren<Slider>();
        loadingText = fadePanelCanvas.GetComponentInChildren<TextMeshProUGUI>();

        isFirst = false;
        DontDestroyOnLoad(fadePanelCanvas);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    async void Start()
    {   
        timerStartButton.onClick.AddListener(() => OnTimerStartClicked().Forget());
        timerStopButton.onClick.AddListener(() => OnTimerStopClicked());
        timerResumeButton.onClick.AddListener(() => OnTimerResumeClicked().Forget());
        timerResetButton.onClick.AddListener(() => OnTimerResetClicked());
        timerInputField.onEndEdit.AddListener((string var) => OnTimerInputFieldEndEdit(var));

        sceneLoadButton.onClick.AddListener(() => OnSceneLoadClicked().Forget());

        loadResourceButton.onClick.AddListener(() => OnLoadImageResourcesClicked().Forget());
        cancelResourceButton.onClick.AddListener(() => OnCancelLoadImageClicked());

        animationStartButton.onClick.AddListener(() => OnAnimationStartClicked().Forget());
        animationResetButton.onClick.AddListener(() => OnAnimationResetClicked());
        animationCancelButton.onClick.AddListener(() => OnAnimationCancelClicked());

        saveButton.onClick.AddListener(() => OnManualSaveClicked().Forget());
        dataInputField.onValueChanged.AddListener(
            (string var) =>
            {
                if (inputCts != null)
                {
                    inputCts.Cancel();
                    inputCts.Dispose();
                    inputCts = null;
                }

                OndataInputFieldValueChanged(var).Forget();
            });

        await AutoSave();
    }

    private void UpdateExplainText(int section, string msg)
    {
        var log = $"[Exercise {section}] {msg}";
        explainTexts[section - 1].text = log;
        Debug.Log(log);
    }

    // Ex1
    private int timerInitTime = 100;
    private int currentTime;
    private bool isStartTimer = false;
    private bool isStopTimer = false;
    private CancellationTokenSource timerCts;

    private void OnTimerInputFieldEndEdit(string value)
    {
        int.TryParse(value, out timerInitTime);
        UpdateExplainText(1, $"타이머 : ({timerInitTime / 60}:{timerInitTime % 60})");
    }

    private async UniTaskVoid OnTimerStartClicked()
    {
        if (isStartTimer) return;

        isStartTimer = true;
        isStopTimer = false;

        currentTime = timerInitTime;
        timerCts = new CancellationTokenSource();

        while (currentTime >= 0)
        {
            await UniTask.Delay(1000, cancellationToken: timerCts.Token);

            currentTime -= 1;
            UpdateExplainText(1, $"남은 시간 : ({currentTime / 60}:{currentTime % 60})");
        }

        UpdateExplainText(1, $"Times Up!");
        isStartTimer = false;
    }

    private void OnTimerStopClicked()
    {
        if (timerCts == null) return;

        timerCts.Cancel();
        timerCts.Dispose();
        isStopTimer = true;
    }

    private async UniTaskVoid OnTimerResumeClicked()
    {
        if (!isStopTimer || !isStartTimer) return;

        isStopTimer = false;

        timerCts = new CancellationTokenSource();

        while (currentTime >= 0)
        {
            await UniTask.Delay(1000, cancellationToken: timerCts.Token);

            currentTime -= 1;
            UpdateExplainText(1, $"남은 시간 : ({currentTime / 60}:{currentTime % 60})");
        }

        UpdateExplainText(1, $"Times Up!");
        isStartTimer = false;
    }

    private void OnTimerResetClicked()
    {
        if( timerCts != null && !timerCts.IsCancellationRequested)
        {
            timerCts.Cancel();
            timerCts.Dispose();
        }

        timerCts = null;
        UpdateExplainText(1, $"타이머 : ({timerInitTime / 60}:{timerInitTime % 60})");
        isStartTimer = false;
    }

    // Ex 2
    private float currentPercent = 0;

    private async UniTaskVoid OnSceneLoadClicked()
    {
        UpdateExplainText(2, "씬 로드 시작");

        await SceneLoading();
    }

    private async UniTask SceneLoading()
    {
        await FadeToAsync(fadeImage, 0, 1, 1);

        UpdateExplainText(2, "페이드아웃 완료");

        await MinimumLoadTime();
        await LoadScene();

        UpdateExplainText(2, "씬 로드 완료");

        await FadeToAsync(fadeImage, 1, 0, 1);

        UpdateExplainText(2, "페이드인 완료");

        sceneLoadSlider.value = 0f;
        loadingText.text = "";
    }

    private async UniTask MinimumLoadTime()
    {
        int minimumTime = 2000;
        int steps = 100;
        int delayPerStep = minimumTime / steps;

        for (int i = 0; i <= steps; i++)
        {
            currentPercent = ((float)i / steps) * 0.8f;
            sceneLoadSlider.value = currentPercent;
            loadingText.text = $"로딩중 ... {(int)(currentPercent * 100)}%";
            await UniTask.Delay(delayPerStep);
        }
        currentPercent = 0.8f;
    }

    private async UniTask LoadScene()
    {
        var progress = Progress.Create<float>(f =>
        {
            float scenePercent = currentPercent + (0.9f - f) * 0.2f;
            sceneLoadSlider.value = scenePercent;
            loadingText.text = $"로딩중 ... {(int)(scenePercent * 100)}%";
        });

        await SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex).ToUniTask(progress);
    }

    private async UniTask FadeToAsync(Image panel, float from, float to, float duration)
    {
        panel.color = new Color(0,0,0,from);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            panel.color = new Color(0, 0, 0, Mathf.Lerp(from, to, t));

            await UniTask.Yield(cancellationToken: animationCts.Token);
        }

        panel.color = new Color(0, 0, 0, to);
    }

    // Ex 3
    private CancellationTokenSource imageCts;

    private async UniTask LoadImageResource(string path, int index)
    {
        var lines = File.ReadLines(path);
        int lineCount = lines.Count();

        try
        {
            for (int i = 0; i <= lineCount; i++) 
            {
                imageCts.Token.ThrowIfCancellationRequested();

                progressBar[index - 1].value = (float) i / lineCount;
                await UniTask.Yield(cancellationToken: imageCts.Token);
            }

            UpdateExplainText(3, $"{index} 로딩 완료");
        }
        catch (OperationCanceledException)
        {
            UpdateExplainText(3, $"{index} 로딩 취소");
        }
    }

    private async UniTaskVoid OnLoadImageResourcesClicked()
    {
        UpdateExplainText(3, "이미지 병렬 로딩 시작");

        if(imageCts == null)
        {
            imageCts = new CancellationTokenSource();
        }

        var index = await UniTask.WhenAny(LoadLimit(),
            UniTask.WhenAll(
                LoadImageResource("./Assets/Resources/Images/1.png", 1),
                LoadImageResource("./Assets/Resources/Images/2.png", 2),
                LoadImageResource("./Assets/Resources/Images/3.png", 3)));

        if(index == 0)
            UpdateExplainText(3, "로딩 타임 아웃");
        else
            UpdateExplainText(3, "이미지 병렬 로딩 완료");
    }

    private void OnCancelLoadImageClicked()
    {
        if (imageCts == null) return;

        imageCts?.Cancel();
        imageCts?.Dispose();
        imageCts = null;
    }

    private async UniTask LoadLimit()
    {
        await UniTask.Delay(10000, cancellationToken: imageCts.Token);

        OnCancelLoadImageClicked();

        UpdateExplainText(3, "로딩 타임 아웃");
    }

    // Ex 4
    private Color initColor;
    private Vector2 initPosition;
    private Vector3 initScale;
    private Vector3 initRotation;
    private CancellationTokenSource animationCts;
    private bool isAnimation;

    private async UniTaskVoid OnAnimationStartClicked()
    {
        if (isAnimation) return;

        isAnimation = true;
        animationCts = new CancellationTokenSource();

        var image = animationImage.GetComponent<Image>();
        initColor = image.color;
        var rectTr = animationImage.GetComponent<RectTransform>();
        initPosition = rectTr.anchoredPosition;
        initRotation = rectTr.rotation.eulerAngles;
        initScale = rectTr.localScale;

        await FadeToAsync(image, 0, 1, 1f);

        Vector2 endPos = rectTr.anchoredPosition + new Vector2(200f, 0f);
        await MoveToAsync(rectTr, endPos, 0.5f);

        await ScaleToAsync(rectTr, 1.5f, 0.5f);
        await RotateToAsync(rectTr, 360f, 1f);
    }

    private void OnAnimationResetClicked()
    {
        if (animationCts == null) return;

        var image = animationImage.GetComponent<Image>();
        var rectTr = animationImage.GetComponent<RectTransform>();

        image.color = initColor;
        rectTr.anchoredPosition = initPosition;
        rectTr.localScale = initScale;
        rectTr.rotation = Quaternion.Euler(initRotation);

        animationCts.Cancel();
        animationCts.Dispose();
        animationCts = null;

        isAnimation = false;
    }

    private void OnAnimationCancelClicked()
    {
        if (animationCts == null) return;

        animationCts.Cancel();
    }

    private async UniTask MoveToAsync(RectTransform rect, Vector2 to, float duration)
    {
        Vector2 from = rect.anchoredPosition;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            rect.anchoredPosition = Vector2.Lerp(from, to, t);
            await UniTask.Yield(cancellationToken: animationCts.Token);
        }

        rect.anchoredPosition = to;
    }

    private async UniTask ScaleToAsync(RectTransform rect, float to, float duration)
    {
        float from = rect.localScale.x;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            rect.localScale = initScale * Mathf.Lerp(from, to, t);
            await UniTask.Yield(cancellationToken: animationCts.Token);
        }

        rect.localScale = initScale * to;
    }

    private async UniTask RotateToAsync(RectTransform target, float angularVelocity, float duration)
    {
        float elapsed = 0f;
        float initRot = target.eulerAngles.z;
        float currentAngle = initRot;

        while (elapsed <= duration)
        {
            currentAngle += angularVelocity * Time.deltaTime;
            elapsed += Time.deltaTime;
            target.rotation = Quaternion.Euler(0f, 0f, currentAngle);
            await UniTask.Yield(cancellationToken: animationCts.Token);
        }

        target.rotation = Quaternion.Euler(0f, 0f, initRot + angularVelocity * duration);
    }

    // Ex 5
    private bool isManualSave = false;
    private bool isAutoInputSave = false;
    private float autoSaveInterval = 30f;
    private float autoSaveTime = 0f;

    private string saveData;

    private CancellationTokenSource saveCts;

    private void Update()
    {
        if (isManualSave)
        {
            autoSaveTime = 0f;
            return;
        }

        autoSaveTime += Time.deltaTime;
        if(autoSaveTime > autoSaveInterval)
        {
            AutoSave();
            autoSaveTime = 0f;
        }
    }
    
    private async UniTaskVoid OnManualSaveClicked()
    {
        isManualSave = true;

        UpdateExplainText(5, $"수동 저장 : {DateTime.Now}");
        await UniTask.Delay(2000);

        isManualSave = false;
    }

    private async UniTask AutoSave()
    {
        while(true)
        {
            saveCts = new CancellationTokenSource();

            await UniTask.Delay(10000, cancellationToken: saveCts.Token);

            if (isManualSave || isAutoInputSave)
            {
                autoSaveTime = 0f;
                continue;
            }

            UpdateExplainText(5, $"Auto saved at {DateTime.Now}");
        }
    }

    private CancellationTokenSource inputCts;

    private async UniTaskVoid OndataInputFieldValueChanged(string str)
    {
        inputCts = new CancellationTokenSource();

        await UniTask.Delay(3000, cancellationToken: inputCts.Token);

        isAutoInputSave = true;

        UpdateExplainText(5, $"입력 자동 저장 : {DateTime.Now} {str}");
        await UniTask.Delay(2000);

        isAutoInputSave = false;
    }
}
