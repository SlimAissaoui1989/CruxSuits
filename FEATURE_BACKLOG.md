# CruxSuits Feature Backlog

Use this backlog to capture future features and decide what to develop next. Add ideas as soon as they come up, then refine the items closest to development. Keep one source of truth for status and dependencies. If the team moves tracking to GitHub Issues, copy this template into each feature issue and link the related issues there.

## Workflow

1. **Capture.** Write the user outcome and why it matters. Add a prerequisite if you already know it.
2. **Order.** Review the list weekly or when a prerequisite is completed. Consider user value, urgency, effort, and which work each item unlocks.
3. **Refine.** For the next few items, define a small deliverable and observable acceptance criteria. Link each prerequisite and state what must be working before you can start.
4. **Select.** Pick the highest-value ready item. When a prerequisite is done, check that it provides the behavior you need, then move the dependent item to Ready.
5. **Close.** Mark an item Done after its acceptance criteria are verified and the change is merged. Link the pull request and review any items it unblocks.

Use these statuses: Idea, Blocked, Ready, In progress, Done. A Ready item has clear acceptance criteria and satisfied prerequisites. Use Done to record completed work and preserve links for dependent features.

For the underlying practice of ordering and refining a product backlog, see the [Scrum Guide on the Product Backlog](https://scrumguides.org/scrum-guide.html#product-backlog).

## Feature index

Keep the highest-priority ready items near the top. The address locality picker is an example.

| Feature | Status | Depends on | Next action |
| --- | --- | --- | --- |
| [Coordinate geographic record deletion across services](#coordinate-geographic-record-deletion-across-services) | Idea | Identify every service that stores these IDs and agree how each service updates its references | Inventory consumers and define their cleanup rules |
| [Configure durable consumers for integration events](#configure-durable-consumers-for-integration-events) | Idea | Define each integration event's expected consumers and queue ownership | Design event-to-consumer configuration and topology provisioning |
| [Customize Persons permissions per client account](#customize-persons-permissions-per-client-account) | Blocked | Identities role table and account permissions | Confirm who manages each account's rules and how Persons receives decisions |
| Address locality picker | Blocked | A merged locality lookup API that can filter by country | Verify the API contract and link its PR |
| [Issue user-context service tokens](#issue-user-context-service-tokens) | Idea | Identity microservice development begins | Design authenticated service-to-service token exchange |

## Coordinate geographic record deletion across services

- **Status** — Idea
- **User outcome** — A user can recreate a country, administrative area, or locality with a previously used ID once deletion of the old record is complete.
- **Depends on** — Identify the services that persist geographic IDs and agree how each one replaces or clears references, including when historical records must keep their original meaning.

### Acceptance criteria

- [ ] Soft-deleting a country, administrative area, or locality hides it from active lookups and prevents new references to it.
- [ ] ReferenceDatas durably records a deletion notification for each affected record, including any child records soft-deleted by a cascade. Each service that stores the affected IDs applies its agreed update and confirms completion only after saving it.
- [ ] If a required confirmation is missing or a service fails, the record stays soft-deleted and its ID remains reserved. Notifications can be retried safely, and duplicate or delayed notifications cannot modify references to a recreated record.
- [ ] ReferenceDatas permanently deletes the old record only after every required service has confirmed its update. A user can then create a new record with the same ID, and old references do not resolve to the new record.

## Customize Persons permissions per client account

- **Status** — Blocked
- **User outcome** — Each ERP client account can configure who may create and who may delete person records independently. Employers and clients can both create records when authorized.
- **Business context** — Persons provides the common identity record across the ERP. The same person can be a customer, user, worker, or hold several other roles. These relationships alone do not grant access.
- **Depends on** — Identities defines the role table and owns each account's configurable roles and permission rules. Persons enforces the decision for the caller, active account, requested action, and target at every entry point.
- **Next action** — Confirm who can manage rules, how target restrictions are expressed, and how Persons receives decisions. Keep current API behavior until requirements are approved.

### Acceptance criteria

- [ ] An account can grant creation without deletion and change either permission without deploying code.
- [ ] Tests show the same caller can be allowed in one account and denied in another. Changing one account's rules leaves other accounts unaffected.
- [ ] Every creation and deletion entry point enforces the applicable permission before changing data. Tests cover allowed and denied requests, including people with multiple business roles.
- [ ] Phone and email verification remain separate from authorization. Verification alone never grants permission to create a record.

## Issue user-context service tokens

- **Status** — Idea
- **User outcome** — An authenticated microservice can call another service with a token that preserves the verified current user's identity context.
- **Why it matters** — Destination services can apply both service-to-service policy and user-specific authorization without treating a service credential as arbitrary user authority.
- **Depends on** — Begin Identity microservice development.
- **First deliverable** — Design an endpoint for authenticated microservices to request a new token using verified current user identity.
- **Owner or issue link** —

### Acceptance criteria

- [ ] The design validates both the requesting service and the current user's verified identity.
- [ ] The design binds the issued token to an explicit destination scope and preserves the verified user identity context.
- [ ] Token lifetime and authorization policy are explicitly decided before implementation.
- [ ] The design does not permit arbitrary privilege escalation or allow a service to assert an unverified user identity.
- [ ] Review authenticated request sending in `CatalogCache.GetFromEndpointAsync` as part of designing the Identity flow.

## Configure durable consumers for integration events

- **Status** — Idea
- **User outcome** — Each integration event reaches every configured service consumer, including consumers that were offline when the event was published.
- **Why it matters** — Durable per-consumer queues let services resume event handling after downtime while keeping expected delivery destinations explicit.
- **Depends on** — Define expected consumers for each integration event, including events such as `LanguageDeleted`, and agree how consumer identities map to service deployments.
- **First deliverable** — Design configuration and idempotent provisioning for one durable queue per service and event, bound before publication.
- **Owner or issue link** —

### Acceptance criteria

- [ ] Each integration event has an explicit configurable set of expected consumers.
- [ ] Each configured service and event pair has one stable, durable, non-exclusive, non-auto-delete queue bound to that event before publication.
- [ ] Queue and binding provisioning is idempotent. If required topology cannot be established, the event remains pending for retry.
- [ ] Messages remain persistent so an offline consumer can resume processing after it reconnects.
- [ ] Publisher confirms indicate broker acceptance only; they are not treated as proof that every consumer processed the event.
- [ ] Application-level consumer receipts and completion tracking are handled as a separate future feature.

## Feature template

Copy this block for each feature. Fill in the outcome first and complete the other fields as the item approaches development.

```markdown
### Feature name

- **Status** — Idea
- **User outcome** —
- **Why it matters** —
- **Depends on** — Link the prerequisite and state the condition that unblocks this feature. Write “None” if there is no dependency.
- **First deliverable** —
- **Owner or issue link** —

#### Acceptance criteria

- [ ] Describe an observable result.
- [ ] Describe the expected behavior for an important edge case.

#### Delivery evidence

- Pull request and verification —
```

## Example feature

### Address locality picker

- **Status** — Blocked
- **User outcome** — A user entering an address can select a locality within the chosen country.
- **Why it matters** — Saved addresses use consistent locality records and are easier to validate.
- **Depends on** — The ReferenceDatas locality lookup is merged and verified to return results scoped to a country.
- **First deliverable** — Add locality search and selection to the address form.

#### Acceptance criteria

- [ ] Searching after selecting a country shows only localities in that country.
- [ ] Changing the country clears any previously selected locality.
- [ ] A search with no matches shows an empty state.
