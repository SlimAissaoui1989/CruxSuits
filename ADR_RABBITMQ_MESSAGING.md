# Adopt RabbitMQ as the first CruxSuits messaging broker

**Status** — Accepted

**Date** — 2026-12-01

## Context

CruxSuits needs asynchronous messaging for operational ERP workflows and a practical way to learn broker integration in .NET. The first use case is language catalog cache invalidation. ReferenceDatas publishes the shared snapshot to Redis, and services can keep a process-local copy with a default two-minute TTL. A notification lets each running instance evict its local copy sooner.

## Options considered

| | RabbitMQ queues | Apache Kafka |
| --- | --- | --- |
| Distribution | Exchanges route messages to bound queues. A fanout exchange copies each message to every bound queue. Consumers of the same queue share the work. | Producers append records to partitioned topics. Each consumer group tracks its own offsets and distributes partitions among its members. |
| Processing | Consumer acknowledgments let the broker remove successfully handled messages. Unacknowledged deliveries can be redelivered. Publisher confirms report broker acceptance independently of consumer processing. | Committed offsets track group progress. Consumption leaves records available according to the topic's retention policy. |
| Replay | Ordinary queues suit delivery and work processing. Acknowledged messages are removed from those queues. | Consumers can rewind offsets to replay retained records and rebuild downstream projections. |

References — [RabbitMQ exchanges](https://www.rabbitmq.com/docs/exchanges), [RabbitMQ acknowledgments and confirms](https://www.rabbitmq.com/docs/confirms), [Apache Kafka design](https://kafka.apache.org/43/design/design/).

## Decision

Adopt **RabbitMQ** as the ERP's first messaging broker. Its exchange and queue model fits the initial operational workflows, and using `RabbitMQ.Client` directly gives the team hands-on .NET experience with publishing, routing, consuming and acknowledging messages.

Keep event contracts and business handlers independent of the transport. Put exchanges, queues, connections and acknowledgments in the RabbitMQ adapter. For critical workflows, design for reliable publication and possible duplicate delivery. Use publisher confirms and a durable publication mechanism where a committed business change must eventually emit an event. Make consumers idempotent and acknowledge only after the required effect has completed. Track unroutable publishes and failed processing according to the workflow's delivery requirements.

## First use case

1. ReferenceDatas publishes `LanguageCatalogChanged` only after a successful Redis snapshot update.
2. A RabbitMQ fanout exchange delivers the event to a queue bound for each running instance with a local language cache. Each instance receives its own copy.
3. The instance evicts its local language catalog entry and acknowledges the delivery. The next lookup can read the updated snapshot from Redis. Duplicate invalidations are safe.
4. Keep the two-minute local TTL as a fallback when an instance misses the event or publication fails. The next lookup after expiry can read the shared snapshot.

## Revisit criteria

Revisit Apache Kafka when a concrete workflow needs replay or needs to rebuild downstream projections from retained event history. Transport-independent contracts and handlers can carry forward. Any migration must review broker topology and delivery semantics, including queue bindings versus topics, group membership and partitions, acknowledgment versus offset commits, ordering, retries, duplicate handling and replay.
