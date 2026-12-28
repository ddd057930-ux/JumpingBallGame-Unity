using UnityEngine;
using TMPro;

public class ApplySettings : MonoBehaviour
{
    public const string PlayerNameKey = "PlayerName";
    public const string BallColorKey = "BallColor";

    public TMP_Text nameLabel;

    private void Start()
    {
        ApplyBallColor();
        ApplyPlayerName();
    }

    private void LateUpdate()
    {
        if (nameLabel != null)
        {
            nameLabel.transform.position = transform.position + new Vector3(0f, 1.15f, 0f);
            if (Camera.main != null)
            {
                nameLabel.transform.rotation = Quaternion.LookRotation(
                    nameLabel.transform.position - Camera.main.transform.position
                );
            }
        }
    }

    public void ApplyBallColor()
    {
        string colorName = PlayerPrefs.GetString(BallColorKey, "Green");
        Renderer rend = GetComponent<Renderer>();
        if (rend == null) return;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit")
                        ?? Shader.Find("Standard")
                        ?? Shader.Find("Sprites/Default");
        Material mat = new Material(shader);

        switch (colorName)
        {
            case "Red":
                mat.color = new Color(0.9f, 0.2f, 0.2f);
                break;
            case "Blue":
                mat.color = new Color(0.2f, 0.45f, 0.95f);
                break;
            case "Yellow":
                mat.color = new Color(0.95f, 0.85f, 0.15f);
                break;
            case "Green":
            default:
                mat.color = new Color(0.2f, 0.8f, 0.3f);
                break;
        }

        rend.material = mat;
    }

    public void ApplyPlayerName()
    {
        string playerName = PlayerPrefs.GetString(PlayerNameKey, "Игрок");
        if (string.IsNullOrWhiteSpace(playerName))
        {
            playerName = "Игрок";
        }

        GameObject existing = GameObject.Find("PlayerNameLabel");
        if (existing == null)
        {
            existing = new GameObject("PlayerNameLabel");
        }

        nameLabel = existing.GetComponent<TextMeshPro>();
        if (nameLabel == null)
        {
            nameLabel = existing.AddComponent<TextMeshPro>();
        }

        nameLabel.text = playerName;
        nameLabel.fontSize = 4f;
        nameLabel.alignment = TextAlignmentOptions.Center;
        nameLabel.color = Color.white;
        nameLabel.transform.position = transform.position + new Vector3(0f, 1.15f, 0f);
    }
}
