using Unity.Cinemachine;
using UnityEngine;

public class MapTransition : MonoBehaviour
{
    [SerializeField] PolygonCollider2D targetMapBoundary;
    CinemachineCamera vcam;
    CinemachineConfiner2D confiner;
    [SerializeField] Direction direction;
    [SerializeField] Transform teleportTargetPosition;

    enum Direction { UP, DOWN, LEFT, RIGHT, TELEPORT }

    private void Awake()
    {
        vcam = FindFirstObjectByType<CinemachineCamera>();
        confiner = vcam.GetComponent<CinemachineConfiner2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // fade transition
            FadeTransition(collision.gameObject);

            MapController_Manual.Instance?.HighlightArea(targetMapBoundary.name);
            MapController_Dynamic.Instance?.UpdateCurrentArea(targetMapBoundary.name);
        }
    }

    async void FadeTransition(GameObject player)
    {
        SoundEffectManager.Play("Transition");
        PauseController.SetPause(true);

        await ScreenFader.Instance.FadeOut();

        confiner.BoundingShape2D = targetMapBoundary;
        UpdatePlayerPosition(player);

        await ScreenFader.Instance.FadeIn();

        PauseController.SetPause(false);

    }

    private void UpdatePlayerPosition(GameObject player)
    {
        if (direction == Direction.TELEPORT)
        {
            Vector3 originalPos = player.transform.position;
            player.transform.position = teleportTargetPosition.position;
            vcam.OnTargetObjectWarped(player.transform, teleportTargetPosition.position - originalPos);

            return;
        }

        Vector3 newPos = player.transform.position;

        switch (direction)
        {
            case Direction.UP:
                newPos.y += 2;
                break;
            case Direction.DOWN:
                newPos.y -= 2;
                break;
            case Direction.LEFT:
                newPos.x += 2;
                break;
            case Direction.RIGHT:
                newPos.x -= 2;
                break;
        }

        player.transform.position = newPos;
    }
}
