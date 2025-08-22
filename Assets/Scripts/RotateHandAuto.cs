using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateHandAuto : MonoBehaviour
{
    public GameObject min;
    public GameObject hour;
    public GameObject center;
    public float speed;
    public bool auto;
    HourHand hourHand;
    MinHand minHand;
    float angleMin;
    int i = 1;
    void Start()
    {
        hourHand = hour.GetComponent<HourHand>();
        minHand = min.GetComponent<MinHand>();
        hourHand.hourRenderer.sprite = hourHand.hourSprite[0];
    }
    private void Update()
    {
        if (auto)
        {
            RotateHandsAuto();
        }
        else
        {
            hourHand.RotateHourHand(center, min);
            minHand.RotateMinHand(center, hour);
        }
    }

    private void RotateHandsAuto()
    {
        // quay kim giờ
        hour.transform.Rotate(0, 0, -speed * Time.deltaTime);
        // quay kim phút
        min.transform.Rotate(0, 0, -speed * Time.deltaTime * 12f);
        angleMin += speed * Time.deltaTime * 12f;
        if (angleMin > 30f)
        {
            Debug.Log("Thay đổi ảnh kim giờ");
            Debug.Log("Thay đổi ảnh kim phút");
            angleMin = 0f;
        }
    }

}
