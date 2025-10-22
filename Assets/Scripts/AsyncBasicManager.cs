using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Threading.Tasks;
using System.Threading;
using System;

public class AsyncBasicManager : MonoBehaviour
{
    public TextMeshProUGUI section1StatusText;
    public TextMeshProUGUI section2StatusText;

    public Slider progressBar1;
    public Slider progressBar2;
    public Slider progressBar3;
    public TextMeshProUGUI section3StatusText;

    public Slider timeOutSlider;
    public TextMeshProUGUI timeOutValueText;
    public TextMeshProUGUI section4StatusText;

    public TextMeshProUGUI section5StatusText;
    public Transform cubeObjTr;

    public Slider cancelProgressBar;
    public TextMeshProUGUI section6StatusText;

    private void Start()
    {
        InitTimeOutSlider();
    }

    // Section1 Test
    public void OnSyncDownloadButtonClicked()
    {
        UpdateSection1Text("OnSyncDownloadButtonClicked : Start");

        Thread.Sleep(3000);

        UpdateSection1Text("OnSyncDownloadButtonClicked : End");
    }

    public async void OnAsyncDownloadButtonClicked()
    {
        UpdateSection1Text("OnAsyncDownloadButtonClicked : Start");

        await Task.Delay(3000);

        UpdateSection1Text("OnAsyncDownloadButtonClicked : End");
    }

    private void UpdateSection1Text(string msg)
    {
        section1StatusText.text = msg;
        Debug.Log($"[section1] {msg}");
    }

    // Section2 Test
    private CancellationTokenSource delayCts = new CancellationTokenSource();

    public async void OnDelayClicked(int seconds)
    {
        UpdateSection2Text($"대기중: {seconds}초...");

        for (int i = seconds; i > 0; i--)
        {
            UpdateSection2Text($"남은 시간: {i}초...");
            await Task.Delay(1000);
        }

        UpdateSection2Text($"대기 완료");
    }

    public async void OnCancellableDelayClicked()
    {
        delayCts?.Cancel();
        delayCts?.Dispose();
        delayCts = new CancellationTokenSource();

        try
        {
            for (int i = 10; i > 0; i--)
            {
                delayCts.Token.ThrowIfCancellationRequested();

                UpdateSection2Text($"남은 시간: {i}초...");
                await Task.Delay(1000, delayCts.Token);
            }

            UpdateSection2Text($"대기 완료");
        }
        catch (OperationCanceledException)
        {
            UpdateSection2Text($"대기 취소");
        }
    }

    public void OnCancelClicked()
    {
        delayCts?.Cancel();
        delayCts?.Dispose();
        delayCts = new CancellationTokenSource();
    }

    private void UpdateSection2Text(string msg)
    {
        section2StatusText.text = msg;
        Debug.Log($"[section1] {msg}");
    }

    // Section3 Test
    private void ResetProgressBars()
    {
        progressBar1.value = 0;
        progressBar2.value = 0;
        progressBar3.value = 0;
    }

    public async void OnSequencialDownloadClicked()
    {
        ResetProgressBars();
        UpdateSection3Text("순차 다운로드 시작");

        float startTime = Time.time;

        await FakeDownloadAsync(progressBar1, 1, 2000);
        await FakeDownloadAsync(progressBar2, 2, 2000);
        await FakeDownloadAsync(progressBar3, 3, 2000);

        float elapsed = Time.time - startTime;
        UpdateSection3Text($"순차 다운로드 끝 : {elapsed} 초");
    }

    public async void OnParallelDownloadClicked()
    {
        ResetProgressBars();
        UpdateSection3Text("순차 다운로드 시작");

        float startTime = Time.time;

        Task task1 = FakeDownloadAsync(progressBar1, 1, 2000);
        Task task2 = FakeDownloadAsync(progressBar2, 2, 2000);
        Task task3 = FakeDownloadAsync(progressBar3, 3, 2000);

        await Task.WhenAll(task1, task2, task3);

        float elapsed = Time.time - startTime;
        UpdateSection3Text($"순차 다운로드 끝 : {elapsed} 초");
    }

    private async Task FakeDownloadAsync(Slider progressBar, int index, int durationMs)
    {
        int steps = 20;
        int delayPerStep = durationMs / steps;

        for (int i = 0; i < steps; i++) 
        {
            progressBar.value = (float)i / steps;
            await Task.Delay(delayPerStep);
        }
        progressBar.value = 1;

        Debug.Log($"[Section3] 파일 {index} 다운로드 완료");
    }

    private void UpdateSection3Text(string msg)
    {
        section3StatusText.text = msg;
        Debug.Log($"[section1] {msg}");
    }

    //Section4 Test
    private void InitTimeOutSlider()
    {
        timeOutSlider.minValue = 1f;
        timeOutSlider.maxValue = 5f;
        timeOutSlider.value = 3f;
        OnTimeOutSliderValueChanged(timeOutSlider.value);

        timeOutSlider.onValueChanged.AddListener(OnTimeOutSliderValueChanged);
    }

    private void OnTimeOutSliderValueChanged(float value)
    {
        timeOutValueText.text = $"{value} 초";
    }

    public async void OnTimeOutDownloadClicked()
    {
        Task downloadTask = Task.Delay(4000);
        Task timeOutTask = Task.Delay((int)(timeOutSlider.value * 1000));

        Task completedTask = await Task.WhenAny(downloadTask, timeOutTask);

        if(completedTask == downloadTask)
        {
            UpdateSection4Text("다운로드 완료");
        }
        else
        {
            UpdateSection4Text("타임 아웃");
        }
    }

    private void UpdateSection4Text(string msg)
    {
        section4StatusText.text = msg;
        Debug.Log($"[section1] {msg}");
    }

    // Section5 Test
    public async void OnSafeCodeClicked()
    {
        UpdateSection5Text("OnSafeCodeClicked");

        await Task.Delay(1000);

        cubeObjTr.position += Vector3.up * 0.5f;

        UpdateSection5Text("큐브 이동 완료");
    }

    public async void OnUnsafeCodeClicked()
    {
        UpdateSection5Text("OnSafeCodeClicked");

        await Task.Run(() =>
        {
            Thread.Sleep(1000);
            cubeObjTr.position += Vector3.up * 0.5f;
        });

        UpdateSection5Text("큐브 이동 완료");
    }

    private void UpdateSection5Text(string msg)
    {
        section5StatusText.text = msg;
        Debug.Log($"[section1] {msg}");
    }

    // Section6 Test
    // starttask - 진행상황 갱신, 다시 누르면 새로시작 / cancel - 진행 중지
    // gameobject 지워도 진행상황 중지
    private CancellationTokenSource delayCts2 = new CancellationTokenSource();

    private int totalTime = 5000;
    private int step = 50;

    public async void OnStartTaskClicked()
    {
        UpdateSection6Text("OnStartTaskClicked");

        cancelProgressBar.value = 0f;

        float timePerStep = (float)totalTime / step;

        try
        {
            for (int i = 0; i < step; i++)
            {
                delayCts2.Token.ThrowIfCancellationRequested();

                cancelProgressBar.value = (float)i / step;
                await Task.Delay((int)timePerStep, delayCts2.Token);
            }
            cancelProgressBar.value = 1f;
            UpdateSection6Text("Task 실행 완료");
        }
        catch (OperationCanceledException)
        {
            UpdateSection6Text("Task 실행 중지");
        }
    }

    public void OnCancelProgressClicked()
    {
        delayCts2?.Cancel();
        delayCts2?.Dispose();
        delayCts2 = new CancellationTokenSource();
    }

    private void OnDestroy()
    {
        OnCancelProgressClicked();
    }

    private void UpdateSection6Text(string msg)
    {
        section6StatusText.text = msg;
        Debug.Log($"[section1] {msg}");
    }
}
