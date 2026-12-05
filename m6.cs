using UnityEngine;

public class m6 : MonoBehaviour
{
    public GameObject[] markers;

    void Start()
    {
        if (markers == null || markers.Length == 0)
        {
            Debug.LogWarning("Массив markers пуст — нечего подсвечивать");
            return;
        }

        foreach (GameObject obj in markers)
        {
            if (obj == null) continue;
            Highlight(obj);
        }


        Highlight(markers[0], Color.yellow);
    }

    void Highlight(GameObject obj)
    {
        Highlight(obj, Color.green);
    }

    void Highlight(GameObject obj, Color color)
    {
        if (obj == null) return;

        Renderer rend = obj.GetComponent<Renderer>();
        if (rend != null)
            rend.material.color = color;
    }
}