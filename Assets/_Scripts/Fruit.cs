using System;
using UnityEngine;

public class Fruit:MonoBehaviour
{
    [SerializeField] private FruitType fruitType;
    public static Action<Fruit, Fruit> onCollisionWithFruit;
    public void MoveFruit(Vector2 targetPosition)
    {
        transform.position = targetPosition;
    }

    public void EnablePhysics()
    {
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.TryGetComponent<Fruit>(out Fruit fruit))
        {
            if (fruitType == fruit.fruitType)
            {
                onCollisionWithFruit.Invoke(this, fruit);
            }
        }

    }

    public FruitType GetFruitType()
    {
        return fruitType;
    }
}
