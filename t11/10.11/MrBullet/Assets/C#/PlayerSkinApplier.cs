using UnityEngine;

public class PlayerSkinApplier : MonoBehaviour
{
    [Header("Các SpriteRenderer của nhân vật hiện tại")]
    [SerializeField] private SpriteRenderer headRenderer;
    [SerializeField] private SpriteRenderer torsoRenderer;
    [SerializeField] private SpriteRenderer upperArmLRenderer;
    [SerializeField] private SpriteRenderer lowerArmLRenderer;
    [SerializeField] private SpriteRenderer upperArmRRenderer;
    [SerializeField] private SpriteRenderer lowerArmRRenderer;
    [SerializeField] private SpriteRenderer upperLegLRenderer;
    [SerializeField] private SpriteRenderer lowerLegLRenderer;
    [SerializeField] private SpriteRenderer upperLegRRenderer;
    [SerializeField] private SpriteRenderer lowerLegRRenderer;

    [Header("Dữ liệu skin dùng chung")]
    [SerializeField] private SkinDatabase skinDatabase;
    [SerializeField] private string defaultSuitId = "blue-suit_body";

    private const string SELECTED_SUIT_KEY = "SelectedSuitId";

    private void Start()
    {
        ApplySelectedSkin();
    }

    public void ApplySelectedSkin()
    {
        if (skinDatabase == null) return;

        string selectedId = PlayerPrefs.GetString(SELECTED_SUIT_KEY, defaultSuitId);
        if (string.IsNullOrEmpty(selectedId)) return;

        SkinParts skin = skinDatabase.FindById(selectedId);
        if (skin == null) return;

        if (headRenderer != null && skin.head != null) headRenderer.sprite = skin.head;
        if (torsoRenderer != null && skin.torso != null) torsoRenderer.sprite = skin.torso;
        if (upperArmLRenderer != null && skin.upperArmL != null) upperArmLRenderer.sprite = skin.upperArmL;
        if (lowerArmLRenderer != null && skin.lowerArmL != null) lowerArmLRenderer.sprite = skin.lowerArmL;
        if (upperArmRRenderer != null && skin.upperArmR != null) upperArmRRenderer.sprite = skin.upperArmR;
        if (lowerArmRRenderer != null && skin.lowerArmR != null) lowerArmRRenderer.sprite = skin.lowerArmR;
        if (upperLegLRenderer != null && skin.upperLegL != null) upperLegLRenderer.sprite = skin.upperLegL;
        if (lowerLegLRenderer != null && skin.lowerLegL != null) lowerLegLRenderer.sprite = skin.lowerLegL;
        if (upperLegRRenderer != null && skin.upperLegR != null) upperLegRRenderer.sprite = skin.upperLegR;
        if (lowerLegRRenderer != null && skin.lowerLegR != null) lowerLegRRenderer.sprite = skin.lowerLegR;
    }
}