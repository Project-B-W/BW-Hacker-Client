using UnityEngine;

/// <summary>
/// playerSlot(1~4)의 월드 고정 위치.
/// 슬롯 1=좌상, 2=우상, 3=좌하, 4=우하.
/// 우측 UI 패널(폭 약 380px)을 피해 좌우 대칭 배치.
/// 카메라 orthographicSize=5, aspect≈1.32 → 화면 가로 ±6.6 / 세로 ±5.
/// 우측 패널이 월드 좌표 기준 약 2.5 유닛을 차지하므로 우측 플레이어는 x≤3.5.
/// 모든 클라이언트가 동일한 값을 사용한다.
/// </summary>
public static class PlayerSlotLayout
{
    // 캔버스 기준 1920×1080, 카메라 orthographicSize=5 aspect≈1.32
    // → 월드 폭 ±6.6 / 높이 ±5.
    // 우측 패널(380px) = 약 2.6 유닛 → 우측 플레이어 x ≤ 3.5
    private static readonly Vector2[] Positions = new Vector2[]
    {
        Vector2.zero,              // 0번 — 미사용 (슬롯은 1-based)
        new Vector2(-5f,  3.2f),   // 슬롯 1 — 좌상
        new Vector2( 3.2f,  3.2f), // 슬롯 2 — 우상
        new Vector2(-5f, -3.2f),   // 슬롯 3 — 좌하
        new Vector2( 3.2f, -3.2f), // 슬롯 4 — 우하
    };

    public static Vector2 GetPosition(int playerSlot)
    {
        if (playerSlot < 1 || playerSlot >= Positions.Length)
        {
            return Vector2.zero;
        }

        return Positions[playerSlot];
    }

    public static readonly Color[] SlotColors = new Color[]
    {
        Color.white,
        new Color(0.15f, 0.15f, 0.15f, 1f),  // 슬롯 1 — 검정 (내 플레이어 기본색)
        new Color(0.15f, 0.35f, 1f,    1f),  // 슬롯 2 — 파랑
        new Color(0.85f, 0.2f,  0.2f,  1f),  // 슬롯 3 — 빨강
        new Color(0.2f,  0.7f,  0.2f,  1f),  // 슬롯 4 — 초록
    };

    public static Color GetColor(int playerSlot)
    {
        if (playerSlot < 1 || playerSlot >= SlotColors.Length)
        {
            return Color.white;
        }

        return SlotColors[playerSlot];
    }
}
