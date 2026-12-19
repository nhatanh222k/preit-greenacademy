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
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private float snapSpeed = 14f;
    [SerializeField] private float snapVelocityLimit = 100f;

    [Header("Màu làm mờ skin chưa có")]
    [SerializeField] private Color ownedColor = Color.white;
    [SerializeField] private Color lockedColor = new Color(0.35f, 0.35f, 0.35f, 0.85f);

    [Header("Hiển thị tên & nút chọn / mua")]
    [SerializeField] private TMP_Text suitNameText;
    [SerializeField] private Button actionButton;
    [SerializeField] private TMP_Text actionButtonText;
    [SerializeField] private GameObject equippedTickObject;

    [Header("Text tiền đang hiện trên Scene")]
    [SerializeField] private TMP_Text moneyTmpText;
    [SerializeField] private Text moneyLegacyText;
    [SerializeField] private string moneyPrefix = "$";
    [SerializeField] private string moneyPrefsKey = "TotalDollars";

    [Header("Preview nhân vật trên khung chính")]
    [SerializeField] private SkinDatabase skinDatabase;
    [SerializeField] private Image previewHead;
    [SerializeField] private Image previewTorso;
    [SerializeField] private Image previewUpperArmL;
    [SerializeField] private Image previewLowerArmL;
    [SerializeField] private Image previewUpperArmR;
    [SerializeField] private Image previewLowerArmR;
    [SerializeField] private Image previewUpperLegL;
    [SerializeField] private Image previewLowerLegL;
    [SerializeField] private Image previewUpperLegR;
    [SerializeField] private Image previewLowerLegR;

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
        if (scrollRect != null)
        {
            scrollRect.movementType = ScrollRect.MovementType.Unrestricted;
        }

        BuildSlots();

        if (actionButton != null)
        {
            actionButton.onClick.AddListener(OnActionButtonClick);
        }

        string savedId = PlayerPrefs.GetString(SELECTED_SUIT_KEY, "");
        int startIndex = suits.FindIndex(s => s.suitId == savedId);
        if (startIndex < 0) startIndex = 0;

        StartCoroutine(RebuildAndFocus(startIndex, instant: true));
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
        if (suits.Count == 0 || slots.Count == 0 || scrollRect == null || content == null) return;

        int nearest = GetNearestCenterIndex();
        if (nearest != currentCenterIndex)
        {
            currentCenterIndex = nearest;
            RefreshCenterUI();
        }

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
                RefreshCenterUI();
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

    private void ApplyCenterPadding()
    {
        if (scrollRect == null || scrollRect.viewport == null || content == null || slots.Count == 0)
            return;

        HorizontalLayoutGroup hlg = content.GetComponent<HorizontalLayoutGroup>();
        if (hlg == null) return;

        float viewportWidth = scrollRect.viewport.rect.width;
        float slotWidth = slots[0].rect.width;
        int sidePadding = Mathf.Max(0, Mathf.RoundToInt((viewportWidth - slotWidth) * 0.5f));

        hlg.padding.left = sidePadding;
        hlg.padding.right = sidePadding;
        hlg.childAlignment = TextAnchor.MiddleLeft;

        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
    }

    private IEnumerator RebuildAndFocus(int startIndex, bool instant)
    {
        yield return new WaitForEndOfFrame();
        Canvas.ForceUpdateCanvases();

        ApplyCenterPadding();

        yield return new WaitForEndOfFrame();
        Canvas.ForceUpdateCanvases();

        FocusSuit(startIndex, instant);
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

    private void RefreshCenterUI()
    {
        if (suits.Count == 0) return;

        SuitItem item = suits[currentCenterIndex];
        bool owned = IsOwned(item);
        string equippedId = PlayerPrefs.GetString(SELECTED_SUIT_KEY, "");
        bool isEquipped = owned && (equippedId == item.suitId);

        if (suitNameText != null)
        {
            suitNameText.text = item.suitName;
        }

        if (isEquipped)
        {
            // Đang equip: ẩn hẳn nút, chỉ hiện image tick
            if (actionButton != null)
            {
                actionButton.interactable = false;
                actionButton.gameObject.SetActive(false);
            }
            if (actionButtonText != null) actionButtonText.gameObject.SetActive(false);
            if (equippedTickObject != null) equippedTickObject.SetActive(true);
            return;
        }

        // Không equip: hiện lại nút, tắt image tick
        if (equippedTickObject != null) equippedTickObject.SetActive(false);

        if (actionButton != null)
        {
            actionButton.gameObject.SetActive(true);
            actionButton.interactable = true;
        }

        if (actionButtonText != null)
        {
            actionButtonText.gameObject.SetActive(true);
            actionButtonText.text = owned ? "SELECT" : $"{moneyPrefix}{item.price}";
        }
    }

    private void OnActionButtonClick()
    {
        if (suits.Count == 0) return;

        SuitItem item = suits[currentCenterIndex];
        bool owned = IsOwned(item);
        string equippedId = PlayerPrefs.GetString(SELECTED_SUIT_KEY, "");

        if (owned && equippedId == item.suitId) return;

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

            RefreshAllSlotVisuals();
            RefreshMoneyUI();
            RefreshCenterUI();
            return;
        }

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
        yield return new WaitForEndOfFrame();
        Canvas.ForceUpdateCanvases();
        float targetX = GetContentXForCenter(index);
        content.anchoredPosition = new Vector2(targetX, content.anchoredPosition.y);
    }

    private float GetContentXForCenter(int index)
    {
        if (slots.Count == 0 || scrollRect == null || scrollRect.viewport == null || content == null)
            return content.anchoredPosition.x;

        RectTransform item = slots[index];
        float viewportCenterX = scrollRect.viewport.TransformPoint(scrollRect.viewport.rect.center).x;
        float itemCenterX = item.TransformPoint(item.rect.center).x;

        return content.anchoredPosition.x + (viewportCenterX - itemCenterX);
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
    private void RefreshCharacterPreview(string suitId)
    {
        if (skinDatabase == null) return;

        SkinParts skin = skinDatabase.FindById(suitId);
        if (skin == null) return;

        if (previewHead != null && skin.head != null) previewHead.sprite = skin.head;
        if (previewTorso != null && skin.torso != null) previewTorso.sprite = skin.torso;
        if (previewUpperArmL != null && skin.upperArmL != null) previewUpperArmL.sprite = skin.upperArmL;
        if (previewLowerArmL != null && skin.lowerArmL != null) previewLowerArmL.sprite = skin.lowerArmL;
        if (previewUpperArmR != null && skin.upperArmR != null) previewUpperArmR.sprite = skin.upperArmR;
        if (previewLowerArmR != null && skin.lowerArmR != null) previewLowerArmR.sprite = skin.lowerArmR;
        if (previewUpperLegL != null && skin.upperLegL != null) previewUpperLegL.sprite = skin.upperLegL;
        if (previewLowerLegL != null && skin.lowerLegL != null) previewLowerLegL.sprite = skin.lowerLegL;
        if (previewUpperLegR != null && skin.upperLegR != null) previewUpperLegR.sprite = skin.upperLegR;
        if (previewLowerLegR != null && skin.lowerLegR != null) previewLowerLegR.sprite = skin.lowerLegR;
    }
}