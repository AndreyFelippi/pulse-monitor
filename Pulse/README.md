# Pulse

Indicadores compactos de temperatura da CPU/GPU e uso de RAM, integrados na barra de tarefas do Windows. Fundo transparente, painel ao clicar e inicio automatico com acesso aos sensores.

## Restaurar depois de formatar

1. Baixe o ZIP completo e extraia a pasta `Pulse` para um local definitivo, por exemplo `C:\Apps\Pulse`. Mantenha todos os arquivos juntos.
2. Execute `Instalar-Pulse.cmd` e aceite a confirmacao de administrador do Windows.
3. Aguarde. O instalador baixa e verifica o driver oficial PawnIO se ele estiver ausente, configura o inicio automatico para o usuario atual e abre o Pulse.

Nao precisa reinstalar ferramentas de desenvolvimento nem recompilar o app. O executavel e as bibliotecas ja estao incluidos. A primeira configuracao do driver precisa de internet.

O instalador calcula os caminhos e o usuario automaticamente; nao depende da pasta onde o app foi criado originalmente. Se mover a pasta depois, feche o Pulse e execute `Instalar-Pulse.cmd` novamente no novo local.

## Controles

- Clique em qualquer ponto dos indicadores para abrir ou fechar o painel.
- Clique fora do painel, no X ou pressione Esc para fechar.
- Arraste os indicadores na horizontal para ajustar a posicao.
- Botao direito: alternar temperatura/uso, pausar, restaurar posicao ou sair.
- O inicio automatico e a tarefa `\Pulse\Monitor da barra` no Agendador de Tarefas. Desabilite-a para parar de iniciar junto com o Windows.

## Requisitos e compatibilidade

Windows x64 com .NET Framework 4.7.2 ou superior. Testado no Windows 11 com Ryzen 7 5700X3D e RX 9060 XT. Os sensores e temperaturas disponiveis dependem do hardware e das permissoes. O app usa a barra principal; a integracao pode precisar de ajustes em futuras versoes do Windows.

Se o BatteryHub estiver aberto, o Pulse se posiciona a esquerda dele. O BatteryHub e um programa separado e nao esta incluido neste pacote.

## Codigo-fonte e compilacao

- `source/Pulse.cs`: codigo do app.
- `source/app.manifest`: manifesto do Windows.
- `source/build.ps1`: compila pelo compilador do .NET Framework ja presente no Windows, usando as DLLs incluidas. Feche o Pulse antes de recompilar.
- `Instalar-Pulse.ps1`: restauracao do driver e cadastro do inicio automatico.

O app nao usa navegador embutido. Atualiza os sensores a cada 2 segundos, sem telemetria ou historico acumulado.

## Dependencias e licencas

- [LibreHardwareMonitor 0.9.6](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/tree/v0.9.6): bibliotecas originais sem modificacoes, sob MPL 2.0. Consulte `LICENSE-LibreHardwareMonitor.txt` e `THIRD-PARTY-NOTICES.txt`.
- [Lucide](https://github.com/lucide-icons/lucide): icones GPU/RAM adaptados sob ISC; consulte `LICENSE-Lucide.txt`.
- [PawnIO oficial](https://pawnio.eu/): o instalador baixa a edicao assinada 2.2.0 do repositorio oficial, valida SHA-256 e assinatura digital e so entao instala. O driver nao esta embutido no ZIP.

## Guardar no GitHub

Para backup pessoal, crie um repositorio privado e envie `Pulse-backup.zip` em **Add file > Upload files**. O ZIP contem tanto o programa pronto quanto o codigo-fonte e este guia. Outra opcao e extrair o ZIP e enviar a pasta completa, preservando suas subpastas.

Depois de formatar, baixe o ZIP que voce enviou e siga os passos de restauracao acima.
