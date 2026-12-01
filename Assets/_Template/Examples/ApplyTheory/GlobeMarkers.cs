using UnityEngine;

public class GlobeMarkers : MonoBehaviour
{
    [SerializeField] private GlobeCountryPicker picker;
    [SerializeField] private GameObject markerPrefab;   // optional, sonst kleine Kugel
    [SerializeField] private float markerSize = 0.04f;
    [SerializeField] private Color markerColor = new Color(1f, 0.3f, 0.2f);

    void Start()
    {
        foreach (var c in picker.Countries)
            CreateMarker(c);
    }

    void CreateMarker(CountryHotspot c)
    {
        if (!TryGetLocalPoint(c.uvCenter, out Vector3 local))
        {
            Debug.LogWarning("Kein Punkt für UV gefunden: " + c.name);
            return;
        }

        GameObject m = markerPrefab != null
            ? Instantiate(markerPrefab)
            : GameObject.CreatePrimitive(PrimitiveType.Sphere);

        m.name = "Marker_" + c.name;
        m.transform.SetParent(transform, false);
        m.transform.localPosition = local;
        m.transform.localScale = Vector3.one * markerSize;

        var col = m.GetComponent<Collider>();
        if (col != null) Destroy(col);

        var rend = m.GetComponent<Renderer>();
        if (rend != null && markerPrefab == null) rend.material.color = markerColor;
    }

    // Sucht im Mesh das Dreieck, in dem der UV-Punkt liegt, und rechnet ihn in 3D um
    bool TryGetLocalPoint(Vector2 uv, out Vector3 result)
    {
        var mesh = GetComponent<MeshFilter>().sharedMesh;
        var verts = mesh.vertices;
        var uvs = mesh.uv;
        var tris = mesh.triangles;

        for (int i = 0; i < tris.Length; i += 3)
        {
            int a = tris[i], b = tris[i + 1], c = tris[i + 2];
            Vector2 v0 = uvs[b] - uvs[a];
            Vector2 v1 = uvs[c] - uvs[a];
            Vector2 v2 = uv - uvs[a];

            float d = v0.x * v1.y - v1.x * v0.y;
            if (Mathf.Abs(d) < 1e-8f) continue;

            float w1 = (v2.x * v1.y - v1.x * v2.y) / d;
            float w2 = (v0.x * v2.y - v2.x * v0.y) / d;
            float w0 = 1f - w1 - w2;

            if (w0 >= 0f && w1 >= 0f && w2 >= 0f)
            {
                Vector3 p = w0 * verts[a] + w1 * verts[b] + w2 * verts[c];
                result = p.normalized * 0.5f; // auf die Kugeloberfläche setzen
                return true;
            }
        }

        result = Vector3.zero;
        return false;
    }
}