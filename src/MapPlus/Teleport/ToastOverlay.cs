using UnityEngine;

namespace MapPlus.Teleport;

internal sealed class ToastOverlay : MonoBehaviour
{
    private const float Duration = 2.5f;

    private static ToastOverlay? _instance;

    private string _message = string.Empty;
    private float _until;
    private GUIStyle? _style;
    private GUIStyle? _shadow;

    public static void Show(string message)
    {
        MapPlusPlugin.Log.Info(message);
        if (_instance is null)
        {
            return;
        }
        _instance._message = message;
        _instance._until = Time.realtimeSinceStartup + Duration;
    }

    private void Awake()
    {
        _instance = this;
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    private void OnGUI()
    {
        if (Time.realtimeSinceStartup > _until || string.IsNullOrEmpty(_message))
        {
            return;
        }
        _style ??= new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.RoundToInt(Screen.height * 0.03f),
            fontStyle = FontStyle.Bold,
            normal = { textColor = new Color(0.953f, 0.914f, 0.827f) }
        };
        _style.fontSize = Mathf.RoundToInt(Screen.height * 0.03f);
        _shadow ??= new GUIStyle(_style) { normal = { textColor = new Color(0.169f, 0.11f, 0.176f) } };
        Rect rect = new(0f, Screen.height * 0.82f, Screen.width, Screen.height * 0.08f);
        _shadow.fontSize = _style.fontSize;
        GUI.Label(new Rect(rect.x + 2f, rect.y + 2f, rect.width, rect.height), _message, _shadow);
        GUI.Label(rect, _message, _style);
    }
}
