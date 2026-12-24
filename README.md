# Painel de vendas e metas no Venda ERP

Painel com as vendas do dia e a meta do mês, que roda dentro do Venda ERP. Feito em ASP.NET Razor, C# e MongoDB a partir do modelo oficial de telas customizadas.

**Veja o projeto sendo feito, do código ao app no ar:** https://youtu.be/v6omT0Z7sEI

![Painel com as vendas do dia, o gráfico do mês e a meta](docs/1-painel.png)

## O que ele faz

- **Números do dia**: vendido hoje, número de vendas, ticket médio e quanto falta para a meta do mês.
- **Vendas por dia do mês**, em gráfico, com a linha da meta diária.
- **Ranking dos vendedores**, com a parte da meta que cada um já fez.
- **Últimas vendas de hoje**.
- **Metas** da empresa e de cada vendedor, mês a mês.

![Ranking dos vendedores e últimas vendas de hoje](docs/2-ranking.png)

Orçamento e pedido cancelado ficam fora da conta.

O aplicativo só lê as vendas e os vendedores do ERP. A única coisa que ele grava são as metas, em uma coleção própria (`PainelMetas`).

## Não altere a conexão com o banco

Deixe como estão:

- `App/VendaERP.Core/_Helpers/NAO_ALTERAR_DBSettings.cs`
- a pasta `App/VendaERP.Core` inteira (inclui `Security/`) e o arquivo `App/GlobalData.cs`, que o Painel troca no envio
- as linhas do `App/Program.cs` que registram `DBSettings`, `ConexoesPorLicenca`, `DBAccess` e `LicencaMiddleware`

Dentro do ERP, o aplicativo recebe a conexão da licença de quem abriu, e cada cliente usa a própria base. Se você mudar esses trechos, o aplicativo não grava.

## Ver com dados de exemplo

Não precisa de banco de dados. Instale o SDK do .NET 8 ou mais novo e rode:

```powershell
$env:DADOS_DE_EXEMPLO = '1'
dotnet watch --project App
```

Com o `dotnet watch`, a página muda assim que você salva um arquivo `.cshtml`. Os dados de exemplo só funcionam em desenvolvimento.

Se você só tem uma versão mais nova do .NET, rode antes `$env:DOTNET_ROLL_FORWARD = 'Major'`.

## Ligar na sua conta de teste

1. Copie `App/appsettings.Local.exemplo.json` para `App/appsettings.Local.json` e preencha com os dados da sua **conta de teste**, que você cria no Painel do Parceiro.
2. Rode sem a variável `DADOS_DE_EXEMPLO`.

O git já ignora o `appsettings.Local.json`. Ele fica só no seu computador: não envie para o GitHub e não inclua no .zip do projeto.

## Testes

Não precisam de banco de dados:

```powershell
dotnet run --project Testes
```

## Onde está cada coisa

| Pasta ou arquivo | Conteúdo |
|---|---|
| `App/Views/Painel/Index.cshtml` | Tela do painel em Razor |
| `App/Views/Metas/Index.cshtml` | Tela de cadastro das metas |
| `App/Controllers` | Rotas (`PainelController` e `MetasController`) |
| `App/Regras` | Contas do mês, metas e consultas |
| `App/Repositorios` | Leitura das vendas, gravação das metas e dados de exemplo |
| `App/VendaERP.Core` | Parte do modelo oficial, não altere |
| `Testes` | Testes das regras |

O primeiro commit é o modelo oficial e o segundo é o painel. A diferença entre os dois mostra tudo o que foi programado.

## Colocar no ar

1. No Painel do Parceiro, abra **Marketplace, Projetos** e crie o projeto. O nome só aceita letras, sem acento.
2. Envie o código em um arquivo `.zip` que leve só a pasta `App`, dentro de uma pasta com o nome do projeto, sem `bin`, `obj` e `appsettings.Local.json`. As outras pastas do repositório ficam de fora: a análise reprova o envio com outro arquivo de projeto além do `App.csproj`.
3. Cadastre o aplicativo, com preço, descrição, imagens e lugar no menu.
4. Aguarde a homologação, que leva até 24 horas.
5. Inclua o aplicativo no plano e marque na licença do cliente.

Quer criar o seu? https://devs.vendaerp.com.br

Todos os dados das imagens são fictícios.
