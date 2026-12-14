using System;
using System.Collections.Generic;

[Serializable]
public class GameProgressData
{
    public List<string> chapterCardsSeen = new List<string>();
    public bool tutorialCompleted;
    public bool motherWorkConversationCompleted;
    public bool quartinhoUnlocked;
    public bool keyCollected;
    public bool chestOpened;
    public bool diaryCollected;
    public bool motherNightConversationCompleted;
    public bool firstDiaryPageRead;
    public bool nightCompleted;

    // Progresso da refeição na casa antiga.
    public bool secaMealCompleted;

    // 0: nenhuma escolha.
    // 1: comeu tudo.
    // 2: dividiu com Baleia.
    // 3: dividiu com a irmã.
    public int secaFoodChoice;

    // Registrado somente ao sair da Seca, depois da despedida.
    // Permite testar este capítulo diretamente sem marcar o tutorial como concluído.
    public bool secaDepartureCompleted;

    // Evita repetir a conversa inicial ao continuar a viagem.
    public bool estradaOpeningCompleted;
    public bool estradaElasticoEntregue;
    // 0: nenhuma; 1: Corpo-seco; 2: Comadre Fulozinha; 3: Mae-D'Agua.
    public int estradaHistoriaEscolhida;
    // 0: nao escolheu; 1: porta; 2: janela.
    public int estradaEntradaAbrigo;
    public bool estradaMariquinhaFerida;
    public bool estradaAbrigoConcluido;
    public int estradaParadasConcluidas;
    // 0: percurso original; 1: ampliado; 2: intervalos de dez segundos.
    public int estradaVersaoPercurso;
    public bool estradaTerceiraAguaIniciada;
    public bool estradaDialogoBarrigudaConcluido;
    public bool estradaBarrigudaConcluida;
    public bool estradaPlantaMedicinalColetada;
    public bool estradaCurativoPreparado;
    public bool estradaCurativoAplicado;
    public bool estradaEncontroVisitado;
    public bool estradaConversouComRetirantes;
    public bool estradaEncontroConcluido;
    // Bits 0, 1 e 2: perguntas respondidas; nenhuma e obrigatoria.
    public int estradaPerguntasAntonio;
    public bool estradaJuazeiroIniciado;
    public bool estradaPlacaJuazeiroLida;
    public bool estradaLetrasJuazeiroConcluidas;
    public bool estradaJuazeiroConcluido;
    public bool estradaAcampamentoIniciado;
    public bool estradaIntroAcampamentoConcluida;
    // Bits 0, 1 e 2: galhos secos, folhas secas e alecrim coletados.
    public int estradaMateriaisAcampamento;
    public bool estradaFogueiraPreparada;
    public bool estradaPedidoAlecrimConcluido;
    public bool estradaRefeicaoPreparada;
    public bool estradaConversaFogueiraConcluida;
    // Primeira: 0 nenhuma, 1 silencio, 2 responder.
    public int estradaPrimeiraEscolhaNoturna;
    // Segunda: 0 nenhuma, 1 promessa, 2 tranquilizar, 3 silencio.
    public int estradaSegundaEscolhaNoturna;
    public bool estradaConversaIrmasConcluida;
    public bool estradaConversaPaisConcluida;
    public bool estradaAcampamentoConcluido;
    public bool estradaFortalezaIniciada;
    public bool estradaDialogoFortalezaConcluido;
    public bool estradaAbordagemIniciada;
    public bool ato1Concluido;

    // Ato 2, entrada: 0 separação, 1 laço, 2 revista, 3 abrigo, 4 setor livre.
    public int curraisEtapaEntrada;
    public bool curraisSeparacaoFundoPreto;
    public int curraisVersaoCenario;
    public bool curraisPaiFerido;
    // Chegada alternativa: independentes dos estados do roteiro anterior.
    public bool curraisRevistaApresentada;
    public bool curraisDiarioRecuperado;
    public bool curraisDiarioRecusado;
    public List<string> curraisConversasEntradaVistas = new List<string>();
    public bool curraisAbrigoApresentado;
    public bool curraisLuziaApresentada;
    public bool curraisPanoAbrigoRecolhido;
    public bool curraisPaiAcomodado; // Compatibilidade: a família já fez a primeira parada.
    public bool curraisFamiliaParou;
    public bool curraisParadaRegistrada;
    public float curraisParadaPaiX, curraisParadaMaeX, curraisParadaBaleiaX;
    public int curraisPerguntasAbrigo;
    public bool curraisLacoRecolhido;
    public bool curraisLacoNaPanela;
    public bool curraisPertencesRetidos;
    public List<string> curraisItensRetidos = new List<string>();

    // Ato 2, etapa 2: escolhas independentes, preservadas para as etapas seguintes.
    public bool curraisDistribuicaoIniciada;
    public bool curraisAguaOrientada;
    public bool curraisTarefaPanosIniciada;
    public int curraisPerguntasTarefaPanos;
    public bool curraisLotePanosRecolhido;
    public bool curraisLotePanosEntregue;
    public bool curraisCabacaDevolvida;
    public bool curraisAguaRecebida;
    // 0 sem escolha, 1 mãe, 2 Luzia. Não determina um final.
    public int curraisEscolhaAgua;
    public bool curraisMeninoVisitado;
    public int curraisPerguntasMenino;
    public bool curraisRegistroConcluido;
    public bool curraisPanelaConcluida;
    // 0 sem escolha, 1 laço, 2 canhoto.
    public int curraisEscolhaPertence;
    public bool curraisLacoGuardado;
    public bool curraisDestinoConfirmado;
    public bool curraisIdentidadeConfirmada;

    // Etapa 3: 0 Raimundo, 1 lavagem, 2 apoiar pano, 3 corredor, 4 pátio, 5 atendimento, 6 concluída.
    public int curraisEtapaBusca;
    // Lavagem: bit 1 = panos de uso; bit 2 = peças do atendimento.
    public int curraisPanosSeparados;
    public bool curraisTiraPanoRecolhida;
    public bool curraisPassagemVigiadaConcluida;
    public bool curraisTrabalhoPatioIniciado;
    public bool curraisAguaPatioPreparada;
    public bool curraisPanosPatioEntregues;
    public int curraisItensAtendimentoBento;
    public bool curraisBentoMorto;
    public bool curraisPanoSepultamentoEntregue;
    public bool curraisCabacaSocorroRecolhida;
    public bool curraisSepultamentoConcluido;
    // 0: save anterior/sem decisão; 1: acompanhou; 2: recusou o funeral.
    public int curraisEscolhaFuneral;
    public bool curraisAjudouAtendimentoQuarto;
    public bool curraisQuartoAberto;
    public bool curraisCabacaEmprestadaQuarto;
    public int curraisPerguntasFamilia;
    public bool curraisBaldeSolicitado;
    public bool curraisBaldeRecolhido;
    public bool curraisBaldeApoiado;
    public int curraisAssuntosEncerramento;
    public bool curraisRaimundoConhecido;
    public int curraisPerguntasRaimundo;

    // Etapa 4: 0 posto, 1 quarto, 2 notícias aos pais, 3 preparar noite, 4 noite concluída.
    public int curraisEtapaPosto;
    // 0 sem decisão, 1 ajudar Raimundo, 2 copiar o registro.
    public int curraisEscolhaPosto;
    public bool curraisRefeicaoRelembrada;
    // 0 sem decisão, 1 contar a última fala, 2 pedir companhia.
    public int curraisEscolhaNoite;

    // Etapa 5: 0 amanhecer, 1 consulta, 2 pedido de saída, 3 retorno, 4 concluída.
    public int curraisEtapaConsulta;
    // 0 sem decisão, 1 confirmar destino, 2 confirmar acompanhante.
    // Permutação das três folhas do registro; 0 começa embaralhada.
    public int curraisOrdemFolhasRegistro;
    public int curraisEscolhaConsulta;
    public bool curraisConsultaApresentada;
    public bool curraisLacoRemendado;

    // Etapa 6: número de passagens de tempo já lidas (0..3), sem alterar pistas ou final.
    public bool curraisMemoriaIniciada;
    public int curraisPaginaMemoria;
    public bool ato2Concluido;
    public bool finalAvaliado;
    public int pontosFinal;
    public bool finalComCarta;

    // Cada decisão narrativa é contada uma única vez.
    // As pistas de destino e identidade são requisitos separados, não pontos.
    public void AvaliarFinal()
    {
        int pontosSeca =
            secaFoodChoice == 1 ? -1 : // Comeu sozinha.
            secaFoodChoice == 3 ? 1 : 0; // Dividiu com a irmã; Baleia vale zero.

        // A primeira escolha silenciosa encerra a conversa como se Zefinha fingisse dormir.
        int pontosFogueiraInicial = estradaPrimeiraEscolhaNoturna == 1 ? -3 : 0;

        // A segunda escolha acontece depois da pergunta sobre a promessa.
        int pontosFogueiraResposta =
            estradaSegundaEscolhaNoturna == 1 ? 2 : // Eu prometo.
            estradaSegundaEscolhaNoturna == 2 ? 1 : // Vai dar tudo certo.
            estradaSegundaEscolhaNoturna == 3 ? -1 : 0; // Ficar em silêncio.

        // Conversar com a mulher ou com Antônio vale +1 no total, sem acumular.
        // Atravessar o encontro sem conversar vale -1.
        int pontosGrupoEstrada = 0;
        if (estradaEncontroConcluido)
            pontosGrupoEstrada =
                (estradaConversouComRetirantes || estradaPerguntasAntonio != 0) ? 1 : -1;

        int pontosCurrais =
            (curraisEscolhaPosto == 1 ? 1 : 0) + // Ajudar Raimundo no posto.
            (curraisAjudouAtendimentoQuarto ? 1 : 0) + // Emprestar a cabaça.
            (curraisEscolhaFuneral == 1 ? 1 : curraisEscolhaFuneral == 2 ? -1 : 0);

        pontosFinal = pontosSeca + pontosFogueiraInicial +
            pontosFogueiraResposta + pontosGrupoEstrada + pontosCurrais;

        // O final com carta exige as duas pistas e pelo menos quatro pontos de escolhas.
        finalComCarta = curraisDestinoConfirmado && curraisIdentidadeConfirmada && pontosFinal >= 4;
        finalAvaliado = true;
    }

    // Epilogo: 0 despertar, 1 pesquisa na cozinha, 2 pesquisa concluida.
    public int epilogoEtapa;
    public bool epilogoConcluido;
    // 0 não concluído, 1 a carta que chegou tarde, 2 sem notícias.
    public int epilogoFinalVisto;

    public bool CanSave => tutorialCompleted ||
        (secaDepartureCompleted && secaMealCompleted &&
         secaFoodChoice >= 1 && secaFoodChoice <= 3);

    public List<string> collectedObjects = new List<string>();
    public List<string> usedTargets = new List<string>();

    public List<int> foundPhotos = new List<int>();
    public List<int> readPhotos = new List<int>();

    public List<string> unlockedDiaryPages = new List<string>();
}





