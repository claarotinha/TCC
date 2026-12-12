using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class CutsceneManager : MonoBehaviour
{
    public float cutsceneDuration = 4f;   // duração em segundos

    private bool pulando;

    private void Start()
    {
        StartCoroutine(RunCutscene());
    }

    private void Update()
    {
        bool apertouEspaco = Input.GetKeyDown(KeyCode.Space) ||
            (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame);

        if (!pulando && apertouEspaco)
        {
            pulando = true;
            StartCoroutine(FinalizarCutscene());
        }
    }

    private IEnumerator RunCutscene()
    {
        // Aqui você pode adicionar sua lógica de cutscene (diálogos, animações)
        Debug.Log("Cutscene iniciada...");

        yield return new WaitForSeconds(cutsceneDuration);
        yield return FinalizarCutscene();
    }

    private IEnumerator FinalizarCutscene()
    {
        if (!pulando)
            pulando = true;

        // Se foi aberta diretamente no Unity, mantém a cena aberta.
        if (!DiaryWithCutscene.launchedFromDiary)
        {
            Debug.Log("Cutscene independente concluída. A cena permanece aberta.");
            yield break;
        }

        // Descarrega a cena da cutscene e espera concluir antes de retornar.
        AsyncOperation unload = SceneManager.UnloadSceneAsync(gameObject.scene);
        if (unload != null)
        {
            while (!unload.isDone)
                yield return null;
        }

        // Chama o retorno para a cena original.
        DiaryWithCutscene.ReturnToGame();
    }
}