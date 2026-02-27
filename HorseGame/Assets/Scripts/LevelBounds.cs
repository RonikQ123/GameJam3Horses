using UnityEngine;

public class LevelBounds : MonoBehaviour
{
    public Transform leftBoundary;
    public Transform rightBoundary;

    public float LeftX => leftBoundary.position.x;
    public float RightX => rightBoundary.position.x;
}