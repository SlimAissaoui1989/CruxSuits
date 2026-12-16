# Files domain

The Files service owns the lifecycle of an uploaded file, from accepting its content to managing access, changing its storage location, and deleting it.

## Terms

| Term | Meaning |
| --- | --- |
| Uploaded file | A file identified by a stable ID, with metadata and stored content. |
| Metadata | Information about the file, including its description and public or private visibility. |
| Content | The original bytes supplied when the file is uploaded. |
| Storage move | A transfer of the same content between the database and disk. |

## Business rules

- Upload requires non-empty content. [Upload scenarios](../CruxSuits.Services.Tests.Files.BddTests/Features/Files/Scenarios/FileUpload.feature)
- An authorized caller can change the description and visibility. A request to replace the content through the update operation is rejected. [Metadata scenarios](../CruxSuits.Services.Tests.Files.BddTests/Features/Files/Scenarios/FileMetadata.feature)
- A storage move preserves the original bytes and keeps the file downloadable through the appropriate route. [Metadata scenarios](../CruxSuits.Services.Tests.Files.BddTests/Features/Files/Scenarios/FileMetadata.feature)
- Public downloads require a public file. Private downloads use the authorized internal route. [Download scenarios](../CruxSuits.Services.Tests.Files.BddTests/Features/Files/Scenarios/FileDownload.feature)
- Deleting a file removes its database record and stored content. [Deletion scenarios](../CruxSuits.Services.Tests.Files.BddTests/Features/Files/Scenarios/FileDeletion.feature)

## Metadata update pilot

The first workflow to model is changing an uploaded file's description and visibility while preserving its content. The existing metadata scenarios define the expected behavior.

The EF Core `UploadedFile` class represents stored data. The repository handles persistence checks and storage I/O. The application service coordinates the workflow. A separate domain model is a proposed pilot, subject to an architectural decision. It should protect a meaningful business rule without duplicating the entire persistence entity.

## Current implementation

The Files service is one logical context. Its controller, application service, repository, EF Core entity, and transaction interceptors live in the same service project. The individual uploaded file is the candidate consistency boundary. There is currently no separate domain aggregate, value object, domain event, or domain service for Files. `Domain/UploadedFileRules.cs` holds the reusable non-empty content guard. This does not make the EF persistence entity a domain aggregate.

The update request carries description, visibility, and storage location together. The repository applies description and visibility to the existing record and coordinates a storage move when the requested location differs. The request cannot replace content through the HTTP update endpoint. The controller rejects empty uploads, while the repository only rejects null content.

For a database-to-disk move, a durable pending-move row stores the original bytes and destination while the `UploadedFile` row remains database-backed and downloadable. The service writes and verifies the disk copy before a second transaction marks the file disk-backed, clears database content, and removes the pending row. A recovery worker retries pending moves after restart and periodically. The move and delete paths lock the uploaded file and pending row so a concurrent delete cannot be overwritten by a stale move.

Disk-backed uploads, disk-to-database moves, and physical deletion continue to use the existing transaction interceptor and in-memory post-commit operations. Their recovery semantics were not changed by the database-to-disk move work.

## Proposed modeling boundary

The metadata pilot should make permitted changes to an uploaded file explicit while keeping filesystem paths, temporary files, EF tracking, and transaction coordination in infrastructure. Description and visibility are the currently established editable metadata. Original content and identity must remain unchanged by a metadata update. Storage relocation is a distinct operation even if the HTTP API continues to expose it through the same endpoint.

A small `UploadedFile` domain model is a candidate. Its name, state, and persistence mapping require approval before implementation. The current rules do not justify introducing file versions, domain events, specifications, separate domain projects, or new services.

## Open decisions

- Define whether omitted update fields preserve existing values or cause the request to be rejected. The current Boolean fields default to `false` when omitted, which can change visibility or trigger a storage move.
- Define whether callers choose the storage location and whether relocation needs a dedicated API operation.
- Define the required recovery behavior for disk-backed uploads, disk-to-database moves, and deletion after a post-commit filesystem failure or process restart.
- Define the expected outcome of concurrent changes for storage moves other than database-to-disk moves.
- Confirm whether an explicit `null` description clears the existing description.

These decisions are proposed or unresolved. None is approved by this document. No database schema or API contract change is implied.
