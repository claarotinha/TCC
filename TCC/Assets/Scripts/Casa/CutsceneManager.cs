using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class CutsceneManager : MonoBehaviour
{
    public float cutsceneDuration = 4f;   // duração em segundos

    private void Start()
    {
        StartCoroutine(RunCutscene());
    }

    private IEnumerator RunCutscene()
    {
        // Aqui você pode adicionar sua lógica de cutscene (diálogos, animações)
        Debug.Log("Cutscene iniciada...");

        yield return new WaitForSeconds(cutsceneDuration);

        // Se foi aberta diretamente no Unity, toca sem tentar retornar ao jogo.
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

        // Chama o retorno para a cena original
        DiaryWithCutscene.ReturnToGame();
    }
}