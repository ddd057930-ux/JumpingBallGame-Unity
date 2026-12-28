using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Переключатель 5 режимов камеры для Лабораторной работы №2
/// (клавиши 1–5 или кнопки интерфейса): FPS, TPS, 2D сбоку, 2D сверху, Изометрия.
/// </summary>
public class CameraModeSwitcher : MonoBehaviour
{
    public Camera targetCamera;
    public Text modeLabel;

    private void Start()
    {
        if (targetCamera == null) targetCamera = Camera.main;
        SetMode(2); // По умолчанию вид от третьего лица (TPS)
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SetMode(1);
        else if (Input.GetKeyDown(KeyCode.Alpha2)) SetMode(2);
        else if (Input.GetKeyDown(KeyCode.Alpha3)) SetMode(3);
        else if (Input.GetKeyDown(KeyCode.Alpha4)) SetMode(4);
        else if (Input.GetKeyDown(KeyCode.Alpha5)) SetMode(5);
    }

    public void SetMode(int mode)
    {
        if (targetCamera == null) targetCamera = Camera.main;
        if (targetCamera == null) return;

        Transform camTr = targetCamera.transform;
        string modeName;

        switch (mode)
        {
            case 1: // FPS
                targetCamera.orthographic = false;
                targetCamera.fieldOfView = 60f;
                camTr.position = new Vector3(0f, 1.5f, -0.5f);
                camTr.rotation = Quaternion.Euler(0f, 0f, 0f);
                modeName = "Режим 1: Вид от первого лица (FPS)";
                break;

            case 2: // TPS
                targetCamera.orthographic = false;
                targetCamera.fieldOfView = 60f;
                camTr.position = new Vector3(0f, 2f, -5f);
                camTr.rotation = Quaternion.Euler(5f, 0f, 0f);
                modeName = "Режим 2: Вид от третьего лица (TPS)";
                break;

            case 3: // 2D сбоку (платформер)
                targetCamera.orthographic = true;
                targetCamera.orthographicSize = 5f;
                camTr.position = new Vector3(0f, 0f, -10f);
                camTr.rotation = Quaternion.Euler(0f, 0f, 0f);
                modeName = "Режим 3: 2D вид сбоку (Orthographic)";
                break;

            case 4: // 2D сверху (top-down)
                targetCamera.orthographic = true;
                targetCamera.orthographicSize = 6.5f;
                camTr.position = new Vector3(0f, 10f, 0f);
                camTr.rotation = Quaternion.Euler(90f, 0f, 0f);
                modeName = "Режим 4: 2D вид сверху (Top-Down)";
                break;

            case 5: // Изометрический вид
            default:
                targetCamera.orthographic = true;
                targetCamera.orthographicSize = 6.0f;
                camTr.position = new Vector3(-5f, 5f, -5f);
                camTr.rotation = Quaternion.Euler(35f, 45f, 0f);
                modeName = "Режим 5: Изометрический вид";
                break;
        }

        if (modeLabel != null)
        {
            modeLabel.text = modeName + " [Клавиши 1–5]";
        }
    }
}
