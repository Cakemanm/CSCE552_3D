using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// Lists the controls straight from your Input Actions asset,
// so it stays correct whenever you add or change a binding.
public class ControlsMenu : SubMenu
{
    [SerializeField] private InputActionAsset actions;    // InputSystem_Actions
    [SerializeField] private string actionMap = "Player";
    [SerializeField] private TextMeshProUGUI controlsText;
    [SerializeField] private List<string> hiddenActions = new List<string> { "Look", "Previous", "Next" };

    void OnEnable()
    {
        controlsText.text = BuildText();
    }

    string BuildText()
    {
        string text = "<b>CONTROLS</b>\n\n";

        foreach (InputAction action in actions.FindActionMap(actionMap).actions)
        {
            if (hiddenActions.Contains(action.name)) continue;

            string key = FirstKeyboardMouseBinding(action);
            if (key == null) continue;

            text += $"{TextUtils.Nicify(action.name)}<pos=55%>{key}\n";
        }

        return text;
    }

    // Finds the first keyboard or mouse binding, so gamepad buttons aren't listed
    // Finds the first keyboard or mouse binding, so gamepad buttons aren't listed
    string FirstKeyboardMouseBinding(InputAction action)
    {
        // Leave out interaction words like "Press"
        var options = InputBinding.DisplayStringOptions.DontIncludeInteractions;

        for (int i = 0; i < action.bindings.Count; i++)
        {
            InputBinding binding = action.bindings[i];
            if (binding.isPartOfComposite) continue;

            if (binding.isComposite)
            {
                // A composite like WASD: take the first keyboard key for each part (up, down, left, right)
                List<string> keys = new List<string>();
                List<string> partsDone = new List<string>();

                for (int j = i + 1; j < action.bindings.Count && action.bindings[j].isPartOfComposite; j++)
                {
                    InputBinding part = action.bindings[j];
                    if (!IsKeyboardOrMouse(part.effectivePath) || partsDone.Contains(part.name)) continue;

                    partsDone.Add(part.name);
                    keys.Add(action.GetBindingDisplayString(j, options));
                }

                if (keys.Count > 0) return string.Join("/", keys);
            }
            else if (IsKeyboardOrMouse(binding.effectivePath))
            {
                return action.GetBindingDisplayString(i, options);
            }
        }

        return null;
    }

    bool IsKeyboardOrMouse(string path)
    {
        return path.StartsWith("<Keyboard>") || path.StartsWith("<Mouse>");
    }
}
