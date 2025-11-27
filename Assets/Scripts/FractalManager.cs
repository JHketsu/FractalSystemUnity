using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FractalManager : MonoBehaviour
{
    [Header("Generators")]
    public List<BaseFractalGenerator> generators;
    [Header("UI Reference")]
    public TMP_Dropdown selector;
    public TMP_Text hotkeyInfoText;
    // fractal index & amounts
    private int selectedIndex = -1;
    private int currentIndex = -1;
    private BaseFractalGenerator currentGen;
  
    void Start()
    {
        for (int i = 0; i < generators.Count; i++)
        {
            generators[i].gameObject.SetActive(false);
        }
        PopulateDropdown();
        SelectFractal(0);
        UpdateParameterUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (currentGen != null)
            {
                currentGen.StepIteration();
            }
        }
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (currentGen != null)
            {
                currentGen.UpperScale();
            }
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (currentGen != null)
            {
                currentGen.LowerScale();
            }
        }
    }

    // call by UI dropdown, to select current active 
    public void SelectFractal(int index)
    {
        if (index < 0  || index >= generators.Count) return;
        if (selectedIndex == index) return;

        selectedIndex = index;
        Debug.Log($"SelectFractal: No.{index} fractal has been choosed");
        UpdateParameterUI();
    }

    // call by UI button, to confirm and draw
    public void OnButtonConfirmClicked()
    {
        if (selectedIndex == -1 || generators.Count == 0) return;
        currentIndex = selectedIndex;
        currentGen = generators[currentIndex];
        // active process
        for (int i = 0; i < generators.Count; i++)
        {
            if (generators[i] != null)
            {
                generators[i].gameObject.SetActive(i == currentIndex);
            }
        }
        // do the generate
        currentGen.Generate();
    }
    public void OnButtonClearClicked()
    {
        if (currentIndex == -1 || generators.Count == 0) return;
        generators[currentIndex].gameObject.SetActive(false);
        generators[currentIndex].ResetGeneration();
        currentGen = null;
        currentIndex = -1;
    }
    // populate dropdown
    private void PopulateDropdown()
    {
        if (selector == null)
        {
            Debug.LogError("miss selector");
            return;
        }
        selector.ClearOptions();

        List<string> options = new List<string>();
        for (int i = 0; i < generators.Count; i++) {
            if (generators[i] != null)
            {
                string className = generators[i].GetType().Name;
                options.Add(className);
            }
        }

        selector.AddOptions(options);
        if(options.Count > 0)
        {
            selector.value = 0;
        }
    }

    private void UpdateParameterUI()
    {
        if (hotkeyInfoText == null)
        {
            Debug.LogError("miss hotkeyInfoText");
            return;
        }
        string hotkeyInfo = "hot key instruction:\n";

        hotkeyInfo += " - [Space]: increase depth/interation\n";
        hotkeyInfo += " - [↑/↓]: Adjust Scale/Height \n";

        if (selectedIndex == 6) // not good practice, but ok for now
        {
            Debug.Log("match TerrainGenerator");
            hotkeyInfo += " - [R/S]: Adjust Roughness\n";
        }
        hotkeyInfoText.text = hotkeyInfo;
    }
}
