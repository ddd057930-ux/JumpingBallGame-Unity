using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    private Font uiFont;
    private Text recordText;
    private InputField nameInput;
    private string selectedColor = "Green";

    private GameObject startPanel;
    private GameObject exitPanel;
    private GameObject settingsPanel;

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 20);

        selectedColor = PlayerPrefs.GetString(ApplySettings.BallColorKey, "Green");

        if (GameObject.Find("MainMenuPanel") == null)
        {
            BuildMenu();
        }
        UpdateRecordText();
    }

    public void BuildMenu()
    {
        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject bg = CreatePanel("MainMenuPanel", canvasObj.transform, new Color(0.08f, 0.16f, 0.28f, 1f), Vector2.zero, new Vector2(1920f, 1080f));
        RectTransform bgRect = bg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        CreateLabel("Title", bg.transform, "JUMPING BALL", 68, new Vector2(0f, 290f), new Vector2(900f, 100f), Color.white);
        recordText = CreateLabel("RecordText", bg.transform, "Лучшее время: —", 28, new Vector2(0f, 195f), new Vector2(600f, 50f), Color.white);

        Color btnOrange = new Color(0.93f, 0.53f, 0.08f, 1f);
        CreateButton("StartButton", bg.transform, "СТАРТ", new Vector2(0f, 80f), new Vector2(420f, 75f), btnOrange, () => startPanel.SetActive(true));
        CreateButton("SettingsButton", bg.transform, "НАСТРОЙКИ", new Vector2(0f, -20f), new Vector2(420f, 75f), btnOrange, () => settingsPanel.SetActive(true));
        CreateButton("ExitButton", bg.transform, "ВЫХОД", new Vector2(0f, -120f), new Vector2(420f, 75f), btnOrange, () => exitPanel.SetActive(true));

        startPanel = CreateConfirmPanel("StartConfirmPanel", canvasObj.transform, "Вы точно готовы начать?", StartGame);
        exitPanel = CreateConfirmPanel("ExitConfirmPanel", canvasObj.transform, "Вы уверены, что хотите выйти?", ExitGame);
        settingsPanel = CreateSettingsPanel(canvasObj.transform);
    }

    public void UpdateRecordText()
    {
        if (recordText == null) return;
        if (PlayerPrefs.HasKey(GameManager.BestTimeKey))
        {
            float best = PlayerPrefs.GetFloat(GameManager.BestTimeKey);
            recordText.text = $"Лучшее время: {best:F2} сек.";
        }
        else
        {
            recordText.text = "Лучшее время: —";
        }
    }

    public void StartGame()
    {
        Checkpoint.ResetCheckpointState();
        SceneManager.LoadScene("SampleScene");
    }

    public void ExitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void SetColor(string colorName)
    {
        selectedColor = colorName;
    }

    public void SaveSettings()
    {
        string pName = nameInput != null && !string.IsNullOrWhiteSpace(nameInput.text)
            ? nameInput.text.Trim()
            : "Игрок";

        PlayerPrefs.SetString(ApplySettings.PlayerNameKey, pName);
        PlayerPrefs.SetString(ApplySettings.BallColorKey, selectedColor);
        PlayerPrefs.Save();

        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    private GameObject CreateConfirmPanel(string name, Transform parent, string message, UnityAction yesAction)
    {
        GameObject modal = CreatePanel(name, parent, new Color(0.11f, 0.22f, 0.38f, 0.98f), Vector2.zero, new Vector2(760f, 340f));
        CreateLabel("Prompt", modal.transform, message, 34, new Vector2(0f, 65f), new Vector2(700f, 80f), Color.white);

        Color btnOrange = new Color(0.93f, 0.53f, 0.08f, 1f);
        CreateButton("Yes", modal.transform, "ДА", new Vector2(-150f, -65f), new Vector2(260f, 70f), btnOrange, yesAction);
        CreateButton("No", modal.transform, "НЕТ", new Vector2(150f, -65f), new Vector2(260f, 70f), btnOrange, () => modal.SetActive(false));

        modal.SetActive(false);
        return modal;
    }

    private GameObject CreateSettingsPanel(Transform parent)
    {
        GameObject panel = CreatePanel("SettingsPanel", parent, new Color(0.11f, 0.22f, 0.38f, 0.98f), Vector2.zero, new Vector2(920f, 480f));
        CreateLabel("SettingsTitle", panel.transform, "НАСТРОЙКИ", 42, new Vector2(0f, 175f), new Vector2(500f, 65f), Color.white);

        CreateLabel("NameLabel", panel.transform, "Имя шарика:", 28, new Vector2(-190f, 95f), new Vector2(260f, 50f), Color.white);

        GameObject inputBg = CreatePanel("NameInput", panel.transform, Color.white, new Vector2(130f, 95f), new Vector2(360f, 52f));
        nameInput = inputBg.AddComponent<InputField>();
        Text inputText = CreateLabel("Text", inputBg.transform, "", 24, Vector2.zero, new Vector2(340f, 46f), Color.black);
        Text placeholder = CreateLabel("Placeholder", inputBg.transform, "Введите имя...", 24, Vector2.zero, new Vector2(340f, 46f), Color.gray);
        nameInput.textComponent = inputText;
        nameInput.placeholder = placeholder;
        nameInput.text = PlayerPrefs.GetString(ApplySettings.PlayerNameKey, "Varvara");

        CreateLabel("ColorLabel", panel.transform, "Цвет шарика:", 28, new Vector2(0f, 15f), new Vector2(320f, 45f), Color.white);

        CreateColorButton("GreenButton", panel.transform, "Зелёный", new Vector2(-300f, -55f), Color.green, "Green");
        CreateColorButton("RedButton", panel.transform, "Красный", new Vector2(-100f, -55f), Color.red, "Red");
        CreateColorButton("BlueButton", panel.transform, "Синий", new Vector2(100f, -55f), Color.blue, "Blue");
        CreateColorButton("YellowButton", panel.transform, "Жёлтый", new Vector2(300f, -55f), Color.yellow, "Yellow");

        Color btnOrange = new Color(0.93f, 0.53f, 0.08f, 1f);
        CreateButton("SaveSettingsButton", panel.transform, "СОХРАНИТЬ", new Vector2(-160f, -165f), new Vector2(280f, 68f), btnOrange, SaveSettings);
        CreateButton("CloseSettingsButton", panel.transform, "НАЗАД", new Vector2(160f, -165f), new Vector2(280f, 68f), btnOrange, () => panel.SetActive(false));

        panel.SetActive(false);
        return panel;
    }

    private void CreateColorButton(string name, Transform parent, string title, Vector2 pos, Color bgColor, string colorKey)
    {
        Color textColor = colorKey == "Yellow" || colorKey == "Green" ? Color.black : Color.white;
        Button btn = CreateButton(name, parent, title, pos, new Vector2(185f, 65f), bgColor, () => SetColor(colorKey));
        Text txt = btn.GetComponentInChildren<Text>();
        if (txt != null) txt.color = textColor;
    }

    private GameObject CreatePanel(string name, Transform parent, Color color, Vector2 pos, Vector2 size)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = obj.AddComponent<Image>();
        img.color = color;
        return obj;
    }

    private Text CreateLabel(string name, Transform parent, string content, int fontSize, Vector2 pos, Vector2 size, Color color)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Text txt = obj.AddComponent<Text>();
        txt.font = uiFont;
        txt.text = content;
        txt.fontSize = fontSize;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = color;
        return txt;
    }

    private Button CreateButton(string name, Transform parent, string label, Vector2 pos, Vector2 size, Color bgColor, UnityAction action)
    {
        GameObject obj = CreatePanel(name, parent, bgColor, pos, size);
        Button btn = obj.AddComponent<Button>();
        btn.onClick.AddListener(action);
        CreateLabel("Label", obj.transform, label, 28, Vector2.zero, size, Color.white);
        return btn;
    }
}
