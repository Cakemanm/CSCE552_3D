using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PipBar : MonoBehaviour
{
    [SerializeField] private GameObject pipPrefab;   // one icon, with a child Image named "Fill"
    [SerializeField] private int valuePerPip = 2;    // each icon holds this much

    private List<Image> fills = new List<Image>();

    public void SetValue(int current, int max)
    {
        // Make sure there are enough icons for the max value
        int pipCount = Mathf.CeilToInt(max / (float)valuePerPip);
        while (fills.Count < pipCount) AddPip();
        while (fills.Count > pipCount) RemovePip();

        // Fill each icon with its share of the current value
        for (int i = 0; i < fills.Count; i++)
        {
            int valueInPip = Mathf.Clamp(current - i * valuePerPip, 0, valuePerPip);
            fills[i].fillAmount = valueInPip / (float)valuePerPip;
        }
    }

    void AddPip()
    {
        GameObject pip = Instantiate(pipPrefab, transform);
        fills.Add(pip.transform.Find("Fill").GetComponent<Image>());
    }

    void RemovePip()
    {
        int last = fills.Count - 1;
        Destroy(fills[last].transform.parent.gameObject);
        fills.RemoveAt(last);
    }
}