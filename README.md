# Soma XMLs

Programa para Windows que **consolida o valor de notas fiscais eletrônicas (NF-e) a partir de arquivos XML**, organizado por pasta.

<img width="918" height="617" alt="Exemplo" src="https://github.com/user-attachments/assets/f9a07be5-c273-4aec-a3b4-115c92385196" />

## O que ele faz

- Soma o valor pago (`vPag`) das NF-e de uma ou várias pastas e mostra o **total por pasta** e o **total geral**.
- Aceita **pastas** e também **arquivos XML avulsos**.
- Cada nota tem uma **caixa de seleção**: desmarque as que não devem entrar na soma. Notas sem financeiro (R$ 0,00) não entram na soma.
- **Filtro por emissor**: só deixa marcadas as notas de determinado emitente (CNPJ, razão social ou nome fantasia).
- Colunas de **cliente e cidade de destino**, além de qualquer outra informação do XML que você quiser (por tag ou caminho, com sugestões prontas).
- Reordenar colunas.
- Marcar pastas como **concluídas** e **mover/devolver** a pasta para outro local com um botão.
- Opções de aparência (cores, tamanho da letra, altura das linhas, lista de pastas em 1, 2 ou 3 colunas).

  <img width="484" height="508" alt="Exemplo 3" src="https://github.com/user-attachments/assets/0d26b5a0-49fb-40d0-a83d-e82ee867aade" />

  <img width="485" height="509" alt="Exemplo 2" src="https://github.com/user-attachments/assets/4abed695-485e-4822-aae1-9638a429e5f0" />


## Como usar

1. Baixe o arquivo `somaxml98.exe` na página de [Releases](../../releases).
2. Dê dois cliques para abrir. Não precisa instalar.
3. Clique em **Adicionar pastas** (ou **Adicionar XMLs**), ou arraste pastas do Explorador para a lista.
4. Clique em **Somar**. Clique no nome de uma pasta para ver as notas dela.

> **Aviso do Windows:** como o programa não tem assinatura digital paga, o Windows pode mostrar "O Windows protegeu o computador". Clique em **Mais informações** e depois em **Executar assim mesmo**.

### Requisitos

- Windows 10 ou 11, 64 bits.
- Se o `.exe` baixado for a versão "pequena", é preciso ter o [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) instalado. A versão "completa" já traz tudo e não precisa de nada.

## Como compilar

Precisa do [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). Dentro da pasta do projeto:

```
dotnet run
```

Para gerar um único `.exe` (fica em `bin\Release\net8.0-windows\win-x64\publish\`):

```
dotnet publish -c Release
```

Para gerar um `.exe` que funciona em qualquer Windows, sem instalar o .NET:

```
dotnet publish -c Release --self-contained true -p:EnableCompressionInSingleFile=true
```

## Estrutura do projeto

Antes, o programa inteiro vivia em um único arquivo. Depois da reestruturação, a lógica ficou num núcleo testável e a interface WinForms ficou fina. O comportamento não mudou.

### Antes

```
Program.cs            # ~3.319 linhas: entrada, modelos, leitura de XML,
                      # soma, config e interface, tudo misturado
SomaXml98.csproj
somaxml98.ico
README.md
LICENSE
.gitignore
```

### Depois

```
Program.cs            # 16 linhas: só o ponto de entrada
SomaXml98.csproj      # app WinForms (net8.0-windows)
somaxml98.ico
README.md
LICENSE
.gitignore
src/SomaXml98.Nucleo/              # biblioteca net8.0, sem dependência de Windows
  Modelos.cs / Config.cs / Info.cs
  LeitorNota.cs / LeitorXml.cs
  ServicoSoma.cs / Totais.cs
  FiltroEmissor.cs / Sugestoes.cs / Caminhos.cs
  Arquivos.cs / ArmazenamentoConfig.cs / Cultura.cs
Interface/                         # WinForms, só apresentação
  Janelas/                         # MainForm, OpcoesForm, SobreForm...
  Controles/                       # barra de título, abas, divisor...
  Visual/                          # bevel, cores, ícones
tests/SomaXml98.Nucleo.Testes/     # testes de unidade xUnit do núcleo
```

Para rodar os testes:

```
dotnet test tests/SomaXml98.Nucleo.Testes/SomaXml98.Nucleo.Testes.csproj
```

O núcleo e os testes compilam e rodam também no Linux; a interface compila com `EnableWindowsTargeting`, mas só executa no Windows.

### Por quê

- **Um arquivo só não escala.** Com ~3.319 linhas misturando entrada, modelos, XML, soma, config e desenho de tela, qualquer mudança tocava o mesmo arquivo e nada podia ser testado isolado.
- **A lógica não precisa do Windows.** Ler NF-e, somar `vPag` e filtrar por emitente são regras puras. No núcleo `net8.0` elas compilam e rodam no Linux e podem ser testadas sem abrir nenhuma janela.
- **A interface ficou fina de propósito.** `Interface/` só apresenta e reage a eventos. Se a regra de soma muda, muda o núcleo, não a janela. O visual Windows 98 não mudou.
- **Testes para travar o comportamento.** São 43 testes xUnit cobrindo leitura de `vPag`, totais por pasta e geral, desduplicação entre pastas aninhadas, filtro por emitente, config e migração do formato antigo. A reestruturação não mudou nenhum resultado: os testes existem para garantir isso.
- **Nada de funcionalidade nova (YAGNI).** A mudança foi só de organização: mesmos cálculos, mesmos textos, mesma versão 2.2.3, mesmo `.exe` único. Nada foi acrescentado ao que o programa faz.
- **`EnableWindowsTargeting` na interface.** Permite compilar o projeto Windows no Linux sem mudar nada no Windows.
- **`RollForward` nos testes.** O box de build tem o .NET 10 e os testes miram `net8.0`; sem isso eles não rodariam lá.

## Onde ficam as configurações

Em `%AppData%\SomaXml98\config.json`. Para voltar ao padrão, use **Opções > Restaurar padrão** ou apague esse arquivo.

## Privacidade

O programa funciona **100% no seu computador**: ele lê os XMLs que você escolher e não envia nada pela internet.

## Créditos

Idealizado por João Vitor Zago e desenvolvido via Claude IA.

## Licença

Distribuído sob a licença [MIT](LICENSE).
