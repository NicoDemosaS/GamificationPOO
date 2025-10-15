# Gamification.Domain (exercício TDD)
Projeto mínimo para a regra de concessão de *badges* por missão, implementado seguindo as diretrizes do enunciado (TDD, domínio puro, sem persistência real).

## Estrutura
- `src/Gamification.Domain` - biblioteca de domínio (exceções, serviços, políticas, interfaces).
- `tests/Gamification.Domain.Tests` - testes de unidade (xUnit) cobrindo unicidade, elegibilidade, janelas de bônus, idempotência, atomicidade e auditoria simulada.

## Como rodar
Pré-requisitos: .NET 9 SDK instalado.

No terminal, a partir da raiz do repositório:

```bash
cd src/Gamification.Domain
dotnet build

cd ../..
cd tests/Gamification.Domain.Tests
dotnet test
```

Ou, da raiz, usar `dotnet test` apontando para o projeto de testes:

```bash
dotnet test tests/Gamification.Domain.Tests/Gamification.Domain.Tests.csproj
```

## O que foi implementado
- `AwardBadgeService` - serviço de domínio que aplica as regras de concessão.
- `BonusPolicy` - política pura que calcula XP de acordo com as datas do tema.
- Portas (`IAwardsReadStore`, `IAwardsWriteStore`) para permitir testes com fakes/mocks e evitar dependência de infraestrutura.
- Exceção de domínio (`DomainException`) com mensagens úteis.
- Testes cobrindo os casos mínimos exigidos no enunciado:
  - Concessão básica e unicidade
  - Idempotência (com `requestId` e por chave natural)
  - Elegibilidade
  - Janelas de bônus (integral, reduzido, nenhum)
  - Atomicidade (simulada via exceção de escrita)
  - Auditoria (simulada; `requestId` registrado nos fakes)

## Observações
- Não há persistência real (conforme requisito). As stores usadas nos testes são *fakes* in-memory para verificar comportamento do domínio.
- Design intencional: o serviço **não** lança se a requisição for repetida; em vez disso, trata como idempotente, retornando `AlreadyExisted = true`.
- O projeto está pensado para ser expandido (VOs, logs reais, UoW real) mas mantém foco no domínio e na testabilidade.

## Como entregar
Enviar o repositório como ZIP ou subir no GitHub com commits pequenos por regra (TDD).

Boa sorte! — fiz o esqueleto com os testes exigidos. Se quiser, eu posso:
- Gerar um `.sln` pronto e commits simulados,
- Adicionar mais validações/VOs,
- Ajustar mensagens de erro para o estilo do professor.
