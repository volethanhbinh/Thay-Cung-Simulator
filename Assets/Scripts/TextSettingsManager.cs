using UnityEngine;
using UnityEngine.UI; // Thư viện để can thiệp vào component Image của nút

public class TextSettingsManager : MonoBehaviour
{
    [Header("Giao diện Nút bấm")]
    public Image btnSlow;
    public Image btnNormal;
    public Image btnFast;

    [Header("Màu sắc trạng thái")]
    public Color selectedColor = Color.yellow; // Màu khi được chọn (ví dụ Vàng)
    public Color unselectedColor = Color.white; // Màu lúc bình thường (Trắng)

    [Header("Thông số Tốc độ (Giây/Ký tự)")]
    public float slowSpeed = 0.08f;
    public float normalSpeed = 0.04f;
    public float fastSpeed = 0.015f;

    void Start()
    {
        // Lấy tốc độ đã lưu từ trước (nếu chưa có thì mặc định là Tốc độ Vừa)
        float savedSpeed = PlayerPrefs.GetFloat("TextSpeed", normalSpeed);
        UpdateUI(savedSpeed);
    }

    // --- 3 HÀM NÀY SẼ GẮN VÀO 3 NÚT BẤM ---
    public void SetSpeedSlow()
    {
        SaveSpeed(slowSpeed);
    }

    public void SetSpeedNormal()
    {
        SaveSpeed(normalSpeed);
    }

    public void SetSpeedFast()
    {
        SaveSpeed(fastSpeed);
    }

    // --- HÀM XỬ LÝ LƯU & CẬP NHẬT MÀU SẮC ---
    private void SaveSpeed(float speed)
    {
        PlayerPrefs.SetFloat("TextSpeed", speed); // Ghi vào sổ
        PlayerPrefs.Save(); // Chốt sổ
        UpdateUI(speed); // Đổi màu nút
    }

    private void UpdateUI(float currentSpeed)
    {
        // 1. Tẩy trắng toàn bộ 3 nút trước
        btnSlow.color = unselectedColor;
        btnNormal.color = unselectedColor;
        btnFast.color = unselectedColor;

        // 2. Kiểm tra xem tốc độ hiện tại trùng với mốc nào thì tô màu nút đó
        // (Dùng Mathf.Approximately để so sánh số thập phân trong C# cho chuẩn xác)
        if (Mathf.Approximately(currentSpeed, slowSpeed))
        {
            btnSlow.color = selectedColor;
        }
        else if (Mathf.Approximately(currentSpeed, normalSpeed))
        {
            btnNormal.color = selectedColor;
        }
        else if (Mathf.Approximately(currentSpeed, fastSpeed))
        {
            btnFast.color = selectedColor;
        }
    }
}