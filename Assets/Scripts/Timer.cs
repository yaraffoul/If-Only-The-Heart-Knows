using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
public Slider timerSlider;

public float time;
public float gameTime;

public bool TimerOver;
public bool isEnabled;

// Start is called before the first frame update
    void Start()
    {
        time = gameTime;
        TimerOver = false;
        isEnabled = true;
        timerSlider.maxValue = time;
        timerSlider.value = time;
    }

    // Update is called once per frame
    void Update()
    {
        if(isEnabled == false)
        {
            return;
        }
        time -= Time.deltaTime;


        if (time <= 0)
        {
            TimerOver = true;
        }

        if (TimerOver == false)
        {
            
            timerSlider.value = time;
        }
    }

    public void restartTimer(float gameTime)
    {
        TimerOver = false;
        timerSlider.value = gameTime;
        time = gameTime;
    }
    public void SetNewGameTimer(float gameTime)
    {
        gameTime = gameTime;
        timerSlider.maxValue = gameTime;
    }
}
