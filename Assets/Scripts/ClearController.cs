using UnityEngine;
using UnityEngine.SceneManagement;

public class ClearController : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            SceneManager.LoadScene("GameScene");
    }

    void OnGUI()
    {
        GUIStyle title = new GUIStyle(GUI.skin.label);
        title.alignment = TextAnchor.MiddleCenter;
        title.fontSize = Mathf.Clamp(Screen.height / 10, 28, 72);
        title.fontStyle = FontStyle.Bold;
        title.normal.textColor = new Color(0.15f, 0.3f, 0.45f);

        GUI.Label(new Rect(0, Screen.height * 0.12f, Screen.width, Screen.height * 0.16f),
                  "CLEAR!", title);

        GUIStyle hint = new GUIStyle(title);
        hint.fontSize = Mathf.Clamp(Screen.height / 28, 14, 26);
        hint.fontStyle = FontStyle.Normal;
        GUI.Label(new Rect(0, Screen.height * 0.73f, Screen.width, 50),
                  "Click anywhere to play again", hint);
    }
}
