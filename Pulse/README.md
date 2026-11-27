# Pulse

Indicadores compactos de temperatura da CPU/GPU e uso de RAM, integrados na barra de tarefas do Windows. Fundo transparente, painel ao clicar e inicio automatico com acesso aos sensores.

## Instalar

1. No repositorio AndreyFelippi/pulse-monitor, baixe `Pulse.zip` usando **Download raw file**, extraia o conteudo e coloque a pasta `Pulse` em um local definitivo, por exemplo `C:\Apps\Pulse`. Mantenha todos os arquivos juntos.
2. Execute `Instalar-Pulse.cmd` e aceite a confirmacao de administrador do Windows.
3. Aguarde. O instalador baixa e verifica o driver oficial PawnIO se ele estiver ausente, configura o inicio automatico para o usuario atual e abre o Pulse.

Nao precisa reinstalar ferramentas de desenvolvimento nem recompilar o app. O executavel e as bibliotecas ja estao incluidos. A primeira configuracao do driver precisa de internet.

O instalador calcula os caminhos e o usuario automaticamente; nao depende da pasta onde o app foi criado originalmente. Se mover a pasta depois, feche o Pulse e execute `Instalar-Pulse.cmd` novamente no novo local.

## Controles

- Clique em qualquer ponto dos indicadores para abrir ou fechar o painel.
- Clique fora do painel, no X ou pressione Esc para fechar.
- Arraste os indicadores na horizontal para ajustar a posicao.
- Botao direito ou Configuracoes no painel: escolher CPU/GPU em temperatura ou uso, RAM em porcentagem ou GB e ocultar indicadores individualmente. Pelo menos um indicador permanece visivel. A opcao de temperatura da GPU mostra uso em porcentagem automaticamente se o driver deixar de informar temperatura, e volta a temperatura assim que o sensor reaparece.
- **Mostrar tambem nos outros monitores** ativa os indicadores nas barras secundarias. O Windows precisa estar exibindo a barra de tarefas nesses monitores. Todas as barras usam a mesma leitura de sensores a cada 2 segundos. O painel abre junto a barra em que voce clicar. Ao desconectar um monitor, seu indicador e removido.
- Botao direito: tambem permite pausar leituras, restaurar posicao e sair.
- O inicio automatico e a tarefa `\Pulse\Monitor da barra` no Agendador de Tarefas. Desabilite-a para parar de iniciar junto com o Windows.

## Requisitos e compatibilidade

Windows x64 com .NET Framework 4.7.2 ou superior. Testado no Windows 11 com Ryzen 7 5700X3D e RX 9060 XT, com barras em dois monitores. Os sensores e temperaturas disponiveis dependem do hardware e das permissoes. A integracao com as barras do Windows pode precisar de ajustes em futuras versoes do sistema.

Se o BatteryHub estiver aberto, o Pulse se posiciona a esquerda dele. O BatteryHub e um programa separado e nao esta incluido neste pacote.

## Codigo-fonte e compilacao

- `source/Pulse.cs`: codigo do app.
- `source/app.manifest`: manifesto do Windows.
- `source/build.ps1`: compila pelo compilador do .NET Framework ja presente no Windows, usando as DLLs incluidas. Feche o Pulse antes de recompilar.
- `Instalar-Pulse.ps1`: restauracao do driver e cadastro do inicio automatico.

O app nao usa navegador embutido. Atualiza os sensores a cada 2 segundos, sem telemetria ou historico acumulado.

Se uma atualizacao de driver deixar o sensor de uso `GPU Core` indisponivel, o Pulse usa a maior leitura valida dos motores D3D do Windows (3D, computacao, copia ou video), sem soma-los. Esse criterio segue a [representacao geral do Gerenciador de Tarefas](https://devblogs.microsoft.com/directx/gpus-in-the-task-manager/). Um zero informado continua sendo zero; sensores ausentes continuam indisponiveis. Temperatura, potencia e ventoinha dependem da biblioteca de sensores e do driver e podem continuar ausentes mesmo quando o uso D3D esta disponivel.

## Alertas discretos e jogos

O Pulse continua lendo os sensores durante os jogos. Ao dar Alt+Tab voce pode consultar os indicadores e o painel normalmente. Nao encerra nem pausa automaticamente em tela cheia.

Os valores ficam na cor normal e mudam para amarelo ou vermelho discretos ao atingir os limites. Padroes preventivos para Ryzen 7 5700X3D e RX 9060 XT: CPU/GPU (nucleo) amarelo em 80 C e vermelho em 85 C; RAM amarelo em 90% e vermelho em 95%. O hotspot da GPU continua com limite vermelho separado de 100 C. Nas configuracoes, o limite amarelo de CPU/GPU/RAM fica 5 graus/pontos antes do vermelho escolhido. Para evitar oscilacoes, a cor so retorna ao nivel anterior abaixo do limite menos 2 graus/pontos. A temperatura continua sendo monitorada mesmo ao mostrar uso na barra. Sensores indisponiveis mostram um traco.

Esses numeros sao avisos configuraveis, nao limites universais de seguranca. A AMD especifica Tjmax de 90 C para o [5700X3D](https://www.amd.com/en/support/downloads/drivers.html/processors/ryzen/ryzen-5000-series/amd-ryzen-7-5700x3d.html). Nao encontramos um Tjmax publicado na [pagina da RX 9060 XT Challenger](https://www.asrock.com/Graphics-Card/AMD/Radeon%20RX%209060%20XT%20Challenger%2016GB%20OC/index.asp); os limites de GPU/hotspot acima sao escolhas preventivas do Pulse, sem tratar hotspot e nucleo como a mesma temperatura. Referencias consultadas em 24/11/2026.

O painel exibe temperaturas e uso de CPU/GPU, RAM usada/total, VRAM usada/total, hotspot, potencia e rotacao da ventoinha quando disponiveis. Memorias sao mostradas em GiB (rotuladas GB).

## Atualizar preservando suas preferencias

1. Baixe o `Pulse.zip` da nova versao no repositorio.
2. No painel, clique em **Instalar atualizacao...** e escolha esse ZIP. Tambem pode executar `Atualizar-Pulse.cmd` na pasta instalada.
3. Confirme a versao. O atualizador verifica o pacote, fecha o Pulse, substitui os arquivos e o inicia novamente pela tarefa ja cadastrada.

A posicao, indicadores e limites sao preservados. A tarefa de inicio automatico e o driver nao sao recriados. Se a copia dos arquivos falhar, os anteriores sao restaurados; a copia de recuperacao fica em `.pulse-rollback` na pasta instalada. O pacote precisa ter a pasta `Pulse` completa, no formato gerado por `source/package.ps1`. A atualizacao e manual por ZIP; nao mantem processos extras ou consultas de rede em segundo plano.

Para desenvolver: `source/check.ps1` verifica migracao e alertas; `source/check.ps1 -Menu` testa abrir, cancelar, reabrir e salvar configuracoes (feche o Pulse antes); `source/package.ps1` gera o ZIP sem preferencias e diagnosticos; `source/check-update.ps1` verifica validacao e recuperacao do atualizador.

## Dependencias e licencas

- [LibreHardwareMonitor 0.9.6](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/tree/v0.9.6): bibliotecas originais sem modificacoes, sob MPL 2.0. Consulte `LICENSE-LibreHardwareMonitor.txt` e `THIRD-PARTY-NOTICES.txt`.
- [Lucide](https://github.com/lucide-icons/lucide): icones GPU/RAM adaptados sob ISC; consulte `LICENSE-Lucide.txt`.
- [PawnIO oficial](https://pawnio.eu/): o instalador baixa a edicao assinada 2.2.0 do repositorio oficial, valida SHA-256 e assinatura digital e so entao instala. O driver nao esta embutido no ZIP.

## Guardar no GitHub

O repositorio publico [AndreyFelippi/pulse-monitor](https://github.com/AndreyFelippi/pulse-monitor) guarda codigo, executavel, bibliotecas, instaladores e `Pulse.zip`. Para novas alteracoes, compile, execute as verificacoes e gere novamente o pacote antes de enviar ao GitHub. Nao inclua preferencias ou diagnosticos pessoais.

Para instalar em outro computador ou depois de formatar, baixe `Pulse.zip` e siga os passos de instalacao acima.
