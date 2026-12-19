using UnityEngine;

public class FruitManager : MonoBehaviour
{
    [Header("Elements")]
    [SerializeField] private Fruit[] fruitPrefabs;
    [SerializeField] private Fruit[] fruitSpawns;
    [SerializeField] private Transform fruitSpawnHollder;
    [SerializeField] private LineRenderer fruitSpawnLine;
    [SerializeField] private Fruit currentFruitSpawn;
    [SerializeField] private bool canSpawnFruit;
    [SerializeField] private bool canControlling;

    [Header("Setting")]
    [SerializeField] private float fruitYSpawnPos;
    [SerializeField] private float fruitYSpawnLine;
    [SerializeField] private float spawnTimer;

    [Header("Debug")]
    [SerializeField] private bool enableGizmos;

    private void Awake()
    {
        MergeManager.onMergeProcess += MergeProcessedCallBack;
    }
    private void Start()
    {
        this.HideLine();
        canSpawnFruit = true;
    }

    private void Update()
    {
        if (canSpawnFruit)
        {
            this.ManagerPlayerInput();
        }

    }

    private void ManagerPlayerInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            this.MouseDownCallBack();
        }
        else if (Input.GetMouseButton(0))
        {
            if (canControlling)
                this.MouseDragCallBack();
            else
                this.MouseDownCallBack();
        }
        else if (Input.GetMouseButtonUp(0) && canControlling)
        {
            this.MouseUpCallBack();
        }

    }

    private void MouseDownCallBack()
    {
        this.DisplayLine();
        this.LineSpawnUpdate();
        this.SpawnFruit();
        canControlling = true;
    }

    private void MouseDragCallBack()
    {
        this.LineSpawnUpdate();
        currentFruitSpawn.MoveFruit(this.GetSpawnPosition());
    }

    private void MouseUpCallBack()
    {
        this.HideLine();
        currentFruitSpawn.EnablePhysics();
        canControlling = false;
        canSpawnFruit = false;
        this.CheckSpawn();
    }

    private void LineSpawnUpdate()
    {
        fruitSpawnLine.SetPosition(0, GetSpawnPosition());
        fruitSpawnLine.SetPosition(1, GetSpawnPosition() + Vector2.down * fruitYSpawnLine);
    }

    private void SpawnFruit()
    {
        Vector2 spawnPosition = this.GetSpawnPosition();
        int indexFruitSpawn = Random.Range(0, fruitSpawns.Length);
        currentFruitSpawn = Instantiate(fruitSpawns[indexFruitSpawn], spawnPosition, Quaternion.identity, fruitSpawnHollder);
        currentFruitSpawn.name = "Fruit_" + Random.Range(0, 1000);

    }

    private Vector2 GetClickedWorldPosition()
    {
        return Camera.main.ScreenToWorldPoint(Input.mousePosition);
    }

    private Vector2 GetSpawnPosition()
    {
        Vector2 worldClickedPosition = this.GetClickedWorldPosition();
        worldClickedPosition.y = fruitYSpawnPos;
        return worldClickedPosition;

    }

    private void HideLine()
    {
        fruitSpawnLine.enabled = false;
    }

    private void DisplayLine()
    {
        fruitSpawnLine.enabled = true;
    }

    private void CheckSpawn()
    {
        Invoke(nameof(StopControlTimer), spawnTimer);
    }

    private void StopControlTimer()
    {
        canSpawnFruit = true;
    }

    private void MergeProcessedCallBack(Vector2 mergePosition, FruitType typeMergeSpawn)
    {
        for (int i = 0; i < fruitPrefabs.Length; i++)
        {
            if (fruitPrefabs[i].GetFruitType() == typeMergeSpawn)
            {
                this.SpawnFruitMerge(fruitPrefabs[i], mergePosition);
                break;
            }
        }
    }

    private void SpawnFruitMerge(Fruit fruitMerge, Vector2 position)
    {
        Fruit fruitInstantiate = Instantiate(fruitMerge, position, Quaternion.identity, fruitSpawnHollder);
        fruitInstantiate.EnablePhysics();
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!enableGizmos) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(-5, fruitYSpawnPos, 0), new Vector3(5,fruitYSpawnPos,0));
    }
#endif
}
