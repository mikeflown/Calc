
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FormulaBlockUI : MonoBehaviour
{
    public TMP_Text formulaText;
    public Transform inputsContainer;
    public Button calculateButton;
    public TMP_Text resultText;
    private FormulaEntry _entry;
    private List<TMP_InputField> _inputs = new List<TMP_InputField>();
    public void Setup(FormulaEntry entry, GameObject inputPrefab)
    {
        _entry = entry;
        formulaText.text = entry.displayText;
        foreach (Transform child in inputsContainer)
            Destroy(child.gameObject);
        _inputs.Clear();
        for (int i = 0; i < entry.inputDescriptions.Length; i++)
        {
            var go = Instantiate(inputPrefab, inputsContainer);
            var input = go.GetComponent<TMP_InputField>();
            if (input != null)
            {
                input.contentType = TMP_InputField.ContentType.DecimalNumber;
                var ph = input.placeholder as TMP_Text;
                if (ph != null) ph.text = entry.inputDescriptions[i];
                _inputs.Add(input);
                input.onValueChanged.AddListener(_ => UpdateButton());
            }
        }
        calculateButton.onClick.RemoveAllListeners();
        calculateButton.onClick.AddListener(OnCalculate);
        UpdateButton();
    }
    private void UpdateButton()
    {
        bool valid = true;
        foreach (var input in _inputs)
        {
            if (string.IsNullOrWhiteSpace(input.text) ||
                !float.TryParse(input.text, System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out _))
            {
                valid = false;
                break;
            }
        }
        calculateButton.interactable = valid;
    }
    private void OnCalculate()
    {
        var values = new float[_inputs.Count];
        for (int i = 0; i < _inputs.Count; i++)
        {
            float.TryParse(_inputs[i].text, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out values[i]);
        }
        float result = PhysicsCalculator.Calculate(_entry.calculationType, values);
        resultText.text = result.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
    }
}
