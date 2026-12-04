using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VRKeyboard : MonoBehaviour
{
    [Header("Klawiatura VR")]
    [SerializeField] private GameObject keyboardCanvas;
    [SerializeField] private RectTransform keysParent;
    [SerializeField] private Button keyButtonPrefab;
    [SerializeField] private TMP_Text nicknamePreview;

    private const int MaxNameLength = 10;
    private string nickname = "";

    public event Action<string> NickConfirmed;

    private void Awake()
    {
        if (keyboardCanvas == null ||
            keysParent == null ||
            keyButtonPrefab == null ||
            nicknamePreview == null)
        {
            Debug.LogError("VRKeyboard: Nie przypisano wszystkich pol!");
            return;
        }

        CreateKeyboard();
        UpdatePreview();
    }

    private void CreateKeyboard()
    {
        string[] rows =
        {
            "QWERTYUIOP",
            "ASDFGHJKL",
            "ZXCVBNM"
        };

        for (int row = 0; row < rows.Length; row++)
        {
            string letters = rows[row];

            for (int col = 0; col < letters.Length; col++)
            {
                char letter = letters[col];

                float x =
                    (col - (letters.Length - 1) / 2f) * 73f;

                float y = 35f - row * 74f;

                Button button = CreateKey(
                    "Key_" + letter,
                    letter.ToString(),
                    new Vector2(x, y),
                    new Vector2(65, 65)
                );

                button.onClick.AddListener(() => AddLetter(letter));
            }
        }

        Button deleteButton = CreateKey(
            "Key_Delete",
            "USUN",
            new Vector2(-90, -190),
            new Vector2(130, 55)
        );

        deleteButton.onClick.AddListener(RemoveLetter);

        Button saveButton = CreateKey(
            "Key_Save",
            "ZAPISZ",
            new Vector2(90, -190),
            new Vector2(130, 55)
        );

        saveButton.onClick.AddListener(ConfirmNickname);
    }

    private Button CreateKey(
        string objectName,
        string label,
        Vector2 position,
        Vector2 size)
    {
        Button button = Instantiate(keyButtonPrefab, keysParent);

        button.gameObject.name = objectName;

        RectTransform rect =
            button.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;

        TMP_Text keyText =
            button.GetComponentInChildren<TMP_Text>();

        if (keyText != null)
        {
            keyText.text = label;
            keyText.fontSize = size.x > 65 ? 26 : 36;
        }

        return button;
    }

    private void AddLetter(char letter)
    {
        if (nickname.Length >= MaxNameLength)
            return;

        nickname += letter;
        UpdatePreview();
    }

    private void RemoveLetter()
    {
        if (nickname.Length == 0)
            return;

        nickname = nickname.Substring(
            0,
            nickname.Length - 1
        );

        UpdatePreview();
    }

    private void UpdatePreview()
    {
        nicknamePreview.text = nickname.Length == 0
            ? "NICK: _"
            : "NICK: " + nickname;
    }

    private void ConfirmNickname()
    {
        if (nickname.Length == 0)
        {
            Debug.LogWarning("Wpisz nick przed zapisaniem!");
            return;
        }

        Debug.Log("Wybrany nick: " + nickname);

        NickConfirmed?.Invoke(nickname);
    }

    public void Open()
    {
        nickname = "";
        UpdatePreview();

        keyboardCanvas.SetActive(true);
    }

    public void Close()
    {
        keyboardCanvas.SetActive(false);
    }
}