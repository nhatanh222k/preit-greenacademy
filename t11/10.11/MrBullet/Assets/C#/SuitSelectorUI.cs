using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SuitSelectorUI : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    [Serializable]
    public class SuitItem
    {
        public string suitId = "suit_1";
        public string suitName = "CLASSIC";
        public Sprite iconSprite;
        public int price = 200;
        public bool unlockedByDefault = false;
    }

    [Header("Danh sách skin")]
    [SerializeField] private List<SuitItem> suits = new List<SuitItem>();

    [Header("Scroll cuộn ngang")]
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private RectTransform content;
    [SerializeField] private GameObject slotPrefab;       // Prefab mỗi ô chỉ cần 1 Image (hoặc Button + Image)
    [SerializeField] private float snapSpeed = 14f;
    [SerializeField] private float snapVelocityLimit = 100f;

    [Header("Màu làm mờ skin chưa có")]
    [SerializeField] private Color ownedColor = Color.white;
    [SerializeField] private Color lockedColor = new Color(0.35f, 0.35f, 0.35f, 0.85f);

    [Header("Hiển thị tên & nút chọn / mua")]
    [SerializeField] private TMP_Text suitNameText;     // Có thể để trống nếu không dùng
    [SerializeField] private Button actionButton;
    [SerializeField] private TMP_Text actionButtonText;

    [Header("Text tiền đang hiện trên Scene")]
    [SerializeField] private TMP_Text moneyTmpText;
    [SerializeField] private Text moneyLegacyText;
    [SerializeField] private string moneyPrefix = "$";
    [SerializeField] private string moneyPrefsKey = "TotalDollars";

    private readonly List<RectTransform> slots = new List<RectTransform>();
    private readonly List<Image> slotImages = new List<Image>();

    private int currentCenterIndex = 0;
    private bool isDragging = false;
    private bool shouldSnap = false;

    private const string SELECTED_SUIT_KEY = "SelectedSuitId";

    private void OnEnable()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnMoneyChanged += HandleMoneyChanged;
        }
        RefreshMoneyUI();
    }

    private void OnDisable()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnMoneyChanged -= HandleMoneyChanged;
        }
    }

    private void Start()
    {
        BuildSlots();

        if (actionButton != null)
        {
            actionButton.onClick.AddListener(OnActionButtonClick);
        }

        string savedId = PlayerPrefs.GetString(SELECTED_SUIT_KEY, "");
        int startIndex = suits.FindIndex(s => s.suitId == savedId);
        if (startIndex < 0) startIndex = 0;

        FocusSuit(startIndex, instant: true);
        RefreshMoneyUI();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
        shouldSnap = false;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
        shouldSnap = true;
    }

    private void Update()
    {
        if (suits.Count == 0 || slots.Count == 0 || scrollRect == null) return;

        // Cập nhật ô đang nằm ở giữa ngay khi đang cuộn
        int nearest = GetNearestCenterIndex();
        if (nearest != currentCenterIndex)
        {
            currentCenterIndex = nearest;
            RefreshCenterUI();
        }

        // Thả tay và vận tốc cuộn đã chậm -> tự hút vào đúng giữa ô
        if (!isDragging && shouldSnap && Mathf.Abs(scrollRect.velocity.x) < snapVelocityLimit)
        {
            scrollRect.velocity = Vector2.zero;

            float targetX = GetContentXForCenter(currentCenterIndex);
            float currentX = content.anchoredPosition.x;
            float nextX = Mathf.Lerp(currentX, targetX, Time.deltaTime * snapSpeed);

            content.anchoredPosition = new Vector2(nextX, content.anchoredPosition.y);

            if (Mathf.Abs(targetX - nextX) < 0.5f)
            {
                content.anchoredPosition = new Vector2(targetX, content.anchoredPosition.y);
                shouldSnap = false;
                OnSuitCentered(currentCenterIndex);
            }
        }
    }

    private void BuildSlots()
    {
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            Destroy(content.GetChild(i).gameObject);
        }
        slots.Clear();
        slotImages.Clear();

        for (int i = 0; i < suits.Count; i++)
        {
            int index = i;
            GameObject go = Instantiate(slotPrefab, content);
            RectTransform rt = go.GetComponent<RectTransform>();
            Image img = go.GetComponentInChildren<Image>();

            if (img != null && suits[i].iconSprite != null)
            {
                img.sprite = suits[i].iconSprite;
            }

            // Nếu người chơi bấm thẳng vào ô thì trượt tới ô đó
            Button btn = go.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.AddListener(() =>
                {
                    currentCenterIndex = index;
                    shouldSnap = true;
                    RefreshCenterUI();
                });
            }

            slots.Add(rt);
            slotImages.Add(img);
        }

        RefreshAllSlotVisuals();
    }

    private void RefreshAllSlotVisuals()
    {
        for (int i = 0; i < suits.Count; i++)
        {
            if (slotImages[i] != null)
            {
                bool owned = IsOwned(suits[i]);
                slotImages[i].color = owned ? ownedColor : lockedColor;
            }
        }
    }

    private int GetNearestCenterIndex()
    {
        float viewportCenterX = scrollRect.viewport.TransformPoint(scrollRect.viewport.rect.center).x;
        int bestIndex = 0;
        float minDist = float.MaxValue;

        for (int i = 0; i < slots.Count; i++)
        {
            float slotCenterX = slots[i].TransformPoint(slots[i].rect.center).x;
            float dist = Mathf.Abs(slotCenterX - viewportCenterX);
            if (dist < minDist)
            {
                minDist = dist;
                bestIndex = i;
            }
        }

        return bestIndex;
    }

    private void OnSuitCentered(int index)
    {
        SuitItem item = suits[index];
        // Nếu skin đã có thì tự động lưu làm skin đang chọn
        if (IsOwned(item))
        {
            PlayerPrefs.SetString(SELECTED_SUIT_KEY, item.suitId);
            PlayerPrefs.Save();
        }
        RefreshCenterUI();
    }

    private void RefreshCenterUI()
    {
        if (suits.Count == 0) return;

        SuitItem item = suits[currentCenterIndex];
        bool owned = IsOwned(item);
        string equippedId = PlayerPrefs.GetString(SELECTED_SUIT_KEY, "");

        if (suitNameText != null)
        {
            suitNameText.text = item.suitName;
        }

        if (actionButtonText != null)
        {
            if (!owned)
            {
                // Chưa có -> hiện giá tiền cần để mua
                actionButtonText.text = $"{moneyPrefix}{item.price}";
            }
            else if (equippedId == item.suitId)
            {
                actionButtonText.text = "EQUIPPED";
            }
            else
            {
                actionButtonText.text = "SELECT";
            }
        }
    }

    private void OnActionButtonClick()
    {
        if (suits.Count == 0) return;

        SuitItem item = suits[currentCenterIndex];
        bool owned = IsOwned(item);

        // Trường hợp 1: Skin chưa có -> Mua
        if (!owned)
        {
            int currentMoney = GetMoney();
            if (currentMoney < item.price)
            {
                Debug.Log("Không đủ tiền để mua skin này!");
                return;
            }

            if (CurrencyManager.Instance != null)
            {
                CurrencyManager.Instance.SpendMoney(item.price);
            }
            else
            {
                PlayerPrefs.SetInt(moneyPrefsKey, currentMoney - item.price);
                PlayerPrefs.Save();
            }

            PlayerPrefs.SetInt("SuitUnlocked_" + item.suitId, 1);
            PlayerPrefs.SetString(SELECTED_SUIT_KEY, item.suitId);
            PlayerPrefs.Save();

            RefreshAllSlotVisuals(); // Bỏ làm mờ cho skin vừa mua
            RefreshMoneyUI();      // Cập nhật ngay text tiền trên Scene
            RefreshCenterUI();     // Đổi nút giá tiền thành SELECT / EQUIPPED
            return;
        }

        // Trường hợp 2: Skin đã có -> Chọn (Select)
        PlayerPrefs.SetString(SELECTED_SUIT_KEY, item.suitId);
        PlayerPrefs.Save();
        RefreshCenterUI();
    }

    public void FocusSuit(int index, bool instant)
    {
        if (suits.Count == 0) return;
        currentCenterIndex = Mathf.Clamp(index, 0, suits.Count - 1);
        RefreshAllSlotVisuals();
        RefreshCenterUI();

        if (instant)
        {
            StartCoroutine(SnapInstantNextFrame(currentCenterIndex));
        }
        else
        {
            shouldSnap = true;
        }
    }

    private IEnumerator SnapInstantNextFrame(int index)
    {
        yield return null;
        Canvas.ForceUpdateCanvases();
        float targetX = GetContentXForCenter(index);
        content.anchoredPosition = new Vector2(targetX, content.anchoredPosition.y);
    }

    private float GetContentXForCenter(int index)
    {
        if (slots.Count == 0 || scrollRect == null || scrollRect.viewport == null)
            return content.anchoredPosition.x;

        RectTransform item = slots[index];
        float viewportCenter = scrollRect.viewport.rect.width * 0.5f;
        float itemCenter = item.anchoredPosition.x + (0.5f - item.pivot.x) * item.rect.width;
        return viewportCenter - itemCenter;
    }

    private bool IsOwned(SuitItem item)
    {
        if (item.unlockedByDefault) return true;
        return PlayerPrefs.GetInt("SuitUnlocked_" + item.suitId, 0) == 1;
    }

    private int GetMoney()
    {
        if (CurrencyManager.Instance != null)
            return CurrencyManager.Instance.CurrentMoney;
        return PlayerPrefs.GetInt(moneyPrefsKey, 0);
    }

    private void HandleMoneyChanged(int newMoney)
    {
        string text = $"{moneyPrefix}{newMoney}";
        if (moneyTmpText != null) moneyTmpText.text = text;
        if (moneyLegacyText != null) moneyLegacyText.text = text;
    }

    public void RefreshMoneyUI()
    {
        HandleMoneyChanged(GetMoney());
    }
}