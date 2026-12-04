# Finance

App Android pessoal para controlar **gastos e ganhos** mês a mês, no lugar da planilha "Gastos".

Feito com **.NET MAUI Blazor Hybrid**, na mesma estrutura do app GameList (Meus Jogos): as telas são
componentes Razor rodando dentro de um app Android nativo. Não tem servidor nem acesso à internet:
os dados ficam num arquivo JSON no próprio celular.

## Funcionalidades

- **Lançar gasto ou ganho** com valor, "O que", categoria e data (DD/MM/AAAA, digitando ou pelo
  calendário).
- **Editar e excluir** qualquer lançamento tocando nele na lista.
- **Sugestões enquanto digita:** o "O que" e a categoria sugerem o que você já usou, dos mais usados
  para os menos usados. Ao escolher uma descrição, a categoria vem preenchida com a da última vez
  (Uber → Transporte, Ifood → Comida). Dá pra trocar.
- **Salvar + outro:** para lançar vários do mesmo dia em sequência (mantém o tipo e a data).
- **Resumo do mês**, como na planilha: Ganhos, Gastos e Sobra, e os totais por categoria com uma
  barra de proporção. Tocar numa categoria filtra a lista; tocar em Ganhos/Gastos/Sobra troca o
  que aparece.
- **Navegação por mês** (‹ ›). Tocar em "Minhas Finanças" volta pro mês atual.
- **Importar a planilha** (.xlsx): lê todas as abas de uma vez. Pode **adicionar só o que falta**
  (dá pra importar de novo depois de atualizar a planilha sem duplicar nada) ou **substituir tudo**.
- **Aparência:** tema Sistema, Claro ou Escuro ("Sistema" acompanha o Android) e cor de destaque,
  em ⚙ Configurações. A barra de status do Android acompanha o tema.
- **Backup:** exporta tudo para um `.json` (pelo "Compartilhar" do Android, ex.: Google Drive)
  e importa de volta.

## Planilha aceita

Uma aba por mês, no modelo da planilha "Gastos":

| Tabela | Data | O que | Categoria | Valor |
|---|---|---|---|---|
| Gastos | B | C | D | E |
| Ganhos | G | H | I | J |

Os dados começam na linha 5. Linhas sem data ou sem valor (cabeçalhos, anotações, fórmulas soltas
como o `QUERY` dos totais) são ignoradas. Os totais por categoria (colunas L em diante) não são
lidos: o app calcula sozinho. O lançamento vai para o mês da **data** dele, não da aba.

No Google Sheets: **Arquivo → Fazer download → Microsoft Excel (.xlsx)** e copie para o celular.

## Estrutura

```
MinhasFinancas.Core/       Razor Class Library: telas, modelo e armazenamento
  Models/Lancamento.cs           Lancamento (gasto/ganho) e formatação em R$ / datas
  Data/FinanceStore.cs           Leitura/gravação do lancamentos.json, sugestões, exportar/importar
  Data/PlanilhaImporter.cs       Leitura do .xlsx (direto do XML, sem biblioteca externa)
  Data/Ajustes.cs                Tema e cor de destaque (ajustes.json, só deste celular)
  Services/                      Estado da tela inicial, tema, interfaces com o celular
  Components/Pages/              Home (mês), Editar (novo/editar), Config (planilha, aparência e backup)
  Components/Ui/                 MoneyInput, DateInput, SuggestInput, Picker
  wwwroot/app.css                Temas claro/escuro e cores de destaque, layout mobile
  wwwroot/app.js                 Lembra a rolagem da tela inicial
MinhasFinancas.Mobile/     App MAUI (Android): hospeda as telas num BlazorWebView
  MauiProgram.cs                 Registro dos serviços
  Services/                      Compartilhar/escolher arquivo, tema nativo (fundo e barra de status)
  Platforms/Android/             Activity, Application, Manifest
```

## Requisitos

- **Visual Studio 2026** (Community serve) com o workload
  **Desenvolvimento de interface do usuário de aplicativo multiplataforma do .NET**
  (*.NET Multi-platform App UI development*). Ele traz o .NET 10, o MAUI e o Android SDK.
- Ou, só pela linha de comando: .NET 10 SDK + `dotnet workload install maui-android`.
- Celular Android 7.0 ou superior.

## Rodar no celular

1. No celular, ative **Opções do desenvolvedor → Depuração USB** e conecte no cabo.
2. Abra `MinhasFinancas.sln`, escolha o celular como destino e aperte **F5**.

Pela linha de comando:

```
cd MinhasFinancas.Mobile
dotnet build -t:Run -f net10.0-android
```

## Gerar o APK

```
cd MinhasFinancas.Mobile
dotnet publish -f net10.0-android -c Release
```

O APK fica em `bin/Release/net10.0-android/publish/com.joao.minhasfinancas-Signed.apk`. Copie para o
celular e instale (o Android pede para permitir "instalar apps desconhecidos" na primeira vez).
Sem keystore configurado, ele é assinado com a chave de debug, o que basta para uso pessoal.

Para atualizar, instale o APK novo por cima: os dados continuam. **Desinstalar apaga os dados**,
então exporte um backup antes.

## Primeiro uso

1. Abra **⚙ Configurações → Importar planilha** e escolha o `.xlsx`.
2. Confira o resumo por mês e toque em **Importar**.
3. Dali em diante, lance pelo **+ Adicionar**.

## Backup

- **Exportar:** gera `minhasfinancas-backup-AAAA-MM-DD.json` e abre o "Compartilhar" do Android.
- **Importar:** escolhe um backup e **substitui** todos os lançamentos, com confirmação. Antes de
  substituir (pelo backup ou pela planilha), o app guarda os dados atuais em
  `lancamentos.antes-da-importacao.json`, na pasta interna do app.
