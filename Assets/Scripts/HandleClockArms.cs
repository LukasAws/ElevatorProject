using UnityEngine;

public class HandleClockArms : MonoBehaviour
{
    [SerializeField] private GameObject hourArm;
    [SerializeField] private GameObject minuteArm;

    private void Update()
    {
        RotateMinuteArm(GameTime.currentMinute);
        RotateHourArm(GameTime.currentHour, GameTime.currentMinute);
    }

    public void RotateMinuteArm(float minutes)
    {
        float minuteAngle = (minutes / 60f) * 360f;
        minuteArm.transform.localRotation = Quaternion.Euler(0, 0, minuteAngle);
    }

    public void RotateHourArm(float hours, float minutes)
    {
        float hourAngle = ((hours % 12) / 12f) * 360f + (minutes / 60f) * (360f / 12f);
        hourArm.transform.localRotation = Quaternion.Euler(0, 0, hourAngle);
    }
}
