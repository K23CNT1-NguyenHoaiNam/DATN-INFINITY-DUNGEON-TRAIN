using UnityEngine;
using InfiniteDungeon.Audio;
using InfiniteDungeon.Entities;

namespace InfiniteDungeon.Core
{
    /// <summary>
    /// Quản lý toàn bộ cấu hình đồ họa, hiệu năng, âm thanh và trải nghiệm gameplay.
    /// Tự động lưu bằng PlayerPrefs và áp dụng ngay lập tức khi khởi động game.
    /// </summary>
    public static class GameSettingsManager
    {
        public struct ResolutionOption
        {
            public int width;
            public int height;
            public string label;

            public ResolutionOption(int w, int h, string lbl)
            {
                width = w;
                height = h;
                label = lbl;
            }
        }

        public static readonly ResolutionOption[] SupportedResolutions = new[]
        {
            new ResolutionOption(1280, 720,  "1280 x 720 (HD)"),
            new ResolutionOption(1366, 768,  "1366 x 768 (WXGA)"),
            new ResolutionOption(1600, 900,  "1600 x 900 (HD+)"),
            new ResolutionOption(1920, 1080, "1920 x 1080 (Full HD)")
        };

        // DisplayMode indices: 0 = FullScreenWindow, 1 = ExclusiveFullScreen, 2 = Windowed
        public static readonly string[] DisplayModeNames =
        {
            "Toàn màn hình (Không viền)",
            "Toàn màn hình (Độc quyền)",
            "Cửa sổ (Windowed)"
        };

        // FPS limit presets: 30, 60, 120, 144, -1 (Unlimited)
        public static readonly int[] FpsOptions = { 30, 60, 120, 144, -1 };
        public static readonly string[] FpsLabels =
        {
            "30 FPS (Tiết kiệm)",
            "60 FPS (Chuẩn)",
            "120 FPS (Mượt)",
            "144 FPS (Cao)",
            "Không giới hạn"
        };

        public static readonly string[] QualityLabels =
        {
            "Thấp (Ưu tiên FPS)",
            "Trung bình",
            "Cao (Đề nghị)"
        };

        private const string KEY_DISPLAY_MODE = "Settings_DisplayMode";
        private const string KEY_RES_INDEX    = "Settings_ResolutionIdx";
        private const string KEY_VSYNC        = "Settings_VSync";
        private const string KEY_FPS_INDEX    = "Settings_FpsIdx";
        private const string KEY_QUALITY      = "Settings_Quality";
        private const string KEY_SHOW_FPS     = "Settings_ShowFps";
        private const string KEY_CAM_SHAKE    = "Settings_CamShake";
        private const string KEY_HIT_STOP     = "Settings_HitStop";
        private const string KEY_DMG_TEXT     = "Settings_DmgText";
        private const string KEY_CAM_SMOOTH   = "Settings_CamSmooth";
        private const string KEY_ATTACK_MODE  = "Settings_AttackMode";

        public static int DisplayModeIndex { get; private set; } = 0; // FullScreenWindow
        public static int ResolutionIndex  { get; private set; } = 3; // 1920x1080
        public static bool VSyncEnabled    { get; private set; } = true;
        public static int FpsIndex         { get; private set; } = 1; // 60 FPS
        public static int QualityTier      { get; private set; } = 2; // High
        public static bool ShowFpsCounter  { get; private set; } = false;

        public static bool CameraShakeEnabled   { get; private set; } = true;
        public static bool HitStopEnabled       { get; private set; } = true;
        public static bool FloatingTextEnabled  { get; private set; } = true;
        public static float CameraSmoothFactor  { get; private set; } = 1.0f; // 0.5 -> 1.5
        public static int DefaultAttackMode     { get; private set; } = 0;    // 0 = Auto, 1 = Manual

        private static bool _initialized = false;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoLoadOnBoot()
        {
            LoadAndApplyAll(applyScreenResolution: false);
        }

        public static void EnsureInitialized()
        {
            if (!_initialized)
            {
                LoadAndApplyAll(applyScreenResolution: false);
            }
        }

        public static void LoadAndApplyAll(bool applyScreenResolution = false)
        {
            _initialized = true;

            DisplayModeIndex    = Mathf.Clamp(PlayerPrefs.GetInt(KEY_DISPLAY_MODE, 0), 0, DisplayModeNames.Length - 1);
            ResolutionIndex     = Mathf.Clamp(PlayerPrefs.GetInt(KEY_RES_INDEX, 3), 0, SupportedResolutions.Length - 1);
            VSyncEnabled        = PlayerPrefs.GetInt(KEY_VSYNC, 1) == 1;
            FpsIndex            = Mathf.Clamp(PlayerPrefs.GetInt(KEY_FPS_INDEX, 1), 0, FpsOptions.Length - 1);
            QualityTier         = Mathf.Clamp(PlayerPrefs.GetInt(KEY_QUALITY, 2), 0, QualityLabels.Length - 1);
            ShowFpsCounter      = PlayerPrefs.GetInt(KEY_SHOW_FPS, 0) == 1;

            CameraShakeEnabled  = PlayerPrefs.GetInt(KEY_CAM_SHAKE, 1) == 1;
            HitStopEnabled      = PlayerPrefs.GetInt(KEY_HIT_STOP, 1) == 1;
            FloatingTextEnabled = PlayerPrefs.GetInt(KEY_DMG_TEXT, 1) == 1;
            CameraSmoothFactor  = Mathf.Clamp(PlayerPrefs.GetFloat(KEY_CAM_SMOOTH, 1.0f), 0.5f, 1.5f);
            DefaultAttackMode   = Mathf.Clamp(PlayerPrefs.GetInt(KEY_ATTACK_MODE, 0), 0, 1);

            ApplyGraphicsAndPerformance(applyScreenResolution);
            ApplyGameplaySettings();
        }

        public static void SetDisplayMode(int index)
        {
            DisplayModeIndex = Mathf.Clamp(index, 0, DisplayModeNames.Length - 1);
            PlayerPrefs.SetInt(KEY_DISPLAY_MODE, DisplayModeIndex);
            PlayerPrefs.Save();
            ApplyGraphicsAndPerformance(applyScreenResolution: true);
        }

        public static void SetResolution(int index)
        {
            ResolutionIndex = Mathf.Clamp(index, 0, SupportedResolutions.Length - 1);
            PlayerPrefs.SetInt(KEY_RES_INDEX, ResolutionIndex);
            PlayerPrefs.Save();
            ApplyGraphicsAndPerformance(applyScreenResolution: true);
        }

        public static void SetVSync(bool enabled)
        {
            VSyncEnabled = enabled;
            PlayerPrefs.SetInt(KEY_VSYNC, enabled ? 1 : 0);
            PlayerPrefs.Save();
            ApplyGraphicsAndPerformance(applyScreenResolution: false);
        }

        public static void SetFpsLimit(int index)
        {
            FpsIndex = Mathf.Clamp(index, 0, FpsOptions.Length - 1);
            PlayerPrefs.SetInt(KEY_FPS_INDEX, FpsIndex);
            PlayerPrefs.Save();
            ApplyGraphicsAndPerformance(applyScreenResolution: false);
        }

        public static void SetQualityTier(int tier)
        {
            QualityTier = Mathf.Clamp(tier, 0, QualityLabels.Length - 1);
            PlayerPrefs.SetInt(KEY_QUALITY, QualityTier);
            PlayerPrefs.Save();
            ApplyGraphicsAndPerformance(applyScreenResolution: false);
        }

        public static void SetShowFpsCounter(bool enabled)
        {
            ShowFpsCounter = enabled;
            PlayerPrefs.SetInt(KEY_SHOW_FPS, enabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        public static void SetCameraShake(bool enabled)
        {
            CameraShakeEnabled = enabled;
            PlayerPrefs.SetInt(KEY_CAM_SHAKE, enabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        public static void SetHitStop(bool enabled)
        {
            HitStopEnabled = enabled;
            PlayerPrefs.SetInt(KEY_HIT_STOP, enabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        public static void SetFloatingText(bool enabled)
        {
            FloatingTextEnabled = enabled;
            PlayerPrefs.SetInt(KEY_DMG_TEXT, enabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        public static void SetCameraSmoothFactor(float factor)
        {
            CameraSmoothFactor = Mathf.Clamp(factor, 0.5f, 1.5f);
            PlayerPrefs.SetFloat(KEY_CAM_SMOOTH, CameraSmoothFactor);
            PlayerPrefs.Save();
            ApplyGameplaySettings();
        }

        public static void SetDefaultAttackMode(int mode)
        {
            DefaultAttackMode = Mathf.Clamp(mode, 0, 1);
            PlayerPrefs.SetInt(KEY_ATTACK_MODE, DefaultAttackMode);
            PlayerPrefs.Save();
            ApplyGameplaySettings();
        }

        public static void ResetToDefaults()
        {
            DisplayModeIndex    = 0;
            ResolutionIndex     = 3;
            VSyncEnabled        = true;
            FpsIndex            = 1;
            QualityTier         = 2;
            ShowFpsCounter      = false;
            CameraShakeEnabled  = true;
            HitStopEnabled      = true;
            FloatingTextEnabled = true;
            CameraSmoothFactor  = 1.0f;
            DefaultAttackMode   = 0;

            PlayerPrefs.SetInt(KEY_DISPLAY_MODE, DisplayModeIndex);
            PlayerPrefs.SetInt(KEY_RES_INDEX, ResolutionIndex);
            PlayerPrefs.SetInt(KEY_VSYNC, 1);
            PlayerPrefs.SetInt(KEY_FPS_INDEX, FpsIndex);
            PlayerPrefs.SetInt(KEY_QUALITY, QualityTier);
            PlayerPrefs.SetInt(KEY_SHOW_FPS, 0);
            PlayerPrefs.SetInt(KEY_CAM_SHAKE, 1);
            PlayerPrefs.SetInt(KEY_HIT_STOP, 1);
            PlayerPrefs.SetInt(KEY_DMG_TEXT, 1);
            PlayerPrefs.SetFloat(KEY_CAM_SMOOTH, CameraSmoothFactor);
            PlayerPrefs.SetInt(KEY_ATTACK_MODE, DefaultAttackMode);
            PlayerPrefs.Save();

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetMasterVolume(1.0f);
                AudioManager.Instance.SetMusicVolume(0.65f);
                AudioManager.Instance.SetSfxVolume(0.85f);
            }

            ApplyGraphicsAndPerformance(applyScreenResolution: true);
            ApplyGameplaySettings();
        }

        public static FullScreenMode GetCurrentUnityFullScreenMode()
        {
            switch (DisplayModeIndex)
            {
                case 1: return FullScreenMode.ExclusiveFullScreen;
                case 2: return FullScreenMode.Windowed;
                default: return FullScreenMode.FullScreenWindow;
            }
        }

        public static void ApplyGraphicsAndPerformance(bool applyScreenResolution)
        {
            // 1. Quality Tier (mapping 3 UI tiers across available Unity quality levels)
            string[] names = QualitySettings.names;
            if (names != null && names.Length > 0)
            {
                int targetQualityIdx = 0;
                if (QualityTier == 0) targetQualityIdx = 0;
                else if (QualityTier == 1) targetQualityIdx = names.Length / 2;
                else targetQualityIdx = names.Length - 1;

                QualitySettings.SetQualityLevel(Mathf.Clamp(targetQualityIdx, 0, names.Length - 1), true);
            }

            // 2. V-Sync (re-apply after SetQualityLevel so Quality preset doesn't overwrite user preference)
            QualitySettings.vSyncCount = VSyncEnabled ? 1 : 0;

            // 3. FPS Target (effective when V-Sync is OFF, though setting it explicitly is safe)
            int targetFps = FpsOptions[FpsIndex];
            Application.targetFrameRate = VSyncEnabled ? -1 : targetFps;

            // 4. Resolution & Display Mode
            if (applyScreenResolution && !Application.isEditor)
            {
                var res = SupportedResolutions[ResolutionIndex];
                Screen.SetResolution(res.width, res.height, GetCurrentUnityFullScreenMode());
            }
            else if (applyScreenResolution)
            {
                // Trong Unity Editor: cập nhật fullScreenMode an toàn (GameView tự điều chỉnh theo aspect)
                Screen.fullScreenMode = GetCurrentUnityFullScreenMode();
            }
        }

        public static void ApplyGameplaySettings()
        {
            if (CameraFollow2D.Instance != null)
            {
                CameraFollow2D.Instance.smoothSpeed = 8f * CameraSmoothFactor;
            }

            if (PlayerController2D.Instance != null)
            {
                PlayerController2D.Instance.currentAttackMode = (DefaultAttackMode == 1)
                    ? PlayerController2D.AttackMode.MANUAL_LEFT_CLICK
                    : PlayerController2D.AttackMode.AUTO_STATIONARY;
            }
        }
    }
}
