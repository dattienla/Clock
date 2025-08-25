using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System;

public class RotateHandAuto : MonoBehaviour
{
    public GameObject min;
    public GameObject hour;
    public GameObject center;
    public float speed;
    public bool auto;
    HourHand hourHand;
    MinHand minHand;
    public static float angleMin;
    int indexCurrent = 0;
    int indexNext = 1;
    float angleDis;
    float timer;
    void Start()
    {
        hourHand = hour.GetComponent<HourHand>();
        minHand = min.GetComponent<MinHand>();
    }
    private void Update()
    {
        if (auto)
        {
            RotateHandsAuto();
            Debug.Log("Bây giờ là: " + GetTimer()[0] + " giờ " + GetTimer()[1] + " phút");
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
        timer += Time.deltaTime;
        if (angleMin > 15f)
        {
            Debug.Log("Thay đổi ảnh kim giờ");
            SwitchImage(hourHand.hourRendererCurrent, hourHand.hourRendererNext, hourHand.hourSprite, indexCurrent, indexNext, timer / 2f);
            //  hourHand.hourRenderer.sprite = hourHand.hourSprite[index];
            Debug.Log("Thay đổi ảnh kim phút");
            //  minHand.minRenderer.sprite = minHand.minSprite[index];
            SwitchImage(minHand.minRendererCurrent, minHand.minRendererNext, minHand.minSprite, indexCurrent, indexNext, timer / 2f);
            angleMin = 0f;
            timer = 0f;
            indexCurrent++;
            indexNext = indexCurrent + 1;
            if (indexCurrent >= hourHand.hourSprite.Count - 1)
            {
                indexNext = 0;
            }
            if (indexCurrent >= hourHand.hourSprite.Count)
            {
                indexCurrent = 0;
            }
        }
    }
    public void SwitchImage(SpriteRenderer renCurrent, SpriteRenderer renNext, List<Sprite> sprites, int indexCurrent, int indexNext, float dur)
    {
        // fade out 
        renCurrent.sprite = sprites[indexCurrent];
        renCurrent.color = new Color(1, 1, 1, 1);
        renCurrent.DOColor(new Color(1, 1, 1, 0), dur / 2f).OnComplete(() =>
        {
        });
        // fade in
        renNext.sprite = sprites[indexNext];
        renNext.color = new Color(1, 1, 1, 0);
        renNext.DOColor(new Color(1, 1, 1, 1), dur).OnComplete(() =>
        {
        });
    }

    // Lấy ra thời gian
    public List<int> GetTimer()
    {
        List<int> timer = new List<int>();
        float angleMinZ = Mathf.DeltaAngle(0f, min.transform.eulerAngles.z);
        if (angleMinZ >= 0f)
            angleMinZ -= 360f;
        float angleHourZ = Mathf.DeltaAngle(0f, hour.transform.eulerAngles.z);
        if (angleHourZ >= 0f)
            angleHourZ -= 360f;
        int minTimer = -(int)(angleMinZ / 6f);
        int hourTimer = -(int)(angleHourZ / 30f);
        timer.Add(hourTimer);
        timer.Add(minTimer);
        return timer;
    }
    private float GetAngleDis()
    {
        float angleMinZ = Mathf.DeltaAngle(0f, min.transform.eulerAngles.z);
        if (angleMinZ >= 0f)
            angleMinZ -= 360f;
        float angleHourZ = Mathf.DeltaAngle(0f, hour.transform.eulerAngles.z);
        if (angleHourZ >= 0f)
            angleHourZ -= 360f;
        angleDis = angleHourZ - angleMinZ;
        if (angleDis < 0f)
            angleDis += 360f;
        return angleDis;
    }

}
