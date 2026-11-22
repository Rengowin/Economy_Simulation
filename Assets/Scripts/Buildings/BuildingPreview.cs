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

    //why ich den hinzugefügt habe (gedanlich das nicht jedesmal nach gefragt werden muss wenn nichts selecet ist (der inputcontroller könnte das setzen zumindest ist das greade der gedanke), aber vlt auch "falscher gedanke" xD
    bool showPreview = false;
    public bool ShowPreviewBool { set => showPreview = value; }

    void Awake()
    {
        if(inputController  != null)
        {
            inputController = InputController.Instance;
        }
    }
    void Update()
    {
        // man könnte auch :InputController.Instance.SelectedBuilding == null
        // (oder du schaltest das Preview-GameObject über gameObject.SetActive(...) direkt an und aus – dann läuft Update() im deaktivierten Zustand gar nicht erst!).
        if (showPreview) {
            if (inputController.SelectedBuilding != null && inputController.TryGetMouseWorldPosition(out Vector3 mouseWorldPosition))
            {
                ShowPreview(inputController.SelectedBuilding, mouseWorldPosition);
            }
        }
    }


    public void ShowPreview(BuildingData buildingData, Vector3 position)
    {
        
    }
}
