using UnityEngine;
using UnityEngine.UI;

public class StaminaBarController : MonoBehaviour
{
    private RectTransform rectTransform;
    private Image image;
    private float maxWidth;
    
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();
        
        maxWidth = rectTransform.sizeDelta.x;
        
        image.type = Image.Type.Simple;
        image.color = new Color(1, 0, 0, 1);
        
        Debug.Log($"✓ StaminaBarController initialized! MaxWidth: {maxWidth}");
    }
    
    public void SetFillAmount(float fillAmount)
    {
        fillAmount = Mathf.Clamp01(fillAmount);
        
        Vector2 sizeDelta = rectTransform.sizeDelta;
        sizeDelta.x = maxWidth * fillAmount;
        rectTransform.sizeDelta = sizeDelta;
    }
}
