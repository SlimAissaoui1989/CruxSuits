# Reference Data domain

Reference Data owns the catalogs of countries, currencies, languages, administrative areas, localities, and their translated names. It creates, changes, lists, looks up, and soft-deletes catalog records. It also serves localized lookup data, including country phone-code options and locality suggestions. These responsibilities are visible in the service's controllers, application services, and persistence model. Existing acceptance scenarios provide additional evidence of observable behavior.

## Boundary

This is one logical bounded context in the current solution. The project contains controllers, application services, repositories, EF Core entities and configurations, localization support, and a Unit of Work. This document does not assert that the EF entities are domain aggregates or that database foreign keys define aggregate boundaries.

Person and address records belong to Persons. Persons calls Reference Data to check country and locality IDs and to resolve locality names. Reference Data does not own those person or address records. Identities, Files, and Gateway are separate services; no direct business dependency from them on Reference Data was established in the inspected code. Shared DTOs and service clients provide integration contracts.

## Terms

| Term | Meaning |
| --- | --- |
| Country | Catalog record identified by a two-letter ID, with alpha-3 and numeric codes, phone code, and a currency reference. |
| Currency | Catalog record identified by a three-character ID, with numeric code and display properties. |
| Language | Catalog record identified by a two-character ID, with English and native names and text direction. |
| Administrative area | Geographic subdivision belonging to a country and identified using the country and area code. |
| Locality | Place belonging to an administrative area, identified using its parent and locality code. |
| Translated name | A name associated with a catalog record and a language. Country names also contain nationality text. |
| Localized lookup | A read operation that selects names for a requested language. |
| Soft deletion | Marking a catalog record deleted while retaining its database row. |

These are terms used by the current code and contracts. The document does not assign external standards or geographic meanings beyond those established there. Acceptance tests help verify behavior; they do not determine the bounded context or require a particular domain model.

## Business rules

- Countries can be created, read, updated, deleted, and checked for existence. [Country creation](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/Countries/Scenarios/CountryCreation.feature), [reading](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/Countries/Scenarios/CountryReading.feature), [update](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/Countries/Scenarios/CountryUpdate.feature), [deletion](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/Countries/Scenarios/CountryDeletion.feature), [existence](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/Countries/Scenarios/CountryExistence.feature)
- Currencies can be created, read, updated, and deleted. [Currency scenarios](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/Currencies/Scenarios/CurrencyCreation.feature), [reading](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/Currencies/Scenarios/CurrencyReading.feature), [update](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/Currencies/Scenarios/CurrencyUpdate.feature), [deletion](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/Currencies/Scenarios/CurrencyDeletion.feature)
- Languages can be created, read, updated, and deleted. [Language creation](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/Languages/Scenarios/LanguageCreation.feature), [reading](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/Languages/Scenarios/LanguageReading.feature), [update](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/Languages/Scenarios/LanguageUpdate.feature), [deletion](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/Languages/Scenarios/LanguageDeletion.feature)
- Administrative area codes must be unique within a country, and creation requires an existing country. [Administrative area creation scenarios](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/AdministrativeAreas/Scenarios/AdministrativeAreaCreation.feature)
- Locality codes must be unique within an administrative area. Creation requires an existing parent, and a soft-deleted locality does not satisfy an existence check. [Locality creation](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/Localities/Scenarios/LocalityCreation.feature), [existence](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/Localities/Scenarios/LocalityExistence.feature)
- A locality can be found by its parent and code, and locality suggestions can be requested. [Locality reading](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/Localities/Scenarios/LocalityReading.feature), [autocomplete](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/Localities/Scenarios/LocalityAutocomplete.feature)
- A translated country name requires an existing country and language, and duplicate translations are rejected. Equivalent translated-name records exist for the other catalogs. [Country name creation](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/CountryNames/Scenarios/CountryNameCreation.feature), [currency name creation](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/CurrencyNames/Scenarios/CurrencyNameCreation.feature), [administrative area name creation](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/AdministrativeAreaNames/Scenarios/AdministrativeAreaNameCreation.feature), [locality name creation](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/LocalityNames/Scenarios/LocalityNameCreation.feature)
- A service can read a translated locality name. [Locality name value scenario](../CruxSuits.Services.Tests.ReferenceDatas.BddTests/Features/LocalityNames/Scenarios/LocalityNameValue.feature)

The inspected code also enforces country code formats, country code uniqueness, and an existing currency reference. EF configuration has unique indexes for translated names. Country deletion calls administrative area deletion. Controller policies govern access. Language catalog caching and invalidation are technical mechanisms. These implementation facts are kept separate because the linked scenarios above do not establish every detail of them.

The owner has confirmed a future cross-service deletion protocol for referenced catalog records such as countries and localities. Reference Data must notify dependent services, wait for their saved-reference updates and confirmations, and physically delete the old record only after every required confirmation. Persons has confirmed that affected nationality, birth-locality, and address-locality references will become `null`. The current Reference Data deletion endpoints only perform their existing database deletion behavior; the notification, confirmation, and physical-purge protocol is not implemented.

## Country update pilot

The extracted country rules cover code formats during creation and update. `Domain/CountryCodes.cs` checks the two-letter ID, three-letter alpha-3 code, and three-digit numeric code. Domain checks also mirror the existing request rules for administrative area and locality codes, currency fields, and language fields. Application services translate invalid values into API errors. Uniqueness and referenced-record existence still depend on repository state and remain in application orchestration.

## Current implementation

The EF Core catalog classes represent stored data. Controllers expose HTTP operations. Application services coordinate mapping, validation, repository calls, and saving through the Unit of Work. Repositories and EF configuration enforce additional uniqueness and relationship constraints. There is no separate domain aggregate or value object established by the inspected code. The `Domain` classes contain code checks. Localized reads use language selection and a language catalog cache.

The country service currently owns country update checks. It tests code formats and uniqueness using repositories, and checks that the referenced currency exists. Country deletion calls the administrative area service before saving. These behaviors do not establish that all related rows belong to one aggregate.

For locality creation, `LocalityService` checks the parent, asks the repository whether the code exists including soft-deleted rows, and returns a conflict if it is reserved. `LocalityRepository` retains EF queries and ID persistence. The existence check is simple enough to remain in the application service. A database uniqueness constraint protects concurrent registrations.

## Proposed modeling boundary

The country format rule now lives in a small domain component. Any further state modeling requires a separate architectural decision. The application service continues coordinating currency existence and uniqueness queries. EF mapping, database constraints, HTTP results, caching, and notification delivery remain outside the domain rule component. Further design should preserve existing API behavior and avoid adding domain events or value objects without a confirmed need.

Country, currency, language, administrative area, and locality are candidate entities because each has an ID and independent catalog lifecycle. A translated name has its own persisted ID, though its lifecycle depends on a parent record and language. Each principal catalog record is a possible aggregate root. The current code does not establish whether translated names must be modified atomically with their parent, so aggregate membership is undecided. Geographic foreign keys and deletion traversal alone do not establish one large aggregate.

Confirmed candidate invariants include country code formats, country code uniqueness, a valid currency reference, uniqueness of area and locality codes within their parents, and one translated name per parent and language. Country format checks have moved to domain code. The country repository now exposes named checks for alpha-3 and numeric code assignment to another country. EF queries and database constraints continue to protect cross-record uniqueness. The Unit of Work still commits each write workflow. No value object or domain event is justified by an additional confirmed rule at this stage.

The currency repository also exposes a named check for whether a numeric code belongs to another currency. Administrative area and locality repositories already expose checks that include soft-deleted records, plus ID construction and localized reads. Language uses identity-based reads and writes. The four translated-name repositories currently inherit generic parent-and-language query operations. Those queries are repeated in application services and remain candidates for named repository operations. Their behavior has not been changed by the country and currency repository work.

## Update and lifecycle semantics

The existing PUT requests act as full updates of the fields they expose. Country update requires alpha-3 code, numeric code, and currency ID. Omitted required strings become invalid through request validation. An omitted or explicit `null` phone code clears it. Currency update requires a numeric code, while an omitted symbol or minor unit becomes `null` and an omitted decimal separator takes its DTO default of `.`. Language update requires both names, while an omitted right-to-left flag becomes `false`. Translated-name update requests require their name fields. These observations describe the current DTOs and mapping, not a new partial-update rule.

`UpdateCountryRequest` contains only country fields. Country name updates have their own endpoint and service. The country update mapping explicitly leaves the `Country.Names` collection unchanged.

Country deletion coordinates descendant administrative area and locality deletion before one Unit of Work save. Language changes refresh the language catalog cache after saving. These operations have different coordination and failure behavior from ordinary field updates. The service keeps their existing public endpoints and internal methods. The confirmed future cross-service deletion protocol is separate from the current delete implementation.

The currency update request contains currency fields only. Its mapping preserves the currency ID and existing translated-name collection. The language update request contains language fields only, and its mapping preserves the language ID. Focused mapping tests protect these boundaries. The current contracts do not combine a currency or language field update with a separate translation edit. Geographic catalog creation and deletion are already distinct internal methods. No additional operation was introduced for them without a confirmed difference in business intent.

## Database and external resource coordination

The language create, update, and delete workflows are the only inspected Reference Data writes that also change an external resource. They save to SQL Server first, then rebuild the language snapshot from the database, write it to Redis, and, when configured, publish a `LanguageCatalogChanged` notification. Other catalog writes use the database only. The service does not call another service as part of these writes. Persons calls Reference Data for reads and existence checks, which are outside these transaction boundaries.

A language write is committed when `SaveChangesAsync` succeeds. `LanguageService` then reads the current database catalog and calls `LanguageCatalogOwner.RefreshAsync`. That method publishes the snapshot to the configured distributed cache, reads it back, updates local memory, and queues a notification. A failed database save prevents refresh. A cache write or readback failure propagates after the database commit, so the HTTP write can fail even though the language change was saved. A broker failure is retried by `CatalogNotificationWorker` up to its in-memory limit; that work is lost on process restart. The worker does not retry failed cache publication.

The current code has no startup or periodic database-to-cache reconciliation worker. A cache miss can reload the database catalog, but an already-present stale distributed snapshot is not repaired by restart alone. Duplicate invalidation notifications only evict local cache entries. SQL Server, the distributed cache, and the broker do not share a transaction. A cross-instance race could still publish an older snapshot after a newer one. Durable repair and delivery guarantees need an approved reliability decision.

## Architecture decisions

| ID | Decision | Status | Reason |
| --- | --- | --- | --- |
| REF-ADR-001 | Keep Reference Data as one logical catalog context within its existing service project. | Proposed | Current catalog workflows share service infrastructure; no requirement establishes another deployment boundary. |
| REF-ADR-002 | Keep EF entities as persistence models and extract only confirmed code and locality reservation rules. | Proposed | Avoid assigning aggregate status based on class names or foreign keys. |
| REF-ADR-003 | Throw `CxException` with conflict status directly from the locality registration rule. | Superseded | The simple existence check and conflict response now live in `LocalityService`; the rule class was removed. |
| REF-ADR-004 | Reconcile the language cache from SQL Server at startup and periodically. | Superseded | The current implementation uses refresh after writes and cache-miss loading; it has no reconciliation worker. Recovery guarantees remain undecided. |
| REF-ADR-005 | Leave translated-name aggregate membership and durable broker delivery undecided. | Deferred | Required consistency and delivery guarantees have not been established. |
| REF-ADR-006 | Limit language IDs to two characters at the create API boundary and in the domain check. | Approved | Explicitly requested to align the DTO with the EF entity limit. |

Proposed entries describe current implementation choices or recommendations. They are not recorded as user-approved architectural decisions.

## Context relationships

| Other context | Observed relationship |
| --- | --- |
| Persons | Calls country and locality existence operations. Address reads request localized locality names. Persons stores the reference IDs in its own records. |
| Shared localization infrastructure | Resolves requested language and distributes or invalidates language catalog cache data. |
| Gateway | Routes requests at solution level. No Reference Data domain ownership is implied. |

The cross-service deletion acknowledgment workflow in `FEATURE_BACKLOG.md` is a confirmed future requirement at the protocol level. Its record scope, delivery contract, and physical-purge mechanics are not yet implemented.

## Open business questions

1. Which catalog types beyond countries and localities participate in the confirmed deletion protocol, which services hold each ID, and what precise reference update must each service make before confirming?
2. May a soft-deleted catalog ID be reused? Current locality creation rejects reuse, while the backlog discusses eventual reuse after coordinated deletion.
3. What should a localized lookup return when the requested translation is absent? Is there a fallback language?
4. Are country-currency and geographic parent relationships historical facts or current catalog assignments that may change freely?
5. Who is authorized to maintain each catalog, beyond the present API authentication rules?

These questions do not imply a change to the current API or persistence model.
