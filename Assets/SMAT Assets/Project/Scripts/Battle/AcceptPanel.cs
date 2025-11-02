using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class AcceptPanel : Page
{
    [SerializeField] private Button acceptButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private TextMeshProUGUI textUI;

    private UnityEvent onAccept = new UnityEvent();
        private UnityEvent onCancel = new UnityEvent();


    private void Awake()
    {
        acceptButton.onClick.AddListener(Accept);
        cancelButton.onClick.AddListener(Cancel);
    }
    private void OnDestroy()
    {
        acceptButton.onClick.RemoveListener(Accept);
        cancelButton.onClick.RemoveListener(Cancel);
    }


    public void Ask(UnityAction accept, UnityAction cancel = null, string text = "")
    {
        onAccept.RemoveAllListeners();
        onCancel.RemoveAllListeners();

        onAccept.AddListener(accept);
        if (cancel != null) onCancel.AddListener(cancel);

        SetText(text);

        Open();
    }


    private void Cancel()
    {
        onCancel?.Invoke();
        Close();
    }
    private void Accept()
    {
        onAccept?.Invoke();
        Close();
    }
    private void SetText(string text)
    {
        textUI.text = text;
    }
}
