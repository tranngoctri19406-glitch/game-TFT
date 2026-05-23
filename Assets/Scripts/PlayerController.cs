using UnityEngine;

// ============================================================
//  PLAYER CONTROLLER - Code di chuyển theo chuột cho game TFT
// ============================================================

public class PlayerController : MonoBehaviour
{
    [Header("⚙️ Cài đặt Di chuyển")]
    public float moveSpeed = 5f;

    // BIẾN NỘI BỘ
    private Vector3 targetPosition;


    // ============================================================
    //  START() - Chạy 1 LẦN DUY NHẤT khi game bắt đầu
    // ============================================================
    
    void Start()
    {
        // Đặt vị trí mục tiêu ban đầu là vị trí hiện tại của nhân vật
        targetPosition = transform.position;
    }


    // ============================================================
    //  UPDATE() - Chạy MỖI KHUNG HÌNH (60 lần/giây)
    // ============================================================
    
    void Update()
    {
        // === KIỂM TRA INPUT ===
        if (Input.GetMouseButtonDown(0))
        {
            SetTargetPosition();
        }

        // === DI CHUYỂN NHÂN VẬT ===
        MoveToTarget();
    }


    // ============================================================
    //  SETTARGETPOSITION() - Xác định vị trí bấm chuột
    // ============================================================
    
    void SetTargetPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f, LayerMask.GetMask("Default")))
        {
            // 🍄 FIX 1: Giữ nguyên Y (chiều cao) của nhân vật
            // Chỉ lấy X và Z từ điểm chạm, giữ Y = 0 (hoặc chiều cao ban đầu)
            targetPosition = new Vector3(hit.point.x, 0f, hit.point.z);
        }
    }


    // ============================================================
    //  MOVETOTARGET() - Di chuyển nhân vật đến vị trí đích
    // ============================================================
    
    void MoveToTarget()
    {
        // KIỂM TRA: Nếu nhân vật chưa đến đích
        if (Vector3.Distance(transform.position, targetPosition) > 0.1f)
        {
            // === Tính hướng di chuyển ===
            Vector3 direction = targetPosition - transform.position;
            
            // 🍄 FIX 2: Ép hướng Y về 0 để nhân vật không đi lên/xuống
            direction.y = 0f;
            
            direction.Normalize();

            // === Di chuyển nhân vật ===
            transform.position += direction * moveSpeed * Time.deltaTime;
            
            // 🍄 FIX 3: Xoay nhân vật nhìn về hướng di chuyển
            // nhưng chỉ xoay theo trục Y (không xoay ngang hay gập đầu)
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                // Giữ nguyên trục X và Z, chỉ xoay trục Y
                targetRotation = Quaternion.Euler(0f, targetRotation.eulerAngles.y, 0f);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
            }
        }
    }
}