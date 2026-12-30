using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class UIButton : MonoBehaviour
{
    [SerializeField] private Button Button_Base;
    [SerializeField] private TextMeshProUGUI Text_Base;
    [SerializeField] private Image Image_Base;
    [SerializeField] private Image Image_Select;
    [SerializeField] private bool _toggleSelectionOnClick = true;

    public bool IsSelected =>
        Image_Select != null &&
        Image_Select.gameObject.activeSelf;

    public bool IsInteractable =>
        Button_Base != null &&
        Button_Base.interactable;

    private void Awake()
    {
        InitUIButton();
        SetSelected(false);
    }

    private void OnEnable()
    {
        if (_toggleSelectionOnClick)
            BindOnClickButtonEvent(ToggleSelected);
    }

    private void OnDisable()
    {
        UnBindOnClickButtonEvent(ToggleSelected);
    }

    private void InitUIButton()
    {
        if (Button_Base == null)
            Button_Base = GetComponentInChildren<Button>(true);
    }

    public void BindOnClickButtonEvent(UnityAction onClickCallback)
    {
        InitUIButton();

        if (Button_Base == null || onClickCallback == null)
            return;

        Button_Base.onClick.RemoveListener(onClickCallback);
        Button_Base.onClick.AddListener(onClickCallback);
    }

    public void UnBindOnClickButtonEvent(UnityAction onClickCallback)
    {
        if (Button_Base == null || onClickCallback == null)
            return;

        Button_Base.onClick.RemoveListener(onClickCallback);
    }

    public void ChangeButtonText(string buttonStr)
    {
        if (Text_Base != null)
            Text_Base.text = buttonStr;
    }

    public void ChangeButtonImage(Sprite sprite)
    {
        if (Image_Base != null)
            Image_Base.sprite = sprite;
    }

    public void SetSelected(bool selected)
    {
        if (Image_Select != null)
            Image_Select.gameObject.SetActive(selected);
    }

    public void ToggleSelected()
    {
        SetSelected(!IsSelected);
    }

    public void SetInteractable(bool interactable)
    {
        InitUIButton();

        if (Button_Base != null)
            Button_Base.interactable = interactable;
    }
}