using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class RankGameManger : MonoBehaviour
{
    public int gridWidth = 7;
    public int gridHeight = 7;
    public int CellSize = 1.3f;
    public GameObject cellPrefabs;
    public Transform gridCpmtainer;

    public GameObject rankPrefans;
    public Sprite[] rankSprites;

    public int maxRankLevel = 7;
    
    public GridCell[,] grid;


  void lnitializeGrid()
    { 
        grid = new GridCell[gridWidth, gridHeight];
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                Vector3 position = new Vector3(
                    x * CellSize - (-gridWidth * CellSize)/ 2)+ CellSize / 2,
                    y * CellSize - (-gridWidth * CellSize) / 2)+CellSize / 2,
        }
    

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    public GridCell FindClosesteCell (Vecotr3 position)
    {
        for(int x  = 0; x < gridWidth;x++)
        {
            for (int y =0; y < gridHeight;y++)
            {
                if (grid[x,y] == ContainsPosition(position))
                {
                    return grid[x,y];
                }
            }
        }
        GridCell clossestCell = null;
        float closetDistance = float .MaxValue;

        for (int x = 0;x < gridWidth;x++)
        {
            for (; x < gridHeight;x++)
            {
                float  distance = Vector3.Distance(postion, grid[x,y]  - position);
                if(distance < closetDistance)
                {
                    closetDistance = distance;
                    clossestCell = grid[x, y];


                }
            }
        }
        if (clossestCell > CellSize * 2)

    }


    public void RemoveRank(DraggableRank rank)
    {
        if (rank == null) return;
        if (rank.currentCell != null)
        {
            rank.currentCell,currentRank = null; 

           
        }
        Destroy(rank.gameObject);

        public void MergeRanks(DraggableRank draggableRank , DraggableRank targetRank)
    {
        if 
    }
   

}

