# Pulse Monitor

Backup pessoal do monitor compacto de CPU, GPU e RAM na barra de tarefas do Windows.

## Recuperar depois de formatar

1. Abra [Pulse-backup.zip](Pulse-backup.zip) e clique em **Download raw file** para baixar o backup.
2. Extraia a pasta `Pulse` inteira para um local definitivo, por exemplo `C:\Apps\Pulse`.
3. Execute **Instalar-Pulse.cmd** e aceite a confirmação de administrador do Windows.
4. Aguarde a configuração. O instalador prepara o driver oficial de sensores, se necessário, e o início automático.

O Pulse passa a abrir 5 segundos após entrar no Windows. A primeira instalação do driver precisa de internet. Mantenha todos os arquivos da pasta juntos. Se mover a pasta, feche o Pulse e execute o instalador novamente.

## Conteúdo do backup

- Programa pronto e bibliotecas necessárias.
- Código-fonte em `source/Pulse.cs`, manifesto e script de compilação.
- Instalador de restauração adaptável ao usuário e à pasta do Windows.
- Guia completo e licenças das dependências.

## Uso

Clique nos indicadores para abrir ou fechar o painel. Clique fora, no X ou pressione Esc para fechar. O botão direito abre as opções.

Testado no Windows 11, com Ryzen 7 5700X3D e Radeon RX 9060 XT. O BatteryHub é um programa separado e não está incluído.
