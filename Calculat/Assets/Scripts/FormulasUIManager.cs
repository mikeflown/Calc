
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FormulasUIManager : MonoBehaviour
{
    public FormulasDatabaseSO database;
    public Transform contentParent;
    public GameObject blockPrefab;
    public GameObject inputFieldPrefab;
    private void Start()
    {
        if (database == null)
            database = Resources.Load<FormulasDatabaseSO>("FormulasDatabase");
        if (database == null || contentParent == null)
        {
            Debug.LogError("Database or Content parent is missing!");
            return;
        }

        BuildUI();
    }
    public void BuildUI()
    {
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);
        foreach (var entry in database.formulas)
        {
            CreateBlock(entry);
        }
    }
    private void CreateBlock(FormulaEntry entry)
    {
        var blockGO = new GameObject("FormulaBlock", typeof(RectTransform));
        blockGO.transform.SetParent(contentParent, false);
        var le = blockGO.AddComponent<LayoutElement>();
        le.minHeight = 72f;
        le.preferredHeight = 80f;
        le.flexibleWidth = 1f;
        var hlg = blockGO.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 10f;
        hlg.padding = new RectOffset(12, 12, 8, 8);
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = true;
        blockGO.AddComponent<Image>().color = new Color(0.18f, 0.18f, 0.22f, 0.95f);
        var textGO = new GameObject("Formula", typeof(RectTransform));
        textGO.transform.SetParent(blockGO.transform, false);
        var tmp = textGO.AddComponent<TextMeshProUGUI>();
        tmp.fontSize = 18;
        tmp.alignment = TextAlignmentOptions.MidlineLeft;
        tmp.text = entry.displayText;
        var textLE = textGO.AddComponent<LayoutElement>();
        textLE.minWidth = 180f;
        textLE.preferredWidth = 240f;
        textLE.flexibleWidth = 1.5f;
        var inputsGO = new GameObject("Inputs", typeof(RectTransform));
        inputsGO.transform.SetParent(blockGO.transform, false);
        var inputsHLG = inputsGO.AddComponent<HorizontalLayoutGroup>();
        inputsHLG.spacing = 8f;
        inputsHLG.childControlWidth = true;
        inputsHLG.childForceExpandWidth = true;
        var inputsLE = inputsGO.AddComponent<LayoutElement>();
        inputsLE.flexibleWidth = 2f;
        inputsLE.minWidth = 200f;
        var btnGO = new GameObject("Calculate", typeof(RectTransform));
        btnGO.transform.SetParent(blockGO.transform, false);
        var btnImage = btnGO.AddComponent<Image>();
        btnImage.color = new Color(0.2f, 0.5f, 0.9f);
        var btn = btnGO.AddComponent<Button>();
        var btnTextGO = new GameObject("Text", typeof(RectTransform));
        btnTextGO.transform.SetParent(btnGO.transform, false);
        var btnTMP = btnTextGO.AddComponent<TextMeshProUGUI>();
        btnTMP.text = "Calculate";
        btnTMP.fontSize = 16;
        btnTMP.alignment = TextAlignmentOptions.Center;
        btnTMP.color = Color.white;
        var btnTextRect = btnTextGO.GetComponent<RectTransform>();
        btnTextRect.anchorMin = Vector2.zero;
        btnTextRect.anchorMax = Vector2.one;
        btnTextRect.offsetMin = Vector2.zero;
        btnTextRect.offsetMax = Vector2.zero;
        var btnLE = btnGO.AddComponent<LayoutElement>();
        btnLE.minWidth = 100f;
        btnLE.preferredWidth = 110f;
        var resultGO = new GameObject("Result", typeof(RectTransform));
        resultGO.transform.SetParent(blockGO.transform, false);
        var resultTMP = resultGO.AddComponent<TextMeshProUGUI>();
        resultTMP.fontSize = 18;
        resultTMP.alignment = TextAlignmentOptions.Center;
        resultTMP.text = "-";
        var resultLE = resultGO.AddComponent<LayoutElement>();
        resultLE.minWidth = 80f;
        resultLE.preferredWidth = 100f;
        var blockUI = blockGO.AddComponent<FormulaBlockUI>();
        blockUI.formulaText = tmp;
        blockUI.inputsContainer = inputsGO.transform;
        blockUI.calculateButton = btn;
        blockUI.resultText = resultTMP;
        blockUI.Setup(entry, CreateSimpleInputField());
    }
    private GameObject CreateSimpleInputField()
    {
        var go = new GameObject("Input", typeof(RectTransform));
        var image = go.AddComponent<Image>();
        image.color = Color.white;
        var input = go.AddComponent<TMP_InputField>();
        var textArea = new GameObject("Text Area", typeof(RectTransform));
        textArea.transform.SetParent(go.transform, false);
        var textAreaRect = textArea.GetComponent<RectTransform>();
        textAreaRect.anchorMin = Vector2.zero;
        textAreaRect.anchorMax = Vector2.one;
        textAreaRect.offsetMin = new Vector2(8, 4);
        textAreaRect.offsetMax = new Vector2(-8, -4);
        textArea.AddComponent<RectMask2D>();
        var textGO = new GameObject("Text", typeof(RectTransform));
        textGO.transform.SetParent(textArea.transform, false);
        var text = textGO.AddComponent<TextMeshProUGUI>();
        text.fontSize = 16;
        text.color = Color.black;
        var textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        var phGO = new GameObject("Placeholder", typeof(RectTransform));
        phGO.transform.SetParent(textArea.transform, false);
        var ph = phGO.AddComponent<TextMeshProUGUI>();
        ph.fontSize = 14;
        ph.fontStyle = FontStyles.Italic;
        ph.color = new Color(0.5f, 0.5f, 0.5f, 0.8f);
        var phRect = phGO.GetComponent<RectTransform>();
        phRect.anchorMin = Vector2.zero;
        phRect.anchorMax = Vector2.one;
        phRect.offsetMin = Vector2.zero;
        phRect.offsetMax = Vector2.zero;
        input.textViewport = textAreaRect;
        input.textComponent = text;
        input.placeholder = ph;
        input.contentType = TMP_InputField.ContentType.DecimalNumber;
        var le = go.AddComponent<LayoutElement>();
        le.minWidth = 110f;
        le.preferredWidth = 140f;
        le.flexibleWidth = 1f;
        return go;
    }
}
