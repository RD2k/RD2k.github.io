using UnityEngine;
using System.Collections.Generic;

public class ParallaxController : MonoBehaviour
{
    [System.Serializable]
    public class Layer
    {
        public GameObject sprite;
        public float speed = 1f;

        [HideInInspector] public List<Transform> copies = new List<Transform>();
        [HideInInspector] public float width;
    }

    public Layer[] layers = new Layer[7];

    public int copiesPerLayer = 3;
    public float globalSpeedMultiplier = 1f;
    public bool useScaledTime = true;
    public Camera cam;

    void Awake()
    {
        if (cam == null) cam = Camera.main;

        foreach (var layer in layers)
        {
            if (layer == null || layer.sprite == null) continue;

            SpriteRenderer sr = layer.sprite.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                Debug.LogWarning($"ParallaxController: '{layer.sprite.name}' has no SpriteRenderer.", layer.sprite);
                continue;
            }

            layer.width = sr.bounds.size.x;
            layer.copies.Add(layer.sprite.transform);

            Vector3 basePos = layer.sprite.transform.position;

            for (int i = 1; i < copiesPerLayer; i++)
            {
                GameObject clone = Instantiate(layer.sprite, layer.sprite.transform.parent);
                clone.transform.position = basePos + new Vector3(layer.width * i, 0f, 0f);
                layer.copies.Add(clone.transform);
            }
        }
    }

    void Update()
    {
        float dt = useScaledTime ? Time.deltaTime : Time.unscaledDeltaTime;
        float leftEdge = cam != null ? cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).x : 0f;

        foreach (var layer in layers)
        {
            if (layer == null || layer.copies.Count == 0) continue;

            float moveAmount = layer.speed * globalSpeedMultiplier * dt;

            foreach (var copy in layer.copies)
            {
                copy.position += Vector3.left * moveAmount;
            }

            foreach (var copy in layer.copies)
            {
                if (copy.position.x + layer.width * 0.5f < leftEdge)
                {
                    float maxX = float.MinValue;
                    foreach (var c in layer.copies) maxX = Mathf.Max(maxX, c.position.x);

                    Vector3 pos = copy.position;
                    pos.x = maxX + layer.width;
                    copy.position = pos;
                }
            }
        }
    }

    public void SetLayerSpeed(int index, float newSpeed)
    {
        if (index >= 0 && index < layers.Length && layers[index] != null)
        {
            layers[index].speed = newSpeed;
        }
    }

    public void SetGlobalSpeed(float newSpeed)
    {
        globalSpeedMultiplier = newSpeed;
    }
}