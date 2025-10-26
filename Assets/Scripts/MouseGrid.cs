using UnityEngine;
using UnityEngine.InputSystem;

public class MouseGrid : MonoBehaviour
{
    [SerializeField] private bool isActivate;
    [SerializeField] private LayerMask layers;
    [SerializeField] private BuildingInfo info;
    [SerializeField] private Transform buildingsParent;

    [SerializeField] private Color previewColor;
    [SerializeField] private Color unablePlaceColor;
    [SerializeField] private Vector3 rotateOffset;

    private Transform previewObject;
    private CellInfo currentInfo = new CellInfo();
    private Vector2Int currentNums = new Vector2Int();

    Controls control;

    private void Awake()
    {
        control = new Controls();
        control.Enable();

        control.Main.Place.performed += context => Place();
        control.Main.Rotate.performed += context => Rotate();
        control.Main.NumPressed.performed += context => NumButtonPressed();
    }

    private void Update()
    {
        if (isActivate == false || info == null) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if(Physics.Raycast(ray, out hit, Mathf.Infinity, layers))
        {
            currentNums = GridSystem.instance.GetPositionCell(hit.point);

            if (GridSystem.instance.ExistCell(currentNums) == false) return;

            currentInfo = GridSystem.instance.GetInfoCell(currentNums);

            if (previewObject == null)
            {
                previewObject = Instantiate(info.prefab.transform, buildingsParent);
                previewObject.localScale = new Vector3(1.1f, 1.1f, 1.1f);
            }

            previewObject.position = currentInfo.position;

            previewObject.GetComponentInChildren<MeshRenderer>().material.color = currentInfo._Taked ? unablePlaceColor : previewColor;
        }
    }

    public void NumButtonPressed()
    {
        Debug.Log("pressed");

        var keyboard = Keyboard.current;

        if (keyboard == null) return;

        for (int i = 0; i <= 9; i++)
        {
            Key key = (Key)((int)Key.Digit1 + i);
            if (keyboard[key].wasPressedThisFrame)
            {
                ChangePreview(BuildingsList.instance.GetInfo(i));
                return;
            }
        }
    }

    public void ChangePreview(BuildingInfo info)
    {
        if(info == null || info == this.info) return;

        this.info = info;

        Destroy(previewObject.gameObject);
        previewObject = Instantiate(info.prefab.transform, buildingsParent);
        previewObject.localScale = new Vector3(1.1f, 1.1f, 1.1f);
    }

    private void Place()
    {
        if (isActivate == false || info == null) return;

        if (currentInfo._Taked == false && currentInfo.position != Vector3.zero)
        {
            Building spawnedBuilding = Instantiate(info.prefab, buildingsParent);

            spawnedBuilding.transform.position = currentInfo.position;
            spawnedBuilding.transform.rotation = previewObject.rotation;

            spawnedBuilding.SetBuildingInfo(info);
            spawnedBuilding.SetCellIndex(currentNums);
            spawnedBuilding.Init();

            GridSystem.instance.PlaceBuilding(info, spawnedBuilding, currentNums);
        }
    }

    private void Rotate()
    {
        if (isActivate == false || info == null) return;

        previewObject.rotation = Quaternion.Euler(previewObject.rotation.eulerAngles + rotateOffset);
    }
}
