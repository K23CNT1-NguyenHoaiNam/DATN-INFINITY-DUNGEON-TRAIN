using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using InfiniteDungeon.Data.Database;
using InfiniteDungeon.Entities;
using InfiniteDungeon.Audio;

namespace InfiniteDungeon.UI
{
    public class LevelUpUI : MonoBehaviour
    {
        private static LevelUpUI _instance;
        public static LevelUpUI Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<LevelUpUI>(true);
                }
                return _instance;
            }
            private set => _instance = value;
        }

        public GameObject modalRoot;
        public TextMeshProUGUI headerTitle;
        public TextMeshProUGUI headerSubtitle;

        [Header("Card 1")]
        public Button btnCard1;
        public TextMeshProUGUI textTitle1;
        public TextMeshProUGUI textDesc1;
        public Image border1;

        [Header("Card 2")]
        public Button btnCard2;
        public TextMeshProUGUI textTitle2;
        public TextMeshProUGUI textDesc2;
        public Image border2;

        [Header("Card 3")]
        public Button btnCard3;
        public TextMeshProUGUI textTitle3;
        public TextMeshProUGUI textDesc3;
        public Image border3;

        private List<UpgradeDatabase.UpgradeDefinition> _currentChoices = new List<UpgradeDatabase.UpgradeDefinition>();
        private int _pendingLevelUps = 0;
        private bool _isChosen = false;
        private int _displayingLevel = 1;
        private float _openTime = 0f;

        private bool _isShowingChoices = false;
        private Systems.RunState _subscribedRun;
        public bool IsShowingChoices => _isShowingChoices;
        public bool IsOpen => _isShowingChoices && modalRoot != null && modalRoot.activeSelf;

        private void Awake()
        {
            _instance = this;
            if (modalRoot == null) modalRoot = gameObject;
            SubscribeToPlayer();

            // CHỈ ẩn modalRoot khi KHÔNG trong trạng thái hiển thị thẻ nâng cấp
            if (!_isShowingChoices && modalRoot != null)
            {
                modalRoot.SetActive(false);
            }
        }

        private void Start()
        {
            SubscribeToPlayer();
        }

        public void SubscribeToPlayer()
        {
            var player = PlayerController2D.Instance;
            var targetRun = player != null ? player.Run : null;
            if (_subscribedRun != null && _subscribedRun != targetRun)
            {
                _subscribedRun.OnLevelUp -= OnLevelUpTriggered;
                _subscribedRun = null;
            }
            if (targetRun != null)
            {
                targetRun.OnLevelUp -= OnLevelUpTriggered;
                targetRun.OnLevelUp += OnLevelUpTriggered;
                _subscribedRun = targetRun;
            }
        }

        private void OnDestroy()
        {
            if (_subscribedRun != null)
            {
                _subscribedRun.OnLevelUp -= OnLevelUpTriggered;
                _subscribedRun = null;
            }
            var player = PlayerController2D.Instance;
            if (player != null && player.Run != null)
            {
                player.Run.OnLevelUp -= OnLevelUpTriggered;
            }
        }

        public void OnLevelUpTriggered(int newLevel)
        {
            if (_isShowingChoices)
            {
                _pendingLevelUps++;
            }
            else
            {
                _displayingLevel = newLevel;
                ShowChoices();
            }
        }

        public void ShowChoices()
        {
            _isShowingChoices = true;
            _isChosen = false;
            _openTime = Time.unscaledTime;
            Time.timeScale = 0f;

            if (modalRoot == null) modalRoot = gameObject;
            if (!gameObject.activeSelf) gameObject.SetActive(true);

            if (modalRoot != null)
            {
                modalRoot.SetActive(true);
                modalRoot.transform.SetAsLastSibling();

                // Đảm bảo nền modalRoot không chặn raycast đến các thẻ bài
                var rootImg = modalRoot.GetComponent<Image>();
                if (rootImg != null) rootImg.raycastTarget = false;
            }

            UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(null);
            GameFontManager.ApplyToHierarchy(modalRoot != null ? modalRoot : gameObject);
            AudioManager.Instance?.PlayLevelUpFanfare();

            var player = PlayerController2D.Instance;
            var run = player != null ? player.Run : null;

            bool isMilestone = (_displayingLevel % 5 == 0);

            if (headerTitle != null)
            {
                headerTitle.fontSize = UIFontConfig.LEVELUP_TITLE_FONT_SIZE;
                if (GameFontManager.VietnameseFont != null) headerTitle.font = GameFontManager.VietnameseFont;
                headerTitle.text = isMilestone ? "CỘT MỐC HUYỀN THOẠI (CHỌN CHÚC PHÚC)" : "LÊN CẤP! CHỌN THẺ NÂNG CẤP";
                headerTitle.color = isMilestone ? new Color(1f, 0.85f, 0.2f) : new Color(1f, 0.95f, 0.4f);
            }
            if (headerSubtitle != null)
            {
                headerSubtitle.fontSize = UIFontConfig.LEVELUP_SUBTITLE_FONT_SIZE;
                if (GameFontManager.VietnameseFont != null) headerSubtitle.font = GameFontManager.VietnameseFont;
                headerSubtitle.text = isMilestone
                    ? $"<color=#CBD5E1>Cột mốc Cấp {_displayingLevel}: Chọn 1 Thần kỹ Huyền thoại (Archero / Dead Cells / Soul Knight / Minecraft)</color>"
                    : $"<color=#CBD5E1>Cấp {_displayingLevel}: Bấm phím <color=#FDE047>[1]</color> / <color=#FDE047>[2]</color> / <color=#FDE047>[3]</color> hoặc Click thẻ để cường hóa sức mạnh</color>";
            }

            // Lọc danh sách nâng cấp
            var pool = isMilestone ? UpgradeDatabase.MilestoneBuffs : UpgradeDatabase.StandardUpgrades;
            var validList = new List<UpgradeDatabase.UpgradeDefinition>();

            foreach (var up in pool)
            {
                int stacks = run != null ? run.GetUpgradeStacks(up.id) : 0;
                if (stacks < up.maxStacks)
                {
                    validList.Add(up);
                }
            }

            // Nếu kho chính không đủ 3 thẻ, bổ sung từ kho còn lại
            if (validList.Count < 3)
            {
                var secondaryPool = isMilestone ? UpgradeDatabase.StandardUpgrades : UpgradeDatabase.MilestoneBuffs;
                foreach (var up in secondaryPool)
                {
                    if (validList.Exists(x => x.id == up.id)) continue;
                    int stacks = run != null ? run.GetUpgradeStacks(up.id) : 0;
                    if (stacks < up.maxStacks)
                    {
                        validList.Add(up);
                    }
                }
            }

            // Nếu vẫn chưa đủ 3 thẻ (ví dụ cấp cao Cấp 11, Cấp 15+ đã max hết thẻ chuyên biệt),
            // tự động bổ sung từ kho Thẻ Nâng Cấp Vô Tận (Infinite Repeatable Upgrades)
            if (validList.Count < 3)
            {
                foreach (var inf in UpgradeDatabase.InfiniteUpgrades)
                {
                    if (!validList.Exists(x => x.id == inf.id))
                    {
                        validList.Add(inf);
                    }
                }
            }

            // Xáo trộn ngẫu nhiên danh sách
            _currentChoices.Clear();
            var rng = new System.Random();
            for (int i = 0; i < validList.Count; i++)
            {
                int r = rng.Next(i, validList.Count);
                var temp = validList[i];
                validList[i] = validList[r];
                validList[r] = temp;
            }

            // Luôn đảm bảo chọn đủ 3 thẻ bài
            for (int i = 0; i < Mathf.Min(3, validList.Count); i++)
            {
                _currentChoices.Add(validList[i]);
            }

            // Tự động tìm Button nếu chưa gán trong Inspector
            if ((btnCard1 == null || btnCard2 == null || btnCard3 == null) && modalRoot != null)
            {
                var buttons = modalRoot.GetComponentsInChildren<Button>(true);
                if (buttons.Length >= 3)
                {
                    if (btnCard1 == null) btnCard1 = buttons[0];
                    if (btnCard2 == null) btnCard2 = buttons[1];
                    if (btnCard3 == null) btnCard3 = buttons[2];
                }
            }

            // Căn chỉnh vị trí 3 thẻ bài hài hòa, cân đối
            float[] cardXOffsets = new float[] { -290f, 0f, 290f };
            Button[] cardButtons = new Button[] { btnCard1, btnCard2, btnCard3 };
            for (int c = 0; c < 3; c++)
            {
                if (cardButtons[c] != null)
                {
                    var crt = cardButtons[c].GetComponent<RectTransform>();
                    if (crt != null)
                    {
                        crt.anchorMin = new Vector2(0.5f, 0.5f);
                        crt.anchorMax = new Vector2(0.5f, 0.5f);
                        crt.pivot = new Vector2(0.5f, 0.5f);
                        crt.anchoredPosition = new Vector2(cardXOffsets[c], -25f);
                        crt.sizeDelta = new Vector2(270f, 410f);
                    }
                }
            }

            // Gắn vào 3 Card UI theo cơ chế phân bổ bố cục không chồng đè
            SetupCard(0, btnCard1, textTitle1, textDesc1, border1, isMilestone);
            SetupCard(1, btnCard2, textTitle2, textDesc2, border2, isMilestone);
            SetupCard(2, btnCard3, textTitle3, textDesc3, border3, isMilestone);
        }

        private void SetupCard(int index, Button btn, TextMeshProUGUI title, TextMeshProUGUI desc, Image border, bool isMilestone)
        {
            if (index >= _currentChoices.Count)
            {
                if (btn != null) btn.gameObject.SetActive(false);
                return;
            }

            var choice = _currentChoices[index];
            var item = choice;

            if (btn != null)
            {
                btn.gameObject.SetActive(true);
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => SelectChoice(choice));

                var btnRt = btn.GetComponent<RectTransform>();
                if (btnRt != null)
                {
                    btnRt.sizeDelta = new Vector2(270f, 410f);
                }

                // Đảm bảo thẻ nhận click 100%
                var btnImg = btn.GetComponent<Image>();
                if (btnImg != null) btnImg.raycastTarget = true;
                if (border != null) border.raycastTarget = true;

                // Wire toàn bộ button con và gắn button cho toàn bộ ảnh con để click bất kỳ đâu trên thẻ đều nhận diện
                var childButtons = btn.GetComponentsInChildren<Button>(true);
                foreach (var b in childButtons)
                {
                    b.onClick.RemoveAllListeners();
                    b.onClick.AddListener(() => SelectChoice(choice));
                }

                var childImages = btn.GetComponentsInChildren<Image>(true);
                foreach (var img in childImages)
                {
                    if (img.gameObject != btn.gameObject && img != border)
                    {
                        var childBtn = img.GetComponent<Button>() ?? img.gameObject.AddComponent<Button>();
                        childBtn.onClick.RemoveAllListeners();
                        childBtn.onClick.AddListener(() => SelectChoice(choice));
                        img.raycastTarget = true;
                    }
                }

                // Tắt raycastTarget trên text để không nuốt click
                var childTexts = btn.GetComponentsInChildren<TextMeshProUGUI>(true);
                foreach (var txt in childTexts)
                {
                    txt.raycastTarget = false;
                }
                var legacyTexts = btn.GetComponentsInChildren<Text>(true);
                foreach (var txt in legacyTexts)
                {
                    txt.raycastTarget = false;
                }
            }

            // 1. Viền thẻ và màu nền thẻ theo chủ đề game (Archero, Dead Cells, Soul Knight, Minecraft)
            if (border != null)
            {
                Color borderCol = isMilestone ? new Color(0.96f, 0.62f, 0.04f) : new Color(0.06f, 0.73f, 0.51f);
                if (!string.IsNullOrEmpty(item.themeColor) && ColorUtility.TryParseHtmlString(item.themeColor, out Color tc))
                {
                    borderCol = tc;
                }
                border.color = borderCol;
            }

            Transform innerTr = btn != null ? btn.transform.Find("Inner") : null;
            if (innerTr != null)
            {
                var innerImg = innerTr.GetComponent<Image>();
                if (innerImg != null)
                {
                    innerImg.color = new Color(0.06f, 0.08f, 0.13f, 0.98f);
                }
            }
            Transform contentParent = innerTr != null ? innerTr : (btn != null ? btn.transform : null);

            // 2. Tiêu đề thẻ hiển thị Theme Badge riêng biệt
            if (title != null)
            {
                if (contentParent != null && title.transform.parent != contentParent)
                {
                    title.transform.SetParent(contentParent, false);
                }
                var trt = title.GetComponent<RectTransform>();
                if (trt != null)
                {
                    trt.anchorMin = new Vector2(0.5f, 1f);
                    trt.anchorMax = new Vector2(0.5f, 1f);
                    trt.pivot = new Vector2(0.5f, 1f);
                    trt.anchoredPosition = new Vector2(0f, -8f);
                    trt.sizeDelta = new Vector2(256f, 54f);
                }
                title.fontSize = UIFontConfig.LEVELUP_CARD_TITLE_FONT_SIZE;
                title.fontStyle = FontStyles.Bold;
                title.alignment = TextAlignmentOptions.Center;
                title.color = isMilestone ? new Color(1f, 0.88f, 0.35f) : new Color(0.4f, 0.92f, 1f);
                if (GameFontManager.VietnameseFont != null) title.font = GameFontManager.VietnameseFont;

                string themeBadge = !string.IsNullOrEmpty(item.theme)
                    ? $"<size=12><color={item.themeColor ?? "#60A5FA"}>[{item.theme}]</color></size>\n"
                    : "";
                title.text = $"{themeBadge}<size=15>[{index + 1}] {item.name.ToUpper()}</size>";
            }

            // 3. Khung Huy hiệu Icon riêng biệt (Nằm ở phần trên, độc lập hoàn toàn với chữ)
            if (contentParent != null)
            {
                var badgeTr = contentParent.Find("IconBadgeContainer");
                GameObject badgeGo;
                if (badgeTr == null)
                {
                    badgeGo = new GameObject("IconBadgeContainer", typeof(RectTransform), typeof(Image));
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
                badgeImg.color = isMilestone ? new Color(0.18f, 0.14f, 0.08f, 0.95f) : new Color(0.08f, 0.15f, 0.18f, 0.95f);
                badgeImg.raycastTarget = false;

                // Icon pixel art bên trong huy hiệu
                var iconTr = badgeGo.transform.Find("UpgradePixelIcon");
                GameObject iconGo;
                if (iconTr == null)
                {
                    // Di chuyển nếu trước đây nằm ở btn
                    var oldIconTr = btn.transform.Find("UpgradePixelIcon");
                    if (oldIconTr != null)
                    {
                        iconGo = oldIconTr.gameObject;
                        iconGo.transform.SetParent(badgeGo.transform, false);
                    }
                    else
                    {
                        iconGo = new GameObject("UpgradePixelIcon", typeof(RectTransform), typeof(Image));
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

                string sprName = !string.IsNullOrEmpty(item.iconSprite) ? item.iconSprite : "Sprites/pickup_xp";
                iconImg.sprite = Resources.Load<Sprite>(sprName);
                if (iconImg.sprite == null) iconImg.sprite = Resources.Load<Sprite>("Sprites/pickup_xp");
                iconImg.color = Color.white;
            }

            // 4. Khung viền riêng làm nổi bật phần Mô tả chữ (Tránh đè hình, dễ nhìn)
            if (contentParent != null)
            {
                var descBoxTr = contentParent.Find("DescPanelFrame");
                GameObject descBoxGo;
                if (descBoxTr == null)
                {
                    descBoxGo = new GameObject("DescPanelFrame", typeof(RectTransform), typeof(Image));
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
                dbImg.color = new Color(0.03f, 0.05f, 0.09f, 0.94f); // Khung viền màu tối làm nổi bật chữ
                dbImg.raycastTarget = false;

                // Đưa Text Desc vào trong khung viền chuyên biệt
                if (desc != null)
                {
                    desc.transform.SetParent(descBoxGo.transform, false);
                    var drt = desc.GetComponent<RectTransform>();
                    drt.anchorMin = Vector2.zero;
                    drt.anchorMax = Vector2.one;
                    drt.pivot = new Vector2(0.5f, 0.5f);
                    drt.offsetMin = new Vector2(10f, 8f);
                    drt.offsetMax = new Vector2(-10f, -8f);

                    desc.fontSize = UIFontConfig.LEVELUP_CARD_DESC_FONT_SIZE;
                    desc.lineSpacing = 3f;
                    desc.alignment = TextAlignmentOptions.Center;
                    desc.color = new Color(0.92f, 0.94f, 0.97f);
                    if (GameFontManager.VietnameseFont != null) desc.font = GameFontManager.VietnameseFont;
                    desc.text = item.description;
                    desc.raycastTarget = false;
                }
            }

            // 5. Nút bấm Chọn nâng cấp ở đáy thẻ
            if (contentParent != null)
            {
                Transform sBtnTr = contentParent.Find("SelectBtn");
                if (sBtnTr == null && btn != null)
                {
                    var foundImgs = btn.GetComponentsInChildren<Image>(true);
                    foreach (var img in foundImgs)
                    {
                        if (img.gameObject.name == "SelectBtn")
                        {
                            sBtnTr = img.transform;
                            break;
                        }
                    }
                }

                if (sBtnTr != null)
                {
                    if (sBtnTr.parent != contentParent) sBtnTr.SetParent(contentParent, false);

                    var srt = sBtnTr.GetComponent<RectTransform>();
                    if (srt != null)
                    {
                        srt.anchorMin = new Vector2(0.5f, 0f);
                        srt.anchorMax = new Vector2(0.5f, 0f);
                        srt.pivot = new Vector2(0.5f, 0f);
                        srt.anchoredPosition = new Vector2(0f, 15f);
                        srt.sizeDelta = new Vector2(236f, 38f);
                    }

                    var sImg = sBtnTr.GetComponent<Image>();
                    if (sImg != null)
                    {
                        sImg.color = isMilestone ? new Color(0.85f, 0.52f, 0.05f) : new Color(0.08f, 0.58f, 0.35f);
                    }

                    var sTmp = sBtnTr.GetComponentInChildren<TextMeshProUGUI>(true);
                    if (sTmp != null)
                    {
                        sTmp.fontSize = 15f;
                        sTmp.fontStyle = FontStyles.Bold;
                        sTmp.color = Color.white;
                        sTmp.alignment = TextAlignmentOptions.Center;
                        sTmp.text = $"[PHÍM {index + 1}] CHỌN NÂNG CẤP";
                    }
                }
            }
        }

        private void Update()
        {
            if (_isChosen || modalRoot == null || !modalRoot.activeSelf || !_isShowingChoices) return;

            // 0.30s buffer để ngăn ngừa triệt để click từ lúc bắn quái / nhặt ngọc tràn sang thẻ nâng cấp
            if (Time.unscaledTime - _openTime < 0.30f) return;

            if (_currentChoices == null || _currentChoices.Count == 0)
            {
                CloseAndResume();
                return;
            }

            // 1. Phím số 1, 2, 3
            if ((Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) && _currentChoices.Count > 0)
            {
                SelectChoice(_currentChoices[0]);
                return;
            }
            else if ((Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) && _currentChoices.Count > 1)
            {
                SelectChoice(_currentChoices[1]);
                return;
            }
            else if ((Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) && _currentChoices.Count > 2)
            {
                SelectChoice(_currentChoices[2]);
                return;
            }

            // 2. Phím Space / Enter để chọn ngay thẻ đầu tiên mặc định (cần tối thiểu 0.6s để tránh bấm nhầm khi đang đánh)
            if ((Time.unscaledTime - _openTime >= 0.60f) &&
                (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)))
            {
                if (_currentChoices.Count > 0)
                {
                    SelectChoice(_currentChoices[0]);
                    return;
                }
            }

            // 3. Chuột click trực tiếp theo tọa độ thẻ (CHỈ nhận MouseDown, tuyệt đối không dùng MouseUp và không dùng fallback tỷ lệ màn hình)
            if (Input.GetMouseButtonDown(0))
            {
                if (_currentChoices.Count > 0 && CheckCardHit(btnCard1)) { SelectChoice(_currentChoices[0]); return; }
                if (_currentChoices.Count > 1 && CheckCardHit(btnCard2)) { SelectChoice(_currentChoices[1]); return; }
                if (_currentChoices.Count > 2 && CheckCardHit(btnCard3)) { SelectChoice(_currentChoices[2]); return; }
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

        public void SelectChoice(UpgradeDatabase.UpgradeDefinition choice)
        {
            if (_isChosen) return;
            _isChosen = true;
            AudioManager.Instance?.PlayCardSelect();

            var player = PlayerController2D.Instance;
            if (player != null && player.Run != null)
            {
                player.Run.AddUpgrade(choice.id);
            }

            HUDManager.Instance?.ShowWaveBanner($"ĐÃ NÂNG CẤP: {choice.name.ToUpper()}!");

            if (_pendingLevelUps > 0)
            {
                _pendingLevelUps--;
                _displayingLevel++;
                ShowChoices();
            }
            else
            {
                CloseAndResume();
            }
        }

        public void CloseAndResume()
        {
            _isShowingChoices = false;
            if (modalRoot != null) modalRoot.SetActive(false);
            gameObject.SetActive(false);
            Time.timeScale = 1f;
        }
    }
}
