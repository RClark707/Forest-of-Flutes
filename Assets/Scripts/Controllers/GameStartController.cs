using System.Collections;
using UnityEngine;

public class GameStartController : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(StartGame());
    }

    private IEnumerator StartGame()
    {
        yield return new WaitForEndOfFrame();
        GameObject.FindWithTag("GameStart").TryGetComponent(out Cutscene cutscene);
        cutscene.Interact();
    }
}
