using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Database;
using InfiniteDungeon.Entities;

namespace InfiniteDungeon.UI
{
    public class WeaponSelectUI : MonoBehaviour
    {
        private static WeaponSelectUI _instance;
        public static WeaponSelectUI Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<WeaponSelectUI>(true);
                }
                return _instance;
            }
            private set => _instance = value;
        }

        public GameObject modalRoot;

        [Header("Card 1 - Sword")]
        public Button btnSword;
        public TextMeshProUGUI textSwordTitle;
        public TextMeshProUGUI textSwordDesc;
        public TextMeshProUGUI textSwordStats;

        [Header("Card 2 - Bow")]
        public Button btnBow;
        public TextMeshProUGUI textBowTitle;
        public TextMeshProUGUI textBowDesc;
        public TextMeshProUGUI textBowStats;

        [Header("Card 3 - Wand")]
        public Button btnWand;
        public TextMeshProUGUI textWandTitle;
        public TextMeshProUGUI textWandDesc;
        public TextMeshProUGUI textWandStats;

        private bool _isChosen = false;
        private float _openTime = 0f;

        public bool IsOpen => modalRoot != null && modalRoot.activeSelf && !_isChosen && (PlayerController2D.Instance?.Run?.equippedWeapon == null);

        private void Awake()
        {
            _instance = this;
            if (modalRoot == null) modalRoot = gameObject;
        }

        private void Start()
        {
            var player = PlayerController2D.Instance;
            if (player != null && player.Run != null && player.Run.equippedWeapon != null)
            {
                _isChosen = true;
                if (modalRoot != null) modalRoot.SetActive(false);
                return;
            }

            // If MainMenu is currently open, stay hidden until user clicks "BẮT ĐẦU CHƠI"
            if (MainMenuUI.Instance != null && MainMenuUI.Instance.IsOpen)
            {
                if (modalRoot != null) modalRoot.SetActive(false);
                return;
            }

            // If no MainMenu is open and no weapon is equipped, show weapon select immediately
            if (!_isChosen && (player == null || player.Run == null || player.Run.equippedWeapon == null))
            {
                Show();
            }
        }

        public void Show()
        {
            if (modalRoot == null) modalRoot = gameObject;
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            if (modalRoot != null)
            {
                modalRoot.SetActive(true);
                modalRoot.transform.SetAsLastSibling();

                // Đảm bảo ảnh nền modalRoot không chặn raycast đến các thẻ bài
                var rootImg = modalRoot.GetComponent<Image>();
                if (rootImg != null) rootImg.raycastTarget = false;
            }
            _isChosen = false;
            _openTime = Time.unscaledTime;
            Time.timeScale = 0f;
            GameFontManager.ApplyFontToScene();

            if (btnSword == null && modalRoot != null)
            {
                var buttons = modalRoot.GetComponentsInChildren<Button>(true);
                if (buttons.Length >= 3)
                {
                    btnSword = buttons[0];
                    btnBow = buttons[1];
                    btnWand = buttons[2];
                }
            }

            // Căn chỉnh 3 thẻ vũ khí theo khoảng cách cân đối
            float[] cardXOffsets = new float[] { -290f, 0f, 290f };
            Button[] weaponButtons = new Button[] { btnSword, btnBow, btnWand };
            for (int w = 0; w < 3; w++)
            {
                if (weaponButtons[w] != null)
                {
                    var wrt = weaponButtons[w].GetComponent<RectTransform>();
                    if (wrt != null)
                    {
                        wrt.anchorMin = new Vector2(0.5f, 0.5f);
                        wrt.anchorMax = new Vector2(0.5f, 0.5f);
                        wrt.pivot = new Vector2(0.5f, 0.5f);
                        wrt.anchoredPosition = new Vector2(cardXOffsets[w], -25f);
                        wrt.sizeDelta = new Vector2(270f, 410f);
                    }
                }
            }

            WireCard(btnSword, "iron_sword", textSwordTitle, textSwordDesc, textSwordStats, 1);
            WireCard(btnBow, "hunters_bow", textBowTitle, textBowDesc, textBowStats, 2);
            WireCard(btnWand, "oak_wand", textWandTitle, textWandDesc, textWandStats, 3);

            // Populate text with comfortable enlarged font sizes and structured colors
            if (textSwordTitle != null) { textSwordTitle.text = "[1] KIẾM THÉP"; }
            if (textSwordDesc != null) { textSwordDesc.text = "Cận chiến - Chém quét hình nón 120 độ, đẩy lùi kẻ địch"; }
            if (textSwordStats != null) { textSwordStats.text = "<color=#FFAA33>ST: 18</color> | <color=#34D399>Tốc đánh: 1.8/s</color>\n<color=#60A5FA>Độ bền: 100</color>"; }

            if (textBowTitle != null) { textBowTitle.text = "[2] CUNG THỢ SĂN"; }
            if (textBowDesc != null) { textBowDesc.text = "Tầm xa - Tên bay cực nhanh, tầm bắn xa, chí mạng cao"; }
            if (textBowStats != null) { textBowStats.text = "<color=#FFAA33>ST: 13</color> | <color=#34D399>Tốc đạn: Rất nhanh</color>\n<color=#FDE047>Chí mạng: 16%</color> | <color=#60A5FA>Độ bền: 90</color>"; }

            if (textWandTitle != null) { textWandTitle.text = "[3] GẬY PHÉP SỒI"; }
            if (textWandDesc != null) { textWandDesc.text = "Phép thuật - Cầu ma pháp bay ổn định, xuyên thấu quái"; }
            if (textWandStats != null) { textWandStats.text = "<color=#FFAA33>ST: 10</color> | <color=#34D399>Tốc đạn: Bay chậm</color>\n<color=#F472B6>Xuyên thấu: 1</color> | <color=#60A5FA>Độ bền: 80</color>"; }

            GameFontManager.ApplyToHierarchy(modalRoot != null ? modalRoot : gameObject);
        }

        private void WireCard(Button btn, string weaponId, TextMeshProUGUI titleTxt, TextMeshProUGUI descTxt, TextMeshProUGUI statsTxt, int cardIndex)
        {
            if (btn == null) return;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => ChooseWeapon(weaponId));

            var btnRt = btn.GetComponent<RectTransform>();
            if (btnRt != null)
            {
                btnRt.sizeDelta = new Vector2(270f, 410f);
            }

            var btnImg = btn.GetComponent<Image>();
            if (btnImg != null)
            {
                btnImg.raycastTarget = true;
                btnImg.color = new Color(0.12f, 0.45f, 0.75f); // Viền lam sáng
            }

            Transform innerTr = btn.transform.Find("Inner");
            if (innerTr != null)
            {
                var innerImg = innerTr.GetComponent<Image>();
                if (innerImg != null) innerImg.color = new Color(0.06f, 0.08f, 0.13f, 0.98f);
            }
            Transform contentParent = innerTr != null ? innerTr : btn.transform;

            // Wire any child buttons and ensure child images (such as BtnLabel) forward clicks
            var childButtons = btn.GetComponentsInChildren<Button>(true);
            foreach (var b in childButtons)
            {
                b.onClick.RemoveAllListeners();
                b.onClick.AddListener(() => ChooseWeapon(weaponId));
            }

            var childImages = btn.GetComponentsInChildren<Image>(true);
            foreach (var img in childImages)
            {
                if (img.gameObject != btn.gameObject)
                {
                    var childBtn = img.GetComponent<Button>() ?? img.gameObject.AddComponent<Button>();
                    childBtn.onClick.RemoveAllListeners();
                    childBtn.onClick.AddListener(() => ChooseWeapon(weaponId));
                    img.raycastTarget = true;
                }
            }

            // 1. Tiêu đề vũ khí
            if (titleTxt != null)
            {
                if (titleTxt.transform.parent != contentParent) titleTxt.transform.SetParent(contentParent, false);
                var trt = titleTxt.GetComponent<RectTransform>();
                if (trt != null)
                {
                    trt.anchorMin = new Vector2(0.5f, 1f);
                    trt.anchorMax = new Vector2(0.5f, 1f);
                    trt.pivot = new Vector2(0.5f, 1f);
                    trt.anchoredPosition = new Vector2(0f, -12f);
                    trt.sizeDelta = new Vector2(250f, 44f);
                }
                titleTxt.fontSize = UIFontConfig.WEAPON_SELECT_TITLE_FONT_SIZE;
                titleTxt.fontStyle = FontStyles.Bold;
                titleTxt.alignment = TextAlignmentOptions.Center;
                titleTxt.color = new Color(0.38f, 0.82f, 1f);
                if (GameFontManager.VietnameseFont != null) titleTxt.font = GameFontManager.VietnameseFont;
            }

            // 2. Khung Huy hiệu Icon vũ khí (Độc lập, không bị chữ đè)
            var badgeTr = contentParent.Find("WeaponBadgeContainer");
            GameObject badgeGo;
            if (badgeTr == null)
            {
                badgeGo = new GameObject("WeaponBadgeContainer", typeof(RectTransform), typeof(Image));
                badgeGo.transform.SetParent(contentParent, false);
            }
            else
            {
                badgeGo = badgeTr.gameObject;
            }

            var badgeRt = badgeGo.GetComponent<RectTransform>();
            badgeRt.anchorMin = new Vector2(0.5f, 0.5f);
            badgeRt.anchorMax = new Vector2(0.5f, 0.5f);
            badgeRt.pivot = new Vector2(0.5f, 0.5f);
            badgeRt.anchoredPosition = new Vector2(0f, 78f);
            badgeRt.sizeDelta = new Vector2(68f, 68f);

            var badgeImg = badgeGo.GetComponent<Image>();
            badgeImg.color = new Color(0.08f, 0.16f, 0.24f, 0.95f);
            badgeImg.raycastTarget = false;

            // Icon Pixel vũ khí
            var iconTr = badgeGo.transform.Find("WeaponPixelIcon");
            GameObject iconGo;
            if (iconTr == null)
            {
                var oldTr = btn.transform.Find("WeaponPixelIcon");
                if (oldTr != null)
                {
                    iconGo = oldTr.gameObject;
                    iconGo.transform.SetParent(badgeGo.transform, false);
                }
                else
                {
                    iconGo = new GameObject("WeaponPixelIcon", typeof(RectTransform), typeof(Image));
                    iconGo.transform.SetParent(badgeGo.transform, false);
                }
            }
            else
            {
                iconGo = iconTr.gameObject;
            }

            var irt = iconGo.GetComponent<RectTransform>();
            irt.anchorMin = new Vector2(0.5f, 0.5f);
            irt.anchorMax = new Vector2(0.5f, 0.5f);
            irt.pivot = new Vector2(0.5f, 0.5f);
            irt.anchoredPosition = Vector2.zero;
            irt.sizeDelta = new Vector2(50f, 50f);

            var iconImg = iconGo.GetComponent<Image>();
            iconImg.raycastTarget = false;
            iconImg.preserveAspect = true;

            var customSpr = Resources.Load<Sprite>($"Sprites/{weaponId}");
            if (customSpr != null)
            {
                iconImg.sprite = customSpr;
            }
            else
            {
                string spritePath = (weaponId == "hunters_bow") ? "Sprites/weapon_bow" :
                                    (weaponId == "oak_wand") ? "Sprites/weapon_wand" :
                                    "Sprites/weapon_sword";
                iconImg.sprite = Resources.Load<Sprite>(spritePath);
            }
            iconImg.color = Color.white;

            // 3. Khung viền riêng làm nổi bật phần Mô tả và Thông số chữ
            var descBoxTr = contentParent.Find("WeaponDescPanelFrame");
            GameObject descBoxGo;
            if (descBoxTr == null)
            {
                descBoxGo = new GameObject("WeaponDescPanelFrame", typeof(RectTransform), typeof(Image));
                descBoxGo.transform.SetParent(contentParent, false);
            }
            else
            {
                descBoxGo = descBoxTr.gameObject;
            }

            var dbrt = descBoxGo.GetComponent<RectTransform>();
            dbrt.anchorMin = new Vector2(0.5f, 0.5f);
            dbrt.anchorMax = new Vector2(0.5f, 0.5f);
            dbrt.pivot = new Vector2(0.5f, 0.5f);
            dbrt.anchoredPosition = new Vector2(0f, -28f);
            dbrt.sizeDelta = new Vector2(246f, 126f);

            var dbImg = descBoxGo.GetComponent<Image>();
            dbImg.color = new Color(0.03f, 0.05f, 0.09f, 0.94f);
            dbImg.raycastTarget = false;

            // Đưa Desc và Stats vào trong khung viền
            if (descTxt != null)
            {
                descTxt.transform.SetParent(descBoxGo.transform, false);
                var drt = descTxt.GetComponent<RectTransform>();
                drt.anchorMin = new Vector2(0f, 0.45f);
                drt.anchorMax = new Vector2(1f, 1f);
                drt.pivot = new Vector2(0.5f, 0.5f);
                drt.offsetMin = new Vector2(10f, 0f);
                drt.offsetMax = new Vector2(-10f, -6f);

                descTxt.fontSize = UIFontConfig.WEAPON_SELECT_DESC_FONT_SIZE;
                descTxt.alignment = TextAlignmentOptions.Center;
                descTxt.color = new Color(0.92f, 0.94f, 0.97f);
                if (GameFontManager.VietnameseFont != null) descTxt.font = GameFontManager.VietnameseFont;
            }

            if (statsTxt != null)
            {
                statsTxt.transform.SetParent(descBoxGo.transform, false);
                var srt = statsTxt.GetComponent<RectTransform>();
                srt.anchorMin = new Vector2(0f, 0f);
                srt.anchorMax = new Vector2(1f, 0.45f);
                srt.pivot = new Vector2(0.5f, 0.5f);
                srt.offsetMin = new Vector2(10f, 6f);
                srt.offsetMax = new Vector2(-10f, 0f);

                statsTxt.fontSize = UIFontConfig.WEAPON_SELECT_STATS_FONT_SIZE;
                statsTxt.alignment = TextAlignmentOptions.Center;
                if (GameFontManager.VietnameseFont != null) statsTxt.font = GameFontManager.VietnameseFont;
            }

            // 4. Nút bấm Chọn vũ khí ở đáy
            Transform btnLabelTr = contentParent.Find("BtnLabel");
            if (btnLabelTr == null)
            {
                var imgs = btn.GetComponentsInChildren<Image>(true);
                foreach (var i in imgs)
                {
                    if (i.gameObject.name == "BtnLabel") { btnLabelTr = i.transform; break; }
                }
            }
            if (btnLabelTr != null)
            {
                if (btnLabelTr.parent != contentParent) btnLabelTr.SetParent(contentParent, false);

                var blrt = btnLabelTr.GetComponent<RectTransform>();
                if (blrt != null)
                {
                    blrt.anchorMin = new Vector2(0.5f, 0f);
                    blrt.anchorMax = new Vector2(0.5f, 0f);
                    blrt.pivot = new Vector2(0.5f, 0f);
                    blrt.anchoredPosition = new Vector2(0f, 15f);
                    blrt.sizeDelta = new Vector2(236f, 38f);
                }

                var blImg = btnLabelTr.GetComponent<Image>();
                if (blImg != null)
                {
                    blImg.color = new Color(0.08f, 0.48f, 0.78f);
                }

                var blTmp = btnLabelTr.GetComponentInChildren<TextMeshProUGUI>(true);
                if (blTmp != null)
                {
                    blTmp.fontSize = 15f;
                    blTmp.fontStyle = FontStyles.Bold;
                    blTmp.color = Color.white;
                    blTmp.alignment = TextAlignmentOptions.Center;
                    blTmp.text = $"[PHÍM {cardIndex}] CHỌN VŨ KHÍ";
                }
            }

            // Disable raycastTarget on child text so clicks hit button cleanly
            var childTexts = btn.GetComponentsInChildren<TextMeshProUGUI>(true);
            foreach (var t in childTexts)
            {
                t.raycastTarget = false;
            }
            var legacyTexts = btn.GetComponentsInChildren<Text>(true);
            foreach (var t in legacyTexts)
            {
                t.raycastTarget = false;
            }
        }

        private void Update()
        {
            if (_isChosen || modalRoot == null || !modalRoot.activeSelf) return;

            // 0.30s buffer to prevent instant-skip on same frame as clicking "Bắt đầu chơi"
            if (Time.unscaledTime - _openTime < 0.30f) return;

            // 1. Phím số 1, 2, 3 hoặc Space/Enter để chọn
            if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1) ||
                Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                ChooseWeapon("iron_sword");
                return;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
            {
                ChooseWeapon("hunters_bow");
                return;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
            {
                ChooseWeapon("oak_wand");
                return;
            }

            // 2. Direct screen point check: Click anywhere on Card 1, 2, 3 selects weapon 100% reliably
            // CHỈ chấp nhận MouseDown, tuyệt đối không dùng MouseUp và không dùng phân vùng fallback bừa bãi
            if (Input.GetMouseButtonDown(0))
            {
                if (CheckCardHit(btnSword)) { ChooseWeapon("iron_sword"); return; }
                if (CheckCardHit(btnBow))   { ChooseWeapon("hunters_bow"); return; }
                if (CheckCardHit(btnWand))  { ChooseWeapon("oak_wand"); return; }
            }
        }

        private bool CheckCardHit(Button btn)
        {
            if (btn == null || !btn.gameObject.activeInHierarchy) return false;
            var rt = btn.GetComponent<RectTransform>();
            if (rt == null) return false;
            if (RectTransformUtility.RectangleContainsScreenPoint(rt, Input.mousePosition)) return true;
            foreach (RectTransform child in rt)
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(child, Input.mousePosition)) return true;
            }
            return false;
        }

        public void ChooseWeapon(string weaponId)
        {
            if (_isChosen) return;
            _isChosen = true;

            var player = PlayerController2D.Instance;
            if (player != null && player.Run != null)
            {
                var newWeapon = WeaponDatabase.CreateWeaponItem(weaponId, Rarity.COMMON);
                player.Run.SetWeapon(newWeapon);
            }

            if (modalRoot != null) modalRoot.SetActive(false);
            gameObject.SetActive(false);
            Time.timeScale = 1f;

            string weaponName = weaponId == "iron_sword" ? "KIẾM THÉP" : weaponId == "hunters_bow" ? "CUNG THỢ SĂN" : "GẬY PHÉP SỒI";
            HUDManager.Instance?.ShowWaveBanner($"ĐÃ CHỌN VŨ KHÍ: {weaponName}! TIÊU DIỆT TOÀN BỘ QUÁI VẬT!");
        }
    }
}
