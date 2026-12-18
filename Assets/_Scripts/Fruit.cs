using UnityEngine;

public class Fruit:MonoBehaviour
{
    public void MoveFruit(Vector2 targetPosition)
    {
        transform.position = targetPosition;
    }

    public void SetPhysics(RigidbodyType2D typePhysic)
    {
        GetComponent<Rigidbody2D>().bodyType = typePhysic;
    }
}
