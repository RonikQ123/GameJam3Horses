using UnityEngine;
using UnityEngine.SceneManagement;

public class FallBelowCamera : MonoBehaviour
{
    public Transform player;
    public Camera mainCamera;
    public float bufferBelowTopReached = 10f;

    private float highestCameraY;

    void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        highestCameraY = mainCamera.transform.position.y;
    }

    void Update()
    {
        if (player == null) return;
        if (mainCamera == null) mainCamera = Camera.main;

        if (mainCamera.transform.position.y > highestCameraY)
            highestCameraY = mainCamera.transform.position.y;

        float deathY = (highestCameraY - mainCamera.orthographicSize) - bufferBelowTopReached;

        if (player.position.y < deathY)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}