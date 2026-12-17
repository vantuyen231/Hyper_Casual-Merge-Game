using UnityEngine;

public class FruitManager : MonoBehaviour
{
    [Header("Elements")]
    [SerializeField] private GameObject fruitPrefabs;
    [SerializeField] private LineRenderer fruitSpawnLine;
    [SerializeField] private GameObject currentFruitSpawn;

    [Header("Setting")]
    [SerializeField] private float fruitYSpawnPos;
    [SerializeField] private float fruitYSpawnLine;

    [Header("Debug")]
    [SerializeField] private bool enableGizmos;

    private void Start()
    {
        this.HideLine();
    }

    private void Update()
    {
        this.ManagerPlayerInput();

    }

    private void ManagerPlayerInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            this.MouseDownCallBack();
        }
        else if (Input.GetMouseButton(0))
        {
            this.MouseDragCallBack();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            this.MouseUpCallBack();
        }

    }

    private void MouseDownCallBack()
    {
        Debug.Log("Buttom Down");
        this.DisplayLine();
        this.LineSpawnUpdate();
        this.SpawnFruit();
    }

    private void MouseDragCallBack()
    {
        Debug.Log("Buttom Do");
        this.LineSpawnUpdate();
        currentFruitSpawn.transform.position = this.GetSpawnPosition();

    }

    private void MouseUpCallBack()
    {
        Debug.Log("Buttom Up");
        this.HideLine();
        currentFruitSpawn.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
    }

    private void LineSpawnUpdate()
    {
        fruitSpawnLine.SetPosition(0, GetSpawnPosition());
        fruitSpawnLine.SetPosition(1, GetSpawnPosition() + Vector2.down * fruitYSpawnLine);
    }

    private void SpawnFruit()
    {
        Vector2 spawnPosition = this.GetSpawnPosition();
        currentFruitSpawn = Instantiate(fruitPrefabs, spawnPosition, Quaternion.identity);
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

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!enableGizmos) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(-5, fruitYSpawnPos, 0), new Vector3(5,fruitYSpawnPos,0));
    }
#endif
}
