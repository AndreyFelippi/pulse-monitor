# Pulse Monitor

Monitor compacto de CPU, GPU e RAM na barra de tarefas do Windows.

## Recuperar depois de formatar

1. Baixe [Pulse-backup.zip](Pulse-backup.zip) usando **Download raw file**.
2. Extraia a pasta `Pulse` inteira para um local definitivo, como `C:\Apps\Pulse`.
3. Execute **Instalar-Pulse.cmd** e aceite a confirmacao de administrador.
4. Aguarde a instalacao do driver, se necessario, e o cadastro do inicio automatico.

O Pulse abre 5 segundos apos o login. A primeira instalacao do driver precisa de internet. Mantenha todos os arquivos da pasta juntos.

## Desenvolvimento

O projeto completo esta em `Pulse/`, incluindo codigo-fonte, bibliotecas e instalador de restauracao.

- Codigo: `Pulse/source/Pulse.cs`.
- Compilar: `Pulse/source/build.ps1`, com o Pulse fechado.
- Executavel: `Pulse/Pulse.exe`.
- Guia completo e licencas: `Pulse/README.md` e os arquivos `LICENSE-*`.

Cada atualizacao pode versionar o codigo, o executavel e um novo `Pulse-backup.zip` no mesmo commit.

## Uso

Clique nos indicadores para abrir ou fechar o painel. Clique fora, no X ou pressione Esc para fechar. O botao direito abre as opcoes.

A versao 1.2.0 permite configurar cada indicador, exibir RAM em GB, ocultar itens e ajustar alertas discretos. Padroes: RAM amarela em 90% e vermelha em 95%; CPU/GPU amarelas em 80 C e vermelhas em 85 C. O hotspot mantem o limite vermelho separado de 100 C. O painel inclui VRAM e detalhes da GPU. O monitoramento continua durante os jogos, para consultar ao dar Alt+Tab.

Em Configuracoes, **Mostrar tambem nos outros monitores** replica os indicadores nas barras secundarias do Windows, compartilhando a mesma leitura dos sensores. O painel abre no monitor em que voce clicar. Se a temperatura da GPU estiver indisponivel, a barra mostra automaticamente o uso em porcentagem; quando a temperatura voltar, ela reaparece.

Se o driver nao oferecer o sensor de uso GPU Core, o Pulse usa o motor D3D mais ocupado informado pelo Windows. Temperatura, potencia e ventoinha continuam dependendo dos sensores disponibilizados pelo driver.

A abertura das configuracoes pelo menu aguarda o fechamento do menu e mantem a janela em primeiro plano. O menu da barra ativa o Pulse e associa explicitamente sua janela antes de receber o primeiro clique.

Para atualizar sem perder preferencias, baixe o novo ZIP e escolha **Instalar atualizacao...** no painel. O atualizador preserva o inicio automatico e restaura os arquivos anteriores se a copia falhar. Consulte o [guia completo](Pulse/README.md).

Testado no Windows 11 com Ryzen 7 5700X3D e Radeon RX 9060 XT. O BatteryHub e um programa separado, nao incluido.
