using UnityEngine;
using UnityEngine.InputSystem;

public class CutsceneTester : MonoBehaviour
{
    [SerializeField] private CutsceneBase cutscene;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.f8Key.wasPressedThisFrame)
        {
            if (CutsceneManager.Instance == null)
            {
                Debug.LogError("No CutsceneManager found!");
                return;
            }

            Debug.Log("Attempting to start cutscene");

            CutsceneManager.Instance.PlayCutscene(cutscene);
        }
    }
}