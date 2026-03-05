using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameTime : MonoBehaviour
{
    public static GameTime Instance { get; private set; }

    public static float minuteTimeScale = 2.5f;
    public static float timeScale = 1f;

    public int startHour = 8;
    public int startMinute = 0;
    public int endHour = 18;
    public int endMinute = 0;
    public static int currentHour;
    public static float currentMinute;

    public delegate void TimeEvent();
    public event TimeEvent endOfTimeReached = EndOfTimeReached;

    static void EndOfTimeReached()
    {
        Debug.Log("Event triggered");
    }

    bool indefiniteTime = false;

    private void OnEnable()
    {
        Instance = this;
    }

    private void Start()
    {
        currentHour = startHour;
        currentMinute = startMinute;
    }

    private void Update()
    {   
        if(currentHour == endHour && currentMinute >= endMinute)
        {
            timeScale = 0f;
            endOfTimeReached?.Invoke();
        }

        LoopOver();

    }

    public string GetTimeAsString()
    {
        return currentHour.ToString("00") + ":" + Mathf.FloorToInt(currentMinute).ToString("00");
    }

    public float GetTimeInMinutes()
    {
        return currentHour * 60f + currentMinute;
    }

    private void LoopOver()
    {
        if (currentHour >= 24)
        {
            currentHour = currentHour % 24;
        }

        if (currentMinute >= 60)
        {
            currentHour += Mathf.FloorToInt(currentMinute / 60f);
            currentMinute = currentMinute % 60f;
        }
        else
            currentMinute += Time.deltaTime * timeScale * minuteTimeScale;
    }
}