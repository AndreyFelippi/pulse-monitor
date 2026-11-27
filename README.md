# Pulse Monitor

Monitor compacto de CPU, GPU e RAM na barra de tarefas do Windows, com fundo transparente e painel de detalhes ao clicar.

## Recursos

- Temperatura ou uso de CPU e GPU; RAM em porcentagem ou GB.
- Alertas discretos em amarelo e vermelho, com limites configuráveis.
- Suporte à barra principal e às barras de outros monitores.
- Painel com VRAM, hotspot, consumo e ventoinha da GPU, conforme os sensores disponíveis.
- Uso da GPU pelos motores D3D do Windows quando o driver não fornece o sensor principal.
- Exibição automática do uso em % na barra quando a temperatura da GPU estiver indisponível.
- Início automático, leitura a cada 2 segundos e monitoramento durante jogos.

## Instalar

1. Baixe [Pulse.zip](Pulse.zip), usando **Download raw file**, e extraia o conteúdo.
2. Coloque a pasta **Pulse** em um local definitivo, por exemplo `C:\Apps\Pulse`.
3. Execute **Instalar-Pulse.cmd** dentro dessa pasta e aceite a confirmação de administrador do Windows.

O executável e as bibliotecas já estão incluídos. O instalador configura o início automático e baixa o driver oficial PawnIO, com verificação de assinatura e SHA-256, somente se necessário. Essa primeira instalação do driver precisa de internet.

Para instalar uma versão nova, baixe o novo **Pulse.zip**, clique em **Instalar atualização...** no painel e selecione o pacote. Suas preferências e o início automático são preservados.

## Usar

Clique nos indicadores para abrir ou fechar o painel. Clique fora, no X ou pressione Esc para fechar. O botão direito abre as opções; em **Configurações**, escolha os indicadores e habilite **Mostrar também nos outros monitores**.

Padrões: RAM amarela em 90% e vermelha em 95%; CPU/GPU amarelas em 80 °C e vermelhas em 85 °C. O hotspot mantém o limite vermelho separado de 100 °C. Os limites são avisos preventivos editáveis.

Windows x64 com .NET Framework 4.7.2 ou superior. Testado no Windows 11 com Ryzen 7 5700X3D e RX 9060 XT. A disponibilidade dos sensores depende do hardware, do driver e das permissões. O BatteryHub é um programa separado e não está incluído.

## Desenvolvimento

- Código: `Pulse/source/Pulse.cs`.
- Compilar: `Pulse/source/build.ps1`, com o Pulse fechado.
- Verificações: `Pulse/source/check.ps1`.
- Teste do menu e dos monitores: `Pulse/source/check.ps1 -Menu`, com o Pulse fechado.
- Guia detalhado: [Pulse/README.md](Pulse/README.md).

Este repositório publica o código, o executável, suas dependências e o pacote **Pulse.zip**. Preferências e diagnósticos locais não são versionados. Gere o pacote com `Pulse/source/package.ps1` após uma atualização do programa.

## Dependências

Bibliotecas LibreHardwareMonitor sob MPL 2.0 e ícones Lucide adaptados sob ISC. Consulte os arquivos de licença e avisos de terceiros na pasta `Pulse`.
