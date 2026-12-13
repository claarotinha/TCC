using System.IO;
using UnityEditor;
using UnityEngine;

public static class CurraisSaveTools
{
    [MenuItem("Currais/Apagar Save")]
    private static void ApagarSave()
    {
        string savePath = Path.Combine(Application.persistentDataPath, "currais-save.json");
        string[] arquivos = { savePath, savePath + ".bak", savePath + ".tmp" };

        if (!EditorUtility.DisplayDialog(
                "Apagar Save do Currais",
                "Isso apagará o progresso salvo neste computador. Deseja continuar?",
                "Apagar Save",
                "Cancelar"))
            return;

        int apagados = 0;

        foreach (string caminho in arquivos)
        {
            if (!File.Exists(caminho))
                continue;

            try
            {
                File.Delete(caminho);
                apagados++;
            }
            catch (System.IOException exception)
            {
                EditorUtility.DisplayDialog(
                    "Erro ao apagar save",
                    "Não foi possível apagar o arquivo:\n" + caminho + "\n\n" + exception.Message,
                    "OK");
                return;
            }
        }

        EditorUtility.DisplayDialog(
            "Currais",
            apagados > 0
                ? "Save apagado com sucesso. Ao iniciar o jogo, Continuar ficará desativado."
                : "Nenhum arquivo de save foi encontrado.",
            "OK");
        Debug.Log("Currais: operação de apagar save concluída. Arquivos removidos: " + apagados);
    }
}
