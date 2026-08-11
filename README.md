# Cash Flow

Solução para registro de créditos e débitos e consulta do saldo diário consolidado.

## Arquitetura

```mermaid
flowchart LR
    Client[Cliente] --> TA[Transactions API]
    TA --> TDB[(Transactions DB)]
    TDB --> OP[Outbox Publisher]
    OP --> MQ[RabbitMQ]
    MQ --> CC[Consolidation Consumer]
    CC --> CDB[(Consolidation DB)]
    Client --> CA[Consolidation API]
    CA --> CDB
    MQ --> DLQ[Dead Letter Queue]
```

A solução possui serviços e bancos independentes. A comunicação assíncrona permite registrar lançamentos mesmo quando a consolidação ou o RabbitMQ estiver temporariamente indisponível.

## Tecnologias

.NET 8, ASP.NET Core, Entity Framework Core, PostgreSQL, RabbitMQ, Docker Compose, xUnit e Testcontainers.

## Processo De Desenvolvimento

A solução foi construída incrementalmente. Primeiro implementei e testei as regras de lançamentos e consolidação. Depois adicionei persistência, comunicação assíncrona e resiliência. Por fim, incluí testes de integração, containers e CI.

Algumas tecnologias, principalmente Transactional Outbox e RabbitMQ, foram estudadas durante o desenvolvimento do desafio. As escolhas e limitações estão documentadas para deixar claro o que foi implementado e o que ainda precisaria evoluir em produção.

## Executar Com Docker

Pré-requisitos:

- Docker Desktop
- Docker Compose

```bash
docker compose up -d --build
```

| Serviço | URL |
|---|---|
| Transactions Swagger | http://localhost:8081/swagger |
| Consolidation Swagger | http://localhost:8082/swagger |
| RabbitMQ Management | http://localhost:15672 |

RabbitMQ local: usuário `cashflow`, senha `cashflow`.

Para encerrar:

```bash
docker compose down
```

## Endpoints

### Registrar lançamento

`POST /api/transactions`

```json
{
  "amount": 150.50,
  "type": "Credit",
  "occurredAt": "2026-08-10T12:00:00Z",
  "description": "Venda no cartão"
}
```

`type` aceita `Credit` ou `Debit`. O valor deve ser positivo e possuir no máximo duas casas decimais.

### Consultar saldo diário

`GET /api/daily-balances/{date}`

Exemplo: `GET /api/daily-balances/2026-08-10`.

## Testes

Os testes de integração usam containers temporários de PostgreSQL e exigem Docker ativo.

```bash
dotnet test
```

A solução possui 23 testes automatizados entre testes unitários e de integração.

## Decisões Técnicas

- `decimal` representa valores monetários.
- Transactional Outbox persiste lançamento e evento atomicamente.
- Publisher Confirms valida o recebimento da mensagem pelo RabbitMQ.
- Confirmação manual impede perda durante o consumo.
- Idempotência evita consolidar duas vezes o mesmo lançamento.
- Dead Letter Queue recebe mensagens inválidas.
- O consumidor sequencial evita atualizações concorrentes do mesmo saldo.

## Resiliência E Capacidade

O RabbitMQ desacopla o recebimento dos lançamentos do processamento da consolidação e absorve picos de tráfego. A Outbox mantém eventos pendentes quando o broker está indisponível, enquanto confirmações manuais, repetição e idempotência reduzem o risco de perda ou duplicidade.

O consumidor utiliza `prefetchCount` de 50 e processamento sequencial para preservar a consistência do saldo diário. A validação exata de 50 eventos por segundo deve ser executada no ambiente de destino, pois depende dos recursos disponíveis para aplicação, RabbitMQ e PostgreSQL.

## Premissas E Limitações

- A data de consolidação utiliza UTC.
- Credenciais do Compose são exclusivas para desenvolvimento.
- Migrations automáticas são usadas apenas no ambiente Docker.
- Autenticação e autorização não fazem parte do escopo.
- Para múltiplos consumidores seria necessário controle adicional de concorrência.

## Melhorias Futuras

- Fuso horário configurável por lojista.
- Autenticação e autorização.
- Métricas e tracing distribuído.
- Testes de integração envolvendo RabbitMQ.
- Consulta paginada do histórico de lançamentos.