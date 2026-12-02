using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;

<<<<<<< HEAD
public class UnitDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
=======
public class UnitDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
>>>>>>> parent of 9e7bc3e (update  new edition)
{
    [SerializeField]
    private Image unitImage;

    [SerializeField]
    private LandUnit landUnit;
    public LandUnit LandUnit { get { return landUnit; } set { landUnit = value; } }

    [SerializeField]
    private Transform iconParent;
    public Transform IconParent { get { return iconParent; } set { iconParent = value; } }

    [SerializeField]
    private TerrainSlot terrainSlot;

<<<<<<< HEAD
    [SerializeField]
    private Image statusIcon;

    [SerializeField]
    private UIManager uiMgr;

    void Awake()
    {
        uiMgr = UIManager.instance;
=======
    private CanvasGroup canvasGroup;

    void Awake()
    {
        //lets the dragged icon ignore raycasts, so the slot under the mouse receives the drop
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
>>>>>>> parent of 9e7bc3e (update  new edition)
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
<<<<<<< HEAD
        
=======

>>>>>>> parent of 9e7bc3e (update  new edition)
    }

    // Update is called once per frame
    void Update()
    {
<<<<<<< HEAD
        
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (landUnit.UnitStatus == UnitStatus.None || landUnit.UnitStatus == UnitStatus.ToBoard
    || landUnit.UnitStatus == UnitStatus.Hidden)
        {
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                uiMgr.CurLandUnit = landUnit;
                uiMgr.CurUnitIcon = this;
                uiMgr.ToggleOrderPanel(true);
            }
        }
=======

>>>>>>> parent of 9e7bc3e (update  new edition)
    }

    public void UnitInit(LandUnit landUnit)
    {
        unitImage.sprite = landUnit.UnitSprite.sprite;
        this.landUnit = landUnit;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
<<<<<<< HEAD
        if (uiMgr.InEurope)
            return;

=======
>>>>>>> parent of 9e7bc3e (update  new edition)
        iconParent = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        unitImage.raycastTarget = false;
<<<<<<< HEAD
=======
        canvasGroup.blocksRaycasts = false;
>>>>>>> parent of 9e7bc3e (update  new edition)
    }

    public void OnDrag(PointerEventData eventData)
    {
<<<<<<< HEAD
        if (uiMgr.InEurope)
            return;

=======
>>>>>>> parent of 9e7bc3e (update  new edition)
        transform.position = Mouse.current.position.value;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
<<<<<<< HEAD
        if (uiMgr.InEurope)
            return;

        transform.SetParent(iconParent);
        unitImage.raycastTarget = true;
=======
        transform.SetParent(iconParent);
        unitImage.raycastTarget = true;
        canvasGroup.blocksRaycasts = true;
>>>>>>> parent of 9e7bc3e (update  new edition)
    }

    public void QuitOldTerrainSlot()
    {
        if (terrainSlot != null)
        {
            terrainSlot.Hex.Labor = null;
<<<<<<< HEAD
            terrainSlot.ReduceTownYield();
            terrainSlot.RemoveYieldIcons();
            terrainSlot.Hex.YieldID = -1;//no yield
=======
>>>>>>> parent of 9e7bc3e (update  new edition)
            terrainSlot = null;
        }
    }

    public void WorkAtNewTerrainSlot(TerrainSlot terrainSlot)
    {
        this.terrainSlot = terrainSlot;
    }
<<<<<<< HEAD

    public void CheckStatusIcon()
    {
        if (statusIcon == null)
            return;

        switch (landUnit.UnitStatus)
        {
            case UnitStatus.ToBoard:
                statusIcon.gameObject.SetActive(true);
                statusIcon.sprite = landUnit.StatusSpritesList[2];
                break;
            default:
                statusIcon.gameObject.SetActive(false);
                break;
        }
    }
}
=======
}
>>>>>>> parent of 9e7bc3e (update  new edition)
