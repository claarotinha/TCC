
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ContinueGameController : MonoBehaviour
{
    [SerializeField] private Button continueButton;
    [SerializeField] private Button loadSaveButton;
    [SerializeField] private GameObject gameProgressPrefab;

    private bool loading;
    private bool canContinue;

    private string SavePath => Path.Combine(
        Application.persistentDataPath,
        "currais-save.json"
    );

    private void Awake()
    {
        if (continueButton != null)
        {
            continueButton.gameObject.SetActive(true);
            continueButton.interactable = true;
            AtualizarCorVisual(true);
        }

        if (loadSaveButton != null)
        {
            loadSaveButton.gameObject.SetActive(true);
            loadSaveButton.interactable = false;
        }
    }

    private void AtualizarCorVisual(bool disponivel)
    {
        if (continueButton == null || continueButton.targetGraphic == null)
            return;

        continueButton.targetGraphic.color = disponivel
            ? Color.white
            : new Color(0.75f, 0.49f, 0.32f, 1f);
    }

    private void SetContinueAvailable(bool available)
    {
        canContinue = available;

        // BtnContinuar continua sempre disponível para abrir a confirmação
        // de exclusão, mesmo quando não existe save.
        if (continueButton != null)
        {
            continueButton.gameObject.SetActive(true);
            continueButton.interactable = true;
            AtualizarCorVisual(true);
        }

        // Somente o botão de carregar progresso depende da existência do save.
        if (loadSaveButton != null)
        {
            loadSaveButton.gameObject.SetActive(true);
            loadSaveButton.interactable = available && !loading;
        }
    }

    private void Start()
    {
        if (continueButton == null)
        {
            Debug.LogError(
                "ContinueGameController: configure a referência do botão de gerenciamento.",
                this
            );
        }

        if (loadSaveButton == null)
        {
            Debug.LogError(
                "ContinueGameController: configure a referência do botão VoltarProgresso.",
                this
            );
        }

        if (gameProgressPrefab == null ||
            gameProgressPrefab.GetComponent<GameProgress>() == null ||
            gameProgressPrefab.GetComponent<GameSaveSystem>() == null)
        {
            Debug.LogError(
                "ContinueGameController: prefab GameProgress não configurado. O painel de gerenciamento continuará funcionando, mas não será possível carregar o save.",
                this
            );
        }

        SetContinueAvailable(TryReadSave(out _, out _));

        // O botão Continuar agora abre o painel de gerenciamento
        // através do OnClick configurado no Inspector.
        // ContinueGame() continua disponível para ser chamado por outro botão.
    }

    [ContextMenu("Apagar Save do Currais")]
    public void ApagarSave()
    {
        string[] arquivos = {
            SavePath,
            SavePath + ".bak",
            SavePath + ".tmp"
        };

        bool apagouArquivo = false;

        foreach (string caminho in arquivos)
        {
            if (!File.Exists(caminho))
                continue;

            try
            {
                File.Delete(caminho);
                apagouArquivo = true;
            }
            catch (Exception exception)
            {
                Debug.LogError(
                    "Não foi possível apagar o save: " + exception.Message,
                    this
                );
                return;
            }
        }

        loading = false;
        SetContinueAvailable(false);

        Debug.Log(
            apagouArquivo
                ? "Save do Currais apagado. O botão Continuar permanece visível e desativado."
                : "Nenhum arquivo de save foi encontrado. O botão Continuar permanece desativado.",
            this
        );
    }

    public void ContinueGame()
    {
        if (loading || !canContinue) return;

        if (!TryReadSave(out GameSaveFile save, out string error))
        {
            Debug.LogError("Não foi possível continuar: " + error, this);
            SetContinueAvailable(false);
            return;
        }

        AudioManager.PlayMenuButton();
        StartCoroutine(LoadCheckpoint(save));
    }

    private bool TryReadSave(out GameSaveFile save, out string error)
    {
        save = null;
        error = "";

        if (!File.Exists(SavePath))
        {
            error = "não existe um arquivo salvo.";
            return false;
        }

        try
        {
            save = JsonUtility.FromJson<GameSaveFile>(
                File.ReadAllText(SavePath)
            );

            if (save == null ||
                (save.version != 1 && save.version != 2) ||
                save.progress == null ||
                !save.progress.CanSave)
            {
                error = "o arquivo não contém um checkpoint válido.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(save.checkpointScene) ||
                !Application.CanStreamedLevelBeLoaded(save.checkpointScene))
            {
                error = "a cena do checkpoint não está disponível na build.";
                return false;
            }

            if (save.hasPlayerPosition &&
                (!Finite(save.playerPosition.x) ||
                 !Finite(save.playerPosition.y) ||
                 !Finite(save.playerPosition.z)))
            {
                error = "a posição salva da personagem é inválida.";
                return false;
            }

            return InventorySaveCatalog.TryResolve(
                save,
                out _,
                out error
            );
        }
        catch (Exception exception)
        {
            error = exception.Message;
            return false;
        }
    }

    private IEnumerator LoadCheckpoint(GameSaveFile save)
    {
        if (!InventorySaveCatalog.TryResolve(
            save,
            out List<ItemData> restoredItems,
            out string error))
        {
            Debug.LogError(
                "Não foi possível restaurar o inventário: " + error,
                this
            );

            SetContinueAvailable(false);
            yield break;
        }

        loading = true;
        if (loadSaveButton != null)
            loadSaveButton.interactable = false;

        if (UniversalPauseManager.Instance != null)
            UniversalPauseManager.Instance.ResumeGame();

        Time.timeScale = 1f;

        if (InventoryTabController.Instance != null)
            InventoryTabController.Instance.Close();

        if (GameProgress.Instance != null)
        {
            Destroy(GameProgress.Instance.gameObject);
            yield return null;
        }

        GameObject progressObject = Instantiate(gameProgressPrefab);
        progressObject.name = "GameProgress";

        GameProgress restoredProgress =
            progressObject.GetComponent<GameProgress>();

        JsonUtility.FromJsonOverwrite(
            JsonUtility.ToJson(save.progress),
            restoredProgress.Data
        );

        restoredProgress.NormalizeData();

        if (save.version == 1)
        {
            GameProgressData data = restoredProgress.Data;

            if (data.chestOpened ||
                data.diaryCollected ||
                data.foundPhotos.Count > 0)
            {
                data.quartinhoUnlocked = true;
                data.motherWorkConversationCompleted = true;
                data.keyCollected = true;
            }

            Debug.Log(
                "Save antigo: inventário e posição não estavam registrados; usando o início do checkpoint.",
                this
            );
        }

        progressObject.GetComponent<GameSaveSystem>()
            .PrepareRestore(save, restoredItems);

        if (GameManager.Instance != null)
            GameManager.Instance.ChangeState(GameState.Gameplay);

        SceneManager.LoadScene(save.checkpointScene);
    }

    private static bool Finite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
