using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class LostSignalUIBuilder
{
    [MenuItem("Tools/LOST SIGNAL/Create Puzzle UI")]
    public static void CreatePuzzleUI()
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            EditorUtility.DisplayDialog("LOST SIGNAL", "No Canvas found in the open scene. Create a Canvas first.", "OK");
            return;
        }

        Transform existing = canvas.transform.Find("LostSignalPanel");
        if (existing != null)
        {
            Selection.activeGameObject = existing.gameObject;
            EditorUtility.DisplayDialog("LOST SIGNAL", "LostSignalPanel already exists under this Canvas. Selected it instead of making a duplicate.", "OK");
            return;
        }

        GameObject root = MakeUI("LostSignalPanel", canvas.transform);
        RectTransform rootRect = root.GetComponent<RectTransform>();
        Stretch(rootRect);
        Image bg = root.GetComponent<Image>();
        bg.color = new Color32(7, 15, 10, 250);

        GameObject content = MakeUI("Content", root.transform);
        RectTransform cr = content.GetComponent<RectTransform>();
        cr.anchorMin = new Vector2(0.08f, 0.06f);
        cr.anchorMax = new Vector2(0.92f, 0.94f);
        cr.offsetMin = cr.offsetMax = Vector2.zero;

        TMP_Text title = MakeText("Title", content.transform, "LOST SIGNAL", 36, new Color32(124, 255, 155, 255));
        SetRect(title.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -10), new Vector2(0, 65));
        title.alignment = TextAlignmentOptions.Center;

        TMP_Text subtitle = MakeText("Subtitle", content.transform, "RECOVERY TERMINAL v0.8  //  ARCHIVE DAMAGED", 16, new Color32(111, 167, 128, 255));
        SetRect(subtitle.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -65), new Vector2(0, 35));
        subtitle.alignment = TextAlignmentOptions.Center;

        TMP_Text encrypted = MakeText("EncryptedMessage", content.transform,
            "ENCRYPTED TRANSMISSION\\nWKH VLJQDO EHJLQV", 24, new Color32(180, 255, 197, 255));
        SetRect(encrypted.rectTransform, new Vector2(0.03f, 0.70f), new Vector2(0.52f, 0.86f), Vector2.zero, Vector2.zero);
        encrypted.alignment = TextAlignmentOptions.Center;
        encrypted.color = new Color32(180, 255, 197, 255);

        TMP_Text decoderLabel = MakeText("DecoderLabel", content.transform, "DECODER SHIFT (0-25)", 16, new Color32(124, 255, 155, 255));
        SetRect(decoderLabel.rectTransform, new Vector2(0.03f, 0.62f), new Vector2(0.30f, 0.69f), Vector2.zero, Vector2.zero);

        GameObject inputObj = MakeUI("ShiftInput", content.transform);
        Image inputBg = inputObj.GetComponent<Image>();
        inputBg.color = new Color32(20, 40, 27, 255);
        RectTransform ir = inputObj.GetComponent<RectTransform>();
        SetRect(ir, new Vector2(0.03f, 0.54f), new Vector2(0.20f, 0.62f), Vector2.zero, Vector2.zero);
        TMP_InputField input = inputObj.AddComponent<TMP_InputField>();
        TMP_Text inputText = MakeText("Text", inputObj.transform, "03", 22, Color.white);
        Stretch(inputText.rectTransform);
        inputText.margin = new Vector4(10, 4, 10, 4);
        inputText.alignment = TextAlignmentOptions.Center;
        TMP_Text placeholder = MakeText("Placeholder", inputObj.transform, "03", 22, new Color32(100, 130, 108, 255));
        Stretch(placeholder.rectTransform);
        placeholder.alignment = TextAlignmentOptions.Center;
        input.textComponent = inputText;
        input.placeholder = placeholder;
        input.text = "03";
        input.contentType = TMP_InputField.ContentType.IntegerNumber;

        Button decode = MakeButton("DecodeButton", content.transform, "DECODE", new Vector2(0.23f, 0.54f), new Vector2(0.43f, 0.62f));
        TMP_Text decoded = MakeText("DecodedText", content.transform,
            "Enter the decoder shift, then press DECODE.", 18, new Color32(180, 255, 197, 255));
        SetRect(decoded.rectTransform, new Vector2(0.03f, 0.39f), new Vector2(0.52f, 0.52f), Vector2.zero, Vector2.zero);
        decoded.alignment = TextAlignmentOptions.Center;

        TMP_Text fragments = MakeText("FragmentsText", content.transform, "", 18, new Color32(180, 255, 197, 255));
        SetRect(fragments.rectTransform, new Vector2(0.58f, 0.26f), new Vector2(0.97f, 0.84f), Vector2.zero, Vector2.zero);
        fragments.alignment = TextAlignmentOptions.TopLeft;

        TMP_Text status = MakeText("StatusText", content.transform, "ARCHIVE DAMAGED // 0 OF 8 FRAGMENTS RECOVERED", 14, new Color32(111, 167, 128, 255));
        SetRect(status.rectTransform, new Vector2(0.03f, 0.20f), new Vector2(0.97f, 0.26f), Vector2.zero, Vector2.zero);
        status.alignment = TextAlignmentOptions.Center;

        Button reveal = MakeButton("RevealFragmentButton", content.transform, "RECOVER NEXT FRAGMENT", new Vector2(0.03f, 0.08f), new Vector2(0.35f, 0.17f));
        Button restore = MakeButton("RestoreButton", content.transform, "RESTORE LOCATION", new Vector2(0.38f, 0.08f), new Vector2(0.67f, 0.17f));
        Button close = MakeButton("CloseButton", content.transform, "CLOSE", new Vector2(0.80f, 0.08f), new Vector2(0.97f, 0.17f));

        GameObject manager = new GameObject("LostSignalGameManager");
        Undo.RegisterCreatedObjectUndo(manager, "Create LOST SIGNAL manager");
        manager.transform.SetParent(canvas.transform, false);
        LostSignalPuzzle puzzle = manager.AddComponent<LostSignalPuzzle>();
        puzzle.rootPanel = root;
        puzzle.statusText = status;
        puzzle.decodedText = decoded;
        puzzle.fragmentsText = fragments;
        puzzle.shiftInput = input;
        puzzle.decodeButton = decode;
        puzzle.revealButton = reveal;
        puzzle.restoreButton = restore;
        puzzle.closeButton = close;

        root.SetActive(false);
        Selection.activeGameObject = root;
        EditorUtility.DisplayDialog("LOST SIGNAL", "Created LostSignalPanel and LostSignalGameManager. The panel starts hidden. Press Play, then enable LostSignalPanel in the Hierarchy to test it.", "OK");
    }

    static GameObject MakeUI(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        Undo.RegisterCreatedObjectUndo(go, "Create " + name);
        go.transform.SetParent(parent, false);
        return go;
    }

    static TMP_Text MakeText(string name, Transform parent, string value, float size, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        Undo.RegisterCreatedObjectUndo(go, "Create " + name);
        go.transform.SetParent(parent, false);
        TMP_Text text = go.GetComponent<TMP_Text>();
        text.text = value;
        text.fontSize = size;
        text.color = color;
        text.enableWordWrapping = true;
        text.raycastTarget = false;
        return text;
    }

    static Button MakeButton(string name, Transform parent, string label, Vector2 min, Vector2 max)
    {
        GameObject go = MakeUI(name, parent);
        Image image = go.GetComponent<Image>();
        image.color = new Color32(20, 40, 27, 255);
        Button button = go.AddComponent<Button>();
        button.targetGraphic = image;
        ColorBlock colors = button.colors;
        colors.normalColor = new Color32(20, 40, 27, 255);
        colors.highlightedColor = new Color32(36, 75, 47, 255);
        colors.pressedColor = new Color32(55, 105, 66, 255);
        colors.selectedColor = colors.highlightedColor;
        button.colors = colors;

        RectTransform rect = go.GetComponent<RectTransform>();
        SetRect(rect, min, max, Vector2.zero, Vector2.zero);

        TMP_Text text = MakeText("Label", go.transform, label, 15, new Color32(180, 255, 197, 255));
        Stretch(text.rectTransform);
        text.alignment = TextAlignmentOptions.Center;
        text.margin = new Vector4(5, 4, 5, 4);
        return button;
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
    }
}
