using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Threading;
using Cysharp.Threading.Tasks;

public class UniTaskManager : MonoBehaviour
{
    public Button delayButton;
    public Button delayFrameButton;
    public Button yieldButton;
    public Button nextFrameButton;

    public Button sequentialButton;
    public Button whenAllButton;
    public Button whenAnyButton;
    public Slider progressBar1; 
    public Slider progressBar2; 
    public Slider progressBar3;

    public Button loadResourceButton;
    public Button loadwithProgressButton;
    public Button loadCancelButton;
    public Slider loadingProgressBar;

    public Button updateButton;
    public Button fixedUpdateButton;
    public Button lateUpdateButton;

    public Button destroyTokenButton;
    public Button timeOutButton;
    public Button linkedTokenButton;
    public Button cancelTokenButton;
    public Slider tokenProgressBar;
    private CancellationTokenSource sec5Cts;

    public Button fadeInButton;
    public Button fadeOutButton;
    public Button animationButton;
    public Button waitForInputButton;
    public CanvasGroup fadePanel;
    public Transform animatedCube;

    public TextMeshProUGUI[] sectionTexts;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        delayButton.onClick.AddListener(() => OnDelayClicked().Forget());
        delayFrameButton.onClick.AddListener(() => OnDelayFrameClicked().Forget());
        yieldButton.onClick.AddListener(() => OnyieldClicked().Forget());
        nextFrameButton.onClick.AddListener(() => OnNextFrameClicked().Forget());

        sequentialButton.onClick.AddListener(() => OnSequencialClicked().Forget());
        whenAllButton.onClick.AddListener(() => OnWhenAllClicked().Forget());
        whenAnyButton.onClick.AddListener(() => OnWhenAnyClicked().Forget());

        loadResourceButton.onClick.AddListener(() => OnResourceLoadClicked().Forget());
        loadwithProgressButton.onClick.AddListener(() => OnLoadWithProgressBarClicked().Forget());
        loadCancelButton.onClick.AddListener(() => OnLoadCancelClicked());

        updateButton.onClick.AddListener(() => OnUpdateClicked().Forget());
        fixedUpdateButton.onClick.AddListener(() => OnFixedUpdateClicked().Forget());
        lateUpdateButton.onClick.AddListener(() => OnLateUpdateClicked().Forget());

        destroyTokenButton.onClick.AddListener(() => OnDestroyTokenClicked().Forget());
        timeOutButton.onClick.AddListener(() => OnTimeOutClicked().Forget());
        linkedTokenButton.onClick.AddListener(() => OnLinkedTokenClicked().Forget());
        cancelTokenButton.onClick.AddListener(() => OnCancelSec5Clicked());

        fadeInButton.onClick.AddListener(() => OnFadeInClicked().Forget());
        fadeOutButton.onClick.AddListener(() => OnFadeOutClicked().Forget());
        animationButton.onClick.AddListener(() => OnAnimationClicked().Forget());
        waitForInputButton.onClick.AddListener(() => OnWaitForKeyClicked().Forget());

        ResetProgressBars();    
    }

    private async UniTaskVoid OnWaitForKeyClicked()
    {
        UpdateSectionText(6, "OnWaitForKeyClicked()");
        await UniTask.WaitUntil(() => Input.anyKey);
        UpdateSectionText(6, "아무 키 입력 확인");
    }

    private async UniTaskVoid OnFadeInClicked()
    {
        UpdateSectionText(6, "OnFadeInClicked()");
        await FadeAsync(fadePanel, 0f, 1f, 0.5f);
        UpdateSectionText(6, "페이드 인 체크 완료");
    }

    private async UniTaskVoid OnFadeOutClicked()
    {
        UpdateSectionText(6, "OnFadeOutClicked()");
        await FadeAsync(fadePanel, 1f, 0f, 0.5f);
        UpdateSectionText(6, "페이드 인 체크 완료");
    }

    private async UniTaskVoid OnAnimationClicked()
    {
        var rectTr = animatedCube as RectTransform;
        var originalPos = rectTr.anchoredPosition;

        UpdateSectionText(6, "OnAnimationClicked()");

        await MoveToAsync(rectTr, originalPos + Vector2.up * 50f, 0.5f);

        UpdateSectionText(6, "위로 이동");

        await RotateToAsync(rectTr, 360f, 0.5f);

        UpdateSectionText(6, "회전");

        await MoveToAsync(rectTr, originalPos, 0.5f);

        UpdateSectionText(6, "원위치로 이동");
    }

    private async UniTask FadeAsync(CanvasGroup canvasGroup, float from, float to, float duration)
    {
        canvasGroup.alpha = from;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            canvasGroup.alpha = Mathf.Lerp(from, to, t);
            await UniTask.Yield();
        }

        canvasGroup.alpha = to;
    }

    private async UniTask MoveToAsync(RectTransform target, Vector2 to, float duration)
    {
        Vector2 from = target.anchoredPosition;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            target.anchoredPosition = Vector2.Lerp(from, to, t);
            await UniTask.Yield();
        }

        target.anchoredPosition = to;
    }

    private async UniTask RotateToAsync(Transform target, float angularVelocity, float duration)
    {
        float elapsed = 0f;
        float initRot = target.eulerAngles.z;
        float currentAngle = initRot;

        while (elapsed <= duration)
        {
            currentAngle += angularVelocity * Time.deltaTime;
            elapsed += Time.deltaTime;
            target.rotation = Quaternion.Euler(0f, 0f, currentAngle);
            await UniTask.Yield();
        }

        target.rotation = Quaternion.Euler(0f, 0f, initRot + angularVelocity * duration);
    }

    public async UniTask longTaskAsync(CancellationToken ct)
    {
        UpdateSectionText(5, "long task started ... (10s)");

        tokenProgressBar.value = 0;

        for (int i = 0; i <= 100; i++)
        {
            ct.ThrowIfCancellationRequested();
            tokenProgressBar.value = i / 100f;

            UpdateSectionText(5, $"Progress: {i}% (Cancellable)");

            await UniTask.Delay(100, cancellationToken: ct);
        }

        UpdateSectionText(5, "Task complete! (100%)");
    }

    private async UniTaskVoid OnDestroyTokenClicked()
    {
        UpdateSectionText(5, "OnDestroyTokenClicked()");

        try
        {
            await longTaskAsync(this.GetCancellationTokenOnDestroy());
            UpdateSectionText(5, "테스트 완료");
        }
        catch (OperationCanceledException)
        {
            UpdateSectionText(5, "취소!");
        }
    }

    private async UniTaskVoid OnTimeOutClicked()
    {
        var cts = new CancellationTokenSource();
        cts.CancelAfterSlim(TimeSpan.FromSeconds(3));

        UpdateSectionText(5, "OnTimeOutClicked()");

        try
        {
            await longTaskAsync(cts.Token);
            UpdateSectionText(5, "테스크 완료");
        }
        catch (OperationCanceledException)
        {
            UpdateSectionText(5, "타임 아웃 취소!");
        }
    }

    private async UniTaskVoid OnLinkedTokenClicked()
    {
        UpdateSectionText(5, "OnLinkedTokenClicked()");

        sec5Cts?.Cancel();
        sec5Cts?.Dispose();
        sec5Cts = new CancellationTokenSource();

        var timeOutCts = new CancellationTokenSource();
        timeOutCts.CancelAfterSlim(TimeSpan.FromSeconds(3));

        var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            sec5Cts.Token,
            timeOutCts.Token,
            this.GetCancellationTokenOnDestroy()
        );

        try
        {
            await longTaskAsync(linkedCts.Token);
        }
        catch (OperationCanceledException)
        {
            if (sec5Cts.IsCancellationRequested)
                UpdateSectionText(5, "수동 취소!");
            else if (timeOutCts.IsCancellationRequested)
                UpdateSectionText(5, "타임 아웃 취소");
            else
                UpdateSectionText(5, "파괴 취소");
        }
        finally
        {
            sec5Cts?.Cancel();
            sec5Cts?.Dispose();
            timeOutCts?.Cancel();
            timeOutCts?.Dispose();
            linkedCts?.Dispose();

            sec5Cts = new CancellationTokenSource();
        }
    }

    private void OnCancelSec5Clicked()
    {
        if (sec5Cts != null && !sec5Cts.IsCancellationRequested)
        {
            sec5Cts?.Cancel();
        }
        else
        {
            UpdateSectionText(5, "테스크 없음");
        }
        
    }

    private async UniTaskVoid OnUpdateClicked()
    {
        UpdateSectionText(4, "OnUpdateClicked()");

        for (int i = 0; i < 3; i++) 
        {
            await UniTask.Yield(PlayerLoopTiming.Update);
            UpdateSectionText(4, $"업데이트 프레임 : {Time.frameCount}");
        }

        UpdateSectionText(4, "업데이트 타이밍 테스트 끝");
    }

    private async UniTaskVoid OnFixedUpdateClicked()
    {
        UpdateSectionText(4, "OnFixedUpdateClicked()");

        for (int i = 0; i < 3; i++)
        {
            await UniTask.Yield(PlayerLoopTiming.FixedUpdate);
            UpdateSectionText(4, $"픽스드 업데이트 시간 : {Time.time}");
        }

        UpdateSectionText(4, "픽스드 업데이트 타이밍 테스트 끝");
    }

    private async UniTaskVoid OnLateUpdateClicked()
    {
        UpdateSectionText(4, "OnLateUpdateClicked()");

        for (int i = 0; i < 3; i++)
        {
            await UniTask.Yield(PlayerLoopTiming.LastTimeUpdate);
            UpdateSectionText(4, $"레이트 업데이트 시간 : {Time.time}");
        }

        UpdateSectionText(4, "레이트 업데이트 타이밍 테스트 끝");
    }

    private async UniTaskVoid OnResourceLoadClicked()
    {
        UpdateSectionText(3, "OnResourceLoadClicked()");

        var prefab = await Resources.LoadAsync<GameObject>("RotatingCube").ToUniTask() as GameObject;

        UpdateSectionText(3, "리소스 로딩 완료");
        Instantiate(prefab);
    }

    private CancellationTokenSource loadCts;

    private void OnDestroy()
    {
        loadCts?.Cancel();
        loadCts?.Dispose();
    }

    private async UniTaskVoid OnLoadWithProgressBarClicked()
    {
        loadCts?.Cancel();
        loadCts?.Dispose();
        loadCts = new CancellationTokenSource();

        try
        {
            UpdateSectionText(3, "OnLoadWithProgressBarClicked()");
            loadingProgressBar.value = 0;

            for (int i = 0; i < 100; i++)
            {
                loadCts.Token.ThrowIfCancellationRequested();

                loadingProgressBar.value = (float)i / 100;
                UpdateSectionText(3, $"리소스 로딩 중 : {i}%");

                await UniTask.Delay(50, cancellationToken: loadCts.Token);
            }

            UpdateSectionText(3, "리소스 로딩 종료");
        }
        catch (OperationCanceledException)
        {
            UpdateSectionText(3, "리소스 로딩 취소");
        }
    }

    private void OnLoadCancelClicked()
    {
        if(loadCts != null)
        {
            loadCts.Cancel();
            loadCts.Dispose();
            loadCts = new CancellationTokenSource();
        }
    }

    private void ResetProgressBars()
    {
        progressBar1.value = 0;
        progressBar2.value = 0;
        progressBar3.value = 0;
    }

    private async UniTask FakeLoadAsync(Slider progressBar, int ms)
    {
        int steps = 20;
        int delayPerStep = ms / steps;

        for (int i = 0; i <= steps; i++)
        {
            progressBar.value = (float) i / steps;
            await UniTask.Delay(delayPerStep);
        }
    }

    private async UniTaskVoid OnSequencialClicked()
    {
        ResetProgressBars();
        UpdateSectionText(2, "OnSequencialClicked()");

        float startTime = Time.time;

        await FakeLoadAsync(progressBar1, 2000);
        await FakeLoadAsync(progressBar2, 2500);
        await FakeLoadAsync(progressBar3, 1500);

        float elapsed = Time.time - startTime;

        UpdateSectionText(2, $"순차 실행 완료: {elapsed}초");
    }

    private async UniTaskVoid OnWhenAllClicked()
    {
        ResetProgressBars();
        UpdateSectionText(2, "OnWhenAllClicked()");

        float startTime = Time.time;

        await UniTask.WhenAll(
            FakeLoadAsync(progressBar1, 2000),
            FakeLoadAsync(progressBar2, 2500),
            FakeLoadAsync(progressBar3, 1500));

        float elapsed = Time.time - startTime;

        UpdateSectionText(2, $"동시 실행 완료: {elapsed}초");
    }

    private async UniTaskVoid OnWhenAnyClicked()
    {
        ResetProgressBars();
        UpdateSectionText(2, "OnWhenAnyClicked()");

        float startTime = Time.time;

        int index = await UniTask.WhenAny(
            FakeLoadAsync(progressBar1, 2000),
            FakeLoadAsync(progressBar2, 2500),
            FakeLoadAsync(progressBar3, 1500));

        float elapsed = Time.time - startTime;

        UpdateSectionText(2, $"{index + 1}번째 progress 실행 완료: {elapsed}초");
    }

    private void UpdateSectionText(int section, string msg)
    {
        var log = $"[Section {section}] {msg}";
        sectionTexts[section - 1].text = log;
        Debug.Log(log);
    }

    private async UniTaskVoid OnDelayClicked()
    {
        UpdateSectionText(1, "OnDelyClicked()");
        await UniTask.Delay(2000);
        UpdateSectionText(1, "2초 대기 완료");
    }

    private async UniTaskVoid OnDelayFrameClicked()
    {
        UpdateSectionText(1, "OnDelayFrameClicked()");

        int startFrame = Time.frameCount;
        await UniTask.DelayFrame(60);
        int endFrame = Time.frameCount;

        UpdateSectionText(1, $"{endFrame - startFrame} 프레임 대기 완료");
    }

    private async UniTaskVoid OnyieldClicked()
    {
        UpdateSectionText(1, "OnyieldClicked()");

        int startFrame = Time.frameCount;
        await UniTask.Yield();
        int endFrame = Time.frameCount;

        UpdateSectionText(1, $"Yield 완료: 시작({startFrame}), 끝({endFrame})");
    }

    private async UniTaskVoid OnNextFrameClicked()
    {
        UpdateSectionText(1, "OnNextFrameClicked()");

        int startFrame = Time.frameCount;
        await UniTask.NextFrame();
        int endFrame = Time.frameCount;

        UpdateSectionText(1, $"Next Frame 완료: 시작({startFrame}), 끝({endFrame})");
    }
}
