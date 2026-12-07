using Unity.VisualScripting;
using UnityEngine;

public class BuildingPreview : MonoBehaviour
{
    [SerializeField]
    InputController inputController;

    [SerializeField]
    Material previewMaterial;

    [SerializeField]
    Color canBuildColor = Color.green.WithAlpha(0.4f);
    [SerializeField]
    Color cannotBuildColor = Color.red.WithAlpha(0.4f);

    GameObject currentPreviewObject;
    BuildingData currentBuildingData;
    Renderer[] previewRenders;

    void Awake()
    {
        if(inputController  == null)
        {
            inputController = InputController.Instance;
        }
    }
    void Update()
    {
        // man könnte auch :InputController.Instance.SelectedBuilding == null
        // (oder du schaltest das Preview-GameObject über gameObject.SetActive(...) direkt an und aus – dann läuft Update() im deaktivierten Zustand gar nicht erst!).
        BuildingData selected = inputController.SelectedBuilding;

        if(selected == null)
        {
            ClearPreview();
            return;
        }

        if (selected != currentBuildingData)
        {
            CreatePreviewObject(selected);
        }

        UpdatePreviewPos();
    }

    void CreatePreviewObject(BuildingData buildingData)
    {
        ClearPreview();
        currentBuildingData = buildingData;

        GameObject previewContainer = new GameObject("PreviewContainer");
        previewContainer.SetActive(false);

        currentPreviewObject = Instantiate(buildingData.BuildingPrefab, previewContainer.transform);


        foreach (MonoBehaviour script in currentPreviewObject.GetComponentsInChildren<MonoBehaviour>(true))
        {
            Destroy(script);
        }
        foreach (Collider collider in currentPreviewObject.GetComponentsInChildren<Collider>(true))
        {
            Destroy(collider);
        }
        previewRenders = currentPreviewObject.GetComponentsInChildren<Renderer>(true);
        foreach (Renderer renderer in previewRenders)
        {
            renderer.material = previewMaterial;
        }

        currentPreviewObject.transform.SetParent(null);
        Destroy(previewContainer);
    }

    void UpdatePreviewColor(bool canBuild)
    {
        foreach (Renderer renderer in previewRenders)
        {
            renderer.material.color = canBuild ? canBuildColor : cannotBuildColor;
        }
    }

    void UpdatePreviewPos()
    {
        //if nothing is wrong then this part shoundnt be called :3 but better be save then sry
        if(currentPreviewObject == null)
        {
            return;
        }

        if(inputController.TryGetMouseWorldPosition(out Vector3 mouseWorldPos))
        {
            currentPreviewObject.transform.position = mouseWorldPos;
            bool canBuild = BuildingPlacementValidator.CanPlaceBuilding(currentBuildingData, mouseWorldPos);
            UpdatePreviewColor(canBuild);
        }

    }

    void ClearPreview()
    {
        if(currentPreviewObject != null)
        {
            Destroy(currentPreviewObject);
        }
        currentBuildingData = null;
        currentPreviewObject = null;
    }
}
