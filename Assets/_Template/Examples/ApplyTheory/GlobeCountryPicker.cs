using UnityEngine;

[System.Serializable]
public class CountryHotspot
{
    public string name;
    public Vector2 uvCenter = new Vector2(0.5f, 0.5f); 
    public Vector2 uvSize = new Vector2(0.05f, 0.05f); 
    public Texture2D[] photos;
}

public class GlobeCountryPicker : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private VRPhotoBrowser photoBrowser;
    [SerializeField] private CountryHotspot[] countries;

    public CountryHotspot[] Countries => countries;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (UnityEngine.EventSystems.EventSystem.current != null &&
                UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                return; 

            HandleRay(cam.ScreenPointToRay(Input.mousePosition));
        }
    }


    public void HandleRay(Ray ray)
    {
        if (!Physics.Raycast(ray, out RaycastHit hit)) return;
        if (hit.collider.gameObject != gameObject) return;

        Vector2 uv = hit.textureCoord;
        Debug.Log($"Klick UV: {uv.x:F3}, {uv.y:F3}");

        foreach (var c in countries)
        {
            if (Mathf.Abs(uv.x - c.uvCenter.x) <= c.uvSize.x / 2f &&
                Mathf.Abs(uv.y - c.uvCenter.y) <= c.uvSize.y / 2f)
            {
                Debug.Log("Land: " + c.name);
                photoBrowser.ShowPhotos(c.photos);
                return;
            }
        }
    }
}