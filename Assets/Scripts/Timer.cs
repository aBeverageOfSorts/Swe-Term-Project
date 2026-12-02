using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public Text txt;
    //dont overwrite these variables
    private float time;

    public float GetTime()
    {
        return time;
    }

    //start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    //update is called once per frame
    void Update()
    {   
        //guys dont change these lines
        //dont use real time because real time is unaffected by timescale
        //using timeSinceLevelLoad so time on the login screen doesnt count
        time = Time.timeSinceLevelLoad;
        //txt.text = "Time since game started: " + time.ToString();
        //our version, shows Time 1:23.45
        txt.text = "Time " + FormatTime(time);
    }

    //turns seconds into m:ss.hh
    public static string FormatTime(float seconds)
    {
        //work in hundredths so it never shows 60.00
        int total = Mathf.FloorToInt(seconds * 100f);
        int minutes = total / 6000;
        int secs = (total / 100) % 60;
        int hundredths = total % 100;
        return minutes + ":" + secs.ToString("00") + "." + hundredths.ToString("00");
    }
}
