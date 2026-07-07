using UnityEngine;

public class LevelController2 : MonoBehaviour
{
    public GameObject[] objects;
    public float speed = 5f;
    public bool paused = false;

    public Transform player;
    public SpriteRenderer[] triggers;

    private bool reversed = false;

    void Update()
    {
        if (paused) return;

        CheckTriggers();

        float moveAmount = speed * Time.deltaTime;
        Vector3 direction = reversed ? Vector3.right : Vector3.left;

        foreach (var obj in objects)
        {
            if (obj == null) continue;
            obj.transform.position += direction * moveAmount;
        }
    }

    void CheckTriggers()
    {
        if (reversed || player == null || triggers == null) return;

        Vector3 pos = player.position;

        foreach (var trigger in triggers)
        {
            if (trigger == null) continue;

            Bounds b = trigger.bounds;
            bool inside = pos.x >= b.min.x && pos.x <= b.max.x &&
                          pos.y >= b.min.y && pos.y <= b.max.y;

            if (inside)
            {
                reversed = true;
                return;
            }
        }
    }
}