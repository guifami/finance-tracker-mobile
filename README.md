# Finance Tracker

Controle financeiro no celular: anote receitas e despesas e veja o saldo na mesma hora.

- **Direto ao ponto.** Uma lista, um botão para anotar e o saldo sempre à vista.
- **Os dados são seus.** Tudo fica em um arquivo no aparelho, sem conta e sem internet.
- **Um código, vários aparelhos.** Android, iPhone, Mac, Windows e Linux.
- **Dá para testar sem celular.** O Docker abre o app no navegador.
- **100% de cobertura.** As regras e o comportamento das telas são testados sem emulador.

![A lista, o formulário e a pergunta antes de excluir](docs/screen.jpg)

## Arquitetura

As telas só desenham. O que elas fazem está no `Core`, que não conhece o MAUI e por isso é testado como qualquer biblioteca.

```mermaid
flowchart LR
    subgraph App[FinanceTracker.App]
        Lista[TransactionListPage]
        Form[TransactionFormPage]
        Nav[ModalNavigator e Dialogs]
    end
    subgraph Core[FinanceTracker.Core]
        ListaVM[TransactionListViewModel]
        FormVM[TransactionFormViewModel]
        Portas{{INavigator e IDialogs}}
        Repo{{ITransactionRepository}}
        Lite[LiteDbTransactionRepository]
    end
    Lista -->|binding| ListaVM
    Form -->|binding| FormVM
    ListaVM --> Repo
    FormVM --> Repo
    ListaVM --> Portas
    FormVM --> Portas
    Nav -. implementa .-> Portas
    Lite -. implementa .-> Repo
    Lite --> Arquivo[(database.db)]
    Repo -->|avisa quando muda| ListaVM
```

| Pasta | Conteúdo |
|---|---|
| `src/FinanceTracker.Core/Transactions` | Lançamentos, saldo e o arquivo de dados |
| `src/FinanceTracker.Core/Screens` | Comportamento da lista e do formulário |
| `src/FinanceTracker.App/Pages` | Telas em XAML |
| `src/FinanceTracker.App/Platforms` | O que cada sistema exige |
| `tests/FinanceTracker.Core.Tests` | Testes, com um banco real em memória |
| `docker` | Tela virtual que mostra o app no navegador |

## Tecnologias

| Tecnologia | Uso |
|---|---|
| .NET 10 e C# 14 | Linguagem |
| .NET MAUI | Telas em todos os sistemas |
| OpenMaui | O mesmo app no Linux |
| CommunityToolkit.Mvvm | Ligação entre telas e comportamento |
| LiteDB | Banco em um arquivo |
| xUnit e Coverlet | Testes e cobertura |
| Docker e noVNC | App no navegador e pacote do Android |
| GitHub Actions | Testes e pacote a cada envio |

## Rodar

Precisa apenas do Docker.

```bash
docker compose up --build --wait
```

O app abre em http://localhost:6081.

### No celular Android

```bash
docker compose run --build --rm apk
```

O pacote aparece em `out/finance-tracker.apk`. Copie para o celular e abra. O primeiro build baixa uns 4 GB de ferramentas.

### Sem Docker

Com .NET 10 e a ferramenta do MAUI, instalada com `dotnet workload install maui`:

```bash
dotnet build src/FinanceTracker.App -t:Run -f net10.0-android
```

Troque `net10.0-android` por `net10.0-ios` ou `net10.0-maccatalyst` no Mac, e por `net10.0-windows10.0.19041.0` no Windows.

## Testes

```bash
dotnet test
```

São 33 testes, e abaixo de 100% de cobertura do `Core` eles falham. No Linux não é preciso instalar mais nada. No Mac e no Windows, a ferramenta do MAUI é necessária.

## Limites conhecidos

- Os dados ficam só no aparelho, sem cópia em outro lugar além do backup do próprio sistema.
- O pacote gerado aqui é assinado com uma chave de testes, boa para instalar no próprio celular.
- O app fala só português e conta em reais.
