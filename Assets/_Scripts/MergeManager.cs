using System;
using System.Collections;
using UnityEngine;

public class MergeManager : MonoBehaviour
{
    [Header("Settings")]
    private Fruit lastFruit = null;

    [Header("Actions")]
    public static Action<Vector2, FruitType> onMergeProcess;

    void Start()
    {
        Fruit.onCollisionWithFruit += CollisionBetweenCallBack;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void CollisionBetweenCallBack(Fruit sender, Fruit otherFruit)
    {
        if(lastFruit != null) return;

        lastFruit = sender;

        this.ProcessMerge(sender, otherFruit);
        Debug.Log("Collision: " + sender.name);
    }

    private void ProcessMerge(Fruit sender, Fruit otherFruit)
    {
        Vector2 fruitSpawnPos = (sender.transform.position + otherFruit.transform.position) / 2;
        FruitType mergeFruitType = sender.GetFruitType() + 1;

        Destroy(sender.gameObject);
        Destroy(otherFruit.gameObject);

        onMergeProcess?.Invoke(fruitSpawnPos, mergeFruitType);

        StartCoroutine(ResetLastSenderCoroutine());
    }

    private IEnumerator ResetLastSenderCoroutine()
    {
        yield return new WaitForEndOfFrame();
        lastFruit = null;
    }
}
