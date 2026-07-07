using UnityEngine;

public class LevelScroller : MonoBehaviour
{
    public GameObject[] objects;
    public float speed = 5f;
    public bool paused = false;

    void Update()
    {
        if (paused) return;

        float moveAmount = speed * Time.deltaTime;

        foreach (var obj in objects)
        {
            if (obj == null) continue;
            obj.transform.position += Vector3.left * moveAmount;
        }
    }
}