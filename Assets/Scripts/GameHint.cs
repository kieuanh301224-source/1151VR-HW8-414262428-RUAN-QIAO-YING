using UnityEngine;

public class GameHint : MonoBehaviour
{
    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = Mathf.Clamp(Screen.height / 36, 12, 22);
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = new Color(0.15f, 0.3f, 0.45f);
        GUI.Label(new Rect(15, 8, Screen.width - 30, 40),
                  "Left / Right: Move    Space: Jump", style);
    }
}
