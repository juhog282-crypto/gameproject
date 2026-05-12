using JetBrains.Annotations;
using UnityEngine;

public class DraggableRank : MonoBehaviour
{
    public int ranklevle = 1;
    public float drageSpeed = 30f;

    public float snapBackSpeed = 20f;

    public bool isDragging = false;
    public Vector3 originalPositions;
    public GridCell currentCell;
    public Camera mainCamara;
    public Vector3 dragOffset;
    public SpriteRenderer spriteRenderer;

    public RankGameManger GameManger;


    



    private void Awake()
    {
        mainCamera =Camera.main;
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        GameManager = GetComponent<RankGameManager>();
    }
    void Start()
    {

    }

    void Update()
    {
        if (isDragging)
        {
            Vector3 targePosition = gameObject.transform.position() + dragOffset;
            transform.position = Vector3.Lerp(transform.position, targePosition, drageSpeed * Time.deltaTime);

        }
        else if (transform.position != originalPositions && currentCell != null)
        {
            transform.position = Vector3.Lerp(transform.position,orginalPosition,snapBackSpeed * Time.deltaTime);
        }
    }

    private void OnMouseDown()
    {
        StartDragging();

    }

    private void OnMouseUp()
    {
        if (isDragging) return;
        StopDragging();
    }

    void StartDragging()
    {
        isDragging = true;
        drage()ffest = transform.position - GetMouseWorldPosition();
        spriteRenderer.sortingOrder = 0;

    }
    void StopDragging()
    {
        isDragging = false;
        spriteRenderer.sortingOrder = 1;
        GridCell targetCell = GameManger.FindClosesteCell(transform.position);
        if (targetCell != null) 
        { 
            if(targetCell.currentRank == null)
            {
                MoveToCell(targetCell);
            }
            else if 

    }




    public void MoveToCell(GridCell targeyCell)
    {
        if (currentCell == null)
        {
            currentCell.currentRank = null;

         
        }

        currentCell = targetCell;
        targetCell.currentRank = this;

        orignalPosition = new Vector3(tragetCell.transfom.position.x, targetCell.transform.postion.y, 0);
        transform.position = originalPositions;


      public void MergeWithCell(GridCell targetCell)

    {
        if (targetCell.currentRank == null  || 
    }
    }
      

}
