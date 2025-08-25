using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HourHand : MonoBehaviour
{
    private bool isDragging = false;
    private Camera cam;
    public SpriteRenderer hourRendererCurrent;
    public SpriteRenderer hourRendererNext;
    public List<Sprite> hourSprite;

    private void Awake()
    {
        cam = Camera.main;
    }

    private void OnMouseDown()
    {
        isDragging = true;
    }
    private void OnMouseUp()
    {
        isDragging = false;
    }
    public void RotateHourHand(GameObject center, GameObject min)
    {
        if (!isDragging)
            return;
        Vector3 mousePos = Input.mousePosition;


        Vector3 worldPos = cam.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, center.transform.position.z - cam.transform.position.z));
        Vector2 direction = worldPos - center.transform.position;

        // Góc hiện tại con trỏ chuột
        float mouseAngle = -Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;

        // Góc kim giờ hiện tại giống Inspector
        float angleMinZ = Mathf.DeltaAngle(0f, transform.eulerAngles.z);

        // Delta góc
        float deltaAngle = Mathf.DeltaAngle(angleMinZ, mouseAngle);

        if (Mathf.Abs(deltaAngle) > 0.01f)
        {
            // Xoay kim giờ
            transform.Rotate(0f, 0f, deltaAngle);

            // Xoay kim phút theo tỉ lệ
            if (min != null)
                min.transform.Rotate(0f, 0f, deltaAngle * 12f);
            RotateHandAuto.angleMin += Mathf.Abs(deltaAngle) * 12f;
            if (RotateHandAuto.angleMin > 15f)
            {
                Debug.Log("Thay đổi ảnh kim giờ");
                Debug.Log("Thay đổi ảnh kim phút");
                RotateHandAuto.angleMin = 0f;
            }
        }
    }
}
