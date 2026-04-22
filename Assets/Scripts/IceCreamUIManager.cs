using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IceCreamUIManager : MonoBehaviour
{
    public OrderManager orderManager;
    public RectTransform stackRoot;
    public GameObject ballUIPrefab;
    public float yOffset = 70f;

    private void Start()
    {
        GenerateUI();
    }

    public void GenerateUI()
    {
        foreach (Transform child in stackRoot)
        {
            Destroy(child.gameObject);
        }

        List<IceCreamColor> order = orderManager.order;

        Debug.Log("Generando UI con: " + order.Count + " bolas");

        for (int i = 0; i < order.Count; i++)
        {
            GameObject ball = Instantiate(ballUIPrefab, stackRoot, false);

            RectTransform rt = ball.GetComponent<RectTransform>();

            rt.anchorMin = new Vector2(0.5f, 0);
            rt.anchorMax = new Vector2(0.5f, 0);
            rt.pivot = new Vector2(0.5f, 0.5f);

            rt.anchoredPosition = new Vector2(0, i * yOffset);
            rt.sizeDelta = new Vector2(80, 80);
            rt.localScale = Vector3.one;

            Image img = ball.GetComponent<Image>();
            img.color = GetColor(order[i]);

            Debug.Log("Bola creada");
        }
    }
    private Color GetColor(IceCreamColor color)
    {
        switch (color)
        {

            case IceCreamColor.Green:
                return Color.green;

            case IceCreamColor.Blue:
                return Color.blue;

            case IceCreamColor.Yellow:
                return Color.yellow;

            //case IceCreamColor.Pink:
            //    return new Color.pink;

            default:
                return Color.white;
        }
    }
}