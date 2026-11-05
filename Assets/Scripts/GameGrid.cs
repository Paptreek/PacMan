using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameGrid : MonoBehaviour
{
    private int _columns = 29;
    private int _rows = 21;
    
    private void Start()
    {
        for (int x = 0; x < _columns; x++)
        {
            for (int y = 0; y < _rows; y++)
            {
                CreateWorldText(new Vector2(x - 14, y - 10), $"{x - 14}\n{y - 10}");
            }
        }
    }

    private void Update()
    {
        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            gameObject.SetActive(false);
        }
    }

    public void CreateWorldText(Vector2 localPosition, string text)
    {
        GameObject gameObject = new GameObject("WorldText", typeof(TextMeshPro));
        Transform transform = gameObject.transform;
        transform.localPosition = localPosition;

        TextMeshPro textMesh = gameObject.GetComponent<TextMeshPro>();

        textMesh.text = text;
        textMesh.fontSize = 4;
        textMesh.alignment = TextAlignmentOptions.Center;
    }
}
