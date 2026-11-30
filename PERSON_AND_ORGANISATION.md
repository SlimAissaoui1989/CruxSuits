# Person and Organisation technical story

CruxSuits needs to represent both people and legal entities, let people act for the organisations they are authorised to manage, and keep each managed company's customers separate. The Persons service provides the identity model. The account, delegation, customer and deployment designs below are proposals from requirements discovery.

## Current implementation

The Persons service defines an abstract `PersonBase` with a GUID identity, soft-delete support, `DisplayName`, addresses, phones, emails, IBANs and file IDs. Its two subtypes have distinct fields.

| Type | Fields and relationships |
| --- | --- |
| `NaturalPerson` | First and last names, optional birth date, birth locality, gender and nationality, personal identity records, and links to organisation contacts. |
| `Organisation` | Alternate name, `OrganisationTypeId`, organisation contacts and legal identity records. |

`NaturalPersonsController` and `OrganisationsController` provide authenticated list, read, create, update and delete endpoints. `PersonContext` uses SQL Server through the Persons service's `DefaultConnection`. Account-level isolation, organisation selection, delegated grants and the customer relationships below are proposed capabilities.

## Why the identity model uses subtypes

Shared identity and contact fields belong on `PersonBase` because both kinds of record can have a display name, contact details and attachments. A common identity also gives future relationships, such as a company's customer entry, a single reference that can point to either subtype.

`NaturalPerson` holds facts about an individual. `Organisation` holds facts about a legal entity and leaves room for companies, associations and other legal persons through its type. The organisation type can express their differences while they share the same legal identity and contact structure.

| Model | Tradeoff |
| --- | --- |
| Shared base with subtypes | A common identity for references, with subtype-specific validation and fields. Mapping and queries must preserve the subtype. |
| One flat entity | A simple common record shape, with more optional fields and conditional rules to prevent invalid combinations. |
| Separate unrelated entities | Each model can evolve independently. Shared contact handling is duplicated or composed separately, and references that accept either type need an additional mechanism. |

## Proposed logins and delegated access

Each human signs in with an individual login. A person with access to several organisations selects an active organisation context. The server checks account membership, access to the selected organisation and permission for the requested action. The audit trail records the individual actor, the effective account and organisation, the affected record, the action and its timestamp. Grants and revocations should also be attributable to the person who made them.

A delegated grant must satisfy two conditions. The target level must be a strict descendant of the grantor's authorised level in the applicable hierarchy, and the permission set must be a subset of what the grantor holds in that scope. A grant at one company therefore gives no authority over a sibling company. Organisation selection establishes context for an action, and the server evaluates permissions within that context.

The initial administrator bootstrap, who can appoint or remove access managers, what an access manager can delegate, and how downstream grants behave after revocation still need approval.

## Proposed account and customer relationships

A **CruxSuits customer account** is the product's tenancy boundary. It can represent a single company or a group. A **managed organisation** is a company operated within that account. A **company's customer list** is the set of parties that do business with that managed company.

| Model | Tradeoff |
| --- | --- |
| Organisation inheritance | A managed-company or customer subtype is straightforward when the role is permanent. In CruxSuits the same organisation can play different roles in different contexts, so subtype membership cannot express whose customer it is or which account manages it. |
| Global ownership flag | A flag is easy to query. It has no place to express the owning account, company-specific settings or multiple customer relationships. |
| Explicit relationships | Proposed `ManagedOrganisation` links an account to an `Organisation`. Proposed `Customer` links a managed company to a `PersonBase` record. Each relation carries its own scope and fields. |

Scope business records to the account and, where a company owns them, to the managed company. Enforce that scope in lookups and relationship validation. A customer number is local to the managed company, so uniqueness applies within that company's customer list. Store finance settings that apply to a managed company on `ManagedOrganisation` or a related company settings record. Store customer numbers, payment terms and credit limits on the `Customer` relationship. Keep shared legal identity and contact fields on the person or organisation.

For example, the Atlas Group account manages Atlas Retail and Atlas Services. Atlas Retail can assign customer number `C-001` to Samira, a `NaturalPerson`. Atlas Services can assign its own `C-001` to Cedar Association, an `Organisation`. If Samira becomes a customer of both companies, each company has its own customer entry and terms.

## Proposed database layout for hosted and self-hosted deployments

The proposed default is **one shared database per microservice per deployment**, with account and company scope enforced within each service. A hosted database may serve several customer accounts, while a self-hosted database can serve the accounts and companies in that installation. Each service retains its own database under all three options.

| Layout | Access isolation | Independent restore | Group reporting | Operational overhead |
| --- | --- | --- | --- | --- |
| Shared database per service | Logical account and company isolation requires consistent scope checks and constraints. | Restoring a whole database includes every account in it. Restoring one account or company requires a scoped recovery process. | Company data within the service can be queried together under group authorisation. | Fewest databases, migrations and backups to operate. |
| Database per account per service | Physical account boundary. Companies within a group still need logical isolation. | Each account database can be restored independently. A consistent account restore across services needs coordination. | Companies in the same account remain together within a service. Cross-account reporting needs aggregation. | Provisioning, migrations, connections and backups grow with accounts and services. |
| Database per company per service | Physical company boundary. Group access needs explicit routing and authorisation. | A company database can be restored independently. Shared account data and cross-service consistency need coordination. | Group reporting needs aggregation across company databases. | Highest provisioning, migration, backup and monitoring overhead. |

## Decisions awaiting approval

- How the first administrator is established and recovered, and how access managers are appointed, scoped and revoked.
- What defines the delegation hierarchy and when a change to a grantor's authority invalidates grants they issued.
- Whether an organisation can be managed by multiple accounts, and when party records may be shared across account boundaries.
- Whether hosted or self-hosted customers can request dedicated databases, and what account-level and company-level restore guarantees each deployment must meet.
