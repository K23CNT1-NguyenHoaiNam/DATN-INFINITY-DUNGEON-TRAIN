namespace InfiniteDungeon.UI
{
    /// <summary>
    /// BẢNG CẤU HÌNH KÍCH THƯỚC CHỮ TOÀN BỘ GAME (CENTRALIZED FONT SIZE CONFIGURATION)
    /// Bạn có thể trực tiếp chỉnh sửa các con số tại đây để thay đổi kích cỡ chữ mong muốn.
    /// </summary>
    public static class UIFontConfig
    {
        // =========================================================================
        // 1. GIAO DIỆN CHÍNH TRONG TRẬN ĐẤU (IN-GAME HUD) - File: HUDManager.cs
        // =========================================================================
        /// <summary>Cỡ chữ hiển thị Máu (HP: 100/100) trên thanh máu</summary>
        public const float HUD_HP_FONT_SIZE = 17f;

        /// <summary>Cỡ chữ Cấp độ nhân vật (CẤP 1)</summary>
        public const float HUD_LEVEL_FONT_SIZE = 18f;

        /// <summary>Cỡ chữ hiển thị Vàng tích lũy</summary>
        public const float HUD_GOLD_FONT_SIZE = 17f;

        /// <summary>Cỡ chữ số thứ tự Toa tàu (TOA 1)</summary>
        public const float HUD_CARRIAGE_FONT_SIZE = 19f;

        /// <summary>Cỡ chữ hiển thị Đợt quái (ĐỢT 1/2)</summary>
        public const float HUD_WAVE_FONT_SIZE = 16f;

        /// <summary>Cỡ chữ thanh hướng dẫn phím điều khiển dưới đáy màn hình</summary>
        public const float HUD_GUIDE_BANNER_FONT_SIZE = 16f;

        /// <summary>Cỡ chữ biểu ngữ thông báo đợt quái / dọn sạch toa</summary>
        public const float HUD_WAVE_BANNER_FONT_SIZE = 34f;


        // =========================================================================
        // 2. GIAO DIỆN TÚI ĐỒ VÀ TRANG BỊ (INVENTORY UI) - File: InventoryUI.cs
        // =========================================================================
        /// <summary>Tiêu đề bảng túi đồ (TÚI ĐỒ NHÂN VẬT)</summary>
        public const float INV_TITLE_FONT_SIZE = 28f;

        /// <summary>Tiêu đề các mục con: TRANG BỊ ĐANG MẶC, TÚI ĐỒ (8 Ô)</summary>
        public const float INV_HEADER_FONT_SIZE = 20f;

        /// <summary>Chữ danh sách bảng thông số nhân vật (Sát thương, Máu, Bạo kích, Tốc độ...)</summary>
        public const float INV_STATS_FONT_SIZE = 16.5f;

        /// <summary>Tiêu đề khung giải thích trang bị / vật phẩm khi rê chuột (Tooltip Title)</summary>
        public const float INV_TOOLTIP_TITLE_FONT_SIZE = 20f;

        /// <summary>Nội dung mô tả chỉ số trong khung giải thích (Tooltip Description)</summary>
        public const float INV_TOOLTIP_DESC_FONT_SIZE = 16f;

        /// <summary>Số lượng cộng dồn trên ô đồ (10x)</summary>
        public const float INV_SLOT_STACK_FONT_SIZE = 15f;


        // =========================================================================
        // 3. BẢNG CHỌN NÂNG CẤP KHI LÊN CẤP (LEVEL UP MODAL) - File: LevelUpUI.cs
        // =========================================================================
        /// <summary>Tiêu đề bảng lên cấp (LÊN CẤP! CHỌN KỸ NĂNG NÂNG CẤP)</summary>
        public const float LEVELUP_TITLE_FONT_SIZE = 32f;

        /// <summary>Phụ đề hướng dẫn chọn nâng cấp ([1] / [2] / [3])</summary>
        public const float LEVELUP_SUBTITLE_FONT_SIZE = 18f;

        /// <summary>Tên kỹ năng trên mỗi thẻ lựa chọn</summary>
        public const float LEVELUP_CARD_TITLE_FONT_SIZE = 18f;

        /// <summary>Mô tả chi tiết tác dụng của kỹ năng trên thẻ</summary>
        public const float LEVELUP_CARD_DESC_FONT_SIZE = 14.5f;


        // =========================================================================
        // 4. BẢNG CHỌN VŨ KHÍ KHỞI ĐẦU (WEAPON SELECT) - File: WeaponSelectUI.cs
        // =========================================================================
        /// <summary>Tên vũ khí lựa chọn ([1] KIẾM THÉP, [2] CUNG THỢ SĂN...)</summary>
        public const float WEAPON_SELECT_TITLE_FONT_SIZE = 18f;

        /// <summary>Mô tả phong cách chiến đấu của vũ khí</summary>
        public const float WEAPON_SELECT_DESC_FONT_SIZE = 14.5f;

        /// <summary>Thông số cơ bản của vũ khí (ST, Tốc đánh, Tầm xa, Độ bền...)</summary>
        public const float WEAPON_SELECT_STATS_FONT_SIZE = 14f;


        // =========================================================================
        // 5. CÁC MENU TẠM DỪNG VÀ KẾT THÚC GAME - Files: PauseUI.cs, GameOverUI.cs
        // =========================================================================
        /// <summary>Tiêu đề bảng tạm dừng (TẠM DỪNG)</summary>
        public const float PAUSE_TITLE_FONT_SIZE = 32f;

        /// <summary>Chữ trên các nút bấm tạm dừng (TIẾP TỤC, CHƠI LẠI)</summary>
        public const float PAUSE_BUTTON_FONT_SIZE = 20f;

        /// <summary>Chữ tóm tắt thành tích khi Game Over</summary>
        public const float GAMEOVER_STATS_FONT_SIZE = 22f;


        // =========================================================================
        // 6. CHỮ NỔI TRONG THẾ GIỚI 2D (WORLD SPACE FLOATING TEXTS)
        // Files: FloatingTextManager2D.cs, FloorItemPickup2D.cs, RewardChest2D.cs, CarriageDoorTrigger2D.cs
        // =========================================================================
        /// <summary>Chữ số sát thương thường nhảy trên đầu quái</summary>
        public const float WORLD_DAMAGE_FONT_SIZE = 4.5f;

        /// <summary>Chữ số sát thương Bạo Kích (Vàng) nhảy trên đầu quái</summary>
        public const float WORLD_CRIT_DAMAGE_FONT_SIZE = 6.0f;

        /// <summary>Chữ số hồi máu (+HP xanh lá)</summary>
        public const float WORLD_HEAL_FONT_SIZE = 4.8f;

        /// <summary>Tên vật phẩm rơi trên mặt sàn toa tàu</summary>
        public const float WORLD_FLOOR_ITEM_FONT_SIZE = 4.0f;

        /// <summary>Nhãn thông báo mở rương báu ([F] Mở Rương Báu)</summary>
        public const float WORLD_CHEST_PROMPT_FONT_SIZE = 4.5f;

        /// <summary>Nhãn thông báo cửa bước sang toa kế tiếp</summary>
        public const float WORLD_DOOR_PROMPT_FONT_SIZE = 4.5f;
    }
}
