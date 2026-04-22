using UnityEngine;

public class ConeStack : MonoBehaviour
{
    public Transform stackRoot;
    public float yOffset = 0.5f;

    private int stackCount = 0;

    public Transform GetNextPoint()
    {
        GameObject point = new GameObject("StackPoint_" + stackCount);
        point.transform.SetParent(stackRoot);

        // 🔥 IMPORTANTE: posición LOCAL relativa al cono
        point.transform.localPosition = new Vector3(0, -stackCount * yOffset, 0);

        stackCount++;
        return point.transform;
    }
}