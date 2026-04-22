using System.Collections.Generic;
using UnityEngine;

public class OrderManager : MonoBehaviour
{
    public List<IceCreamColor> order = new List<IceCreamColor>();

    private int currentIndex = 0;

    public bool CheckColor(IceCreamColor color)
    {
        if (order[currentIndex] == color)
        {
            currentIndex++;

            if (currentIndex >= order.Count)
            {
                GameManager.Instance.CompleteLevel();
            }

            return true;
        }

        return false;
    }

    public IceCreamColor GetNextColor()
    {
        if (currentIndex < order.Count)
            return order[currentIndex];

        return order[order.Count - 1];
    }
}