using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MinHand : MonoBehaviour
{

    private bool isDragging = false;
    private Camera cam;
    public SpriteRenderer minRendererCurrent;
    public SpriteRenderer minRendererNext;
    public List<Sprite> minSprite;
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
    public void RotateMinHand(GameObject center, GameObject hour)
    {
        if (!isDragging)
            return;
        Vector3 mousePos = Input.mousePosition;


        Vector3 worldPos = cam.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, center.transform.position.z - cam.transform.position.z));
        Vector2 direction = worldPos - center.transform.position;

        // Góc hiện tại con trỏ chuột
        float mouseAngle = -Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;

        // Góc kim phút hiện tại giống Inspector
        float angleMinZ = Mathf.DeltaAngle(0f, transform.eulerAngles.z);

        // Delta góc
        float deltaAngle = Mathf.DeltaAngle(angleMinZ, mouseAngle);

        if (Mathf.Abs(deltaAngle) > 0.01f)
        {
            // Xoay kim phút
            transform.Rotate(0f, 0f, deltaAngle);
            RotateHandAuto.angleMin += Mathf.Abs(deltaAngle);
            if (RotateHandAuto.angleMin > 15f)
            {
                Debug.Log("Thay đổi ảnh kim giờ");
                Debug.Log("Thay đổi ảnh kim phút");
                RotateHandAuto.angleMin = 0f;
            }

            // Xoay kim giờ theo tỉ lệ
            if (hour != null)
                hour.transform.Rotate(0f, 0f, deltaAngle / 12f);
        }
    }
}
