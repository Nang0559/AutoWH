# AutoWH - Code Review

Review date: 2026-12-07
Reviewed branch: master
Review branch: review/hardening-baseline

## Executive summary

The repository is a legacy Windows Forms application targeting .NET Framework 4.7.2 and DevExpress 22.2. The current source should not be treated as production-ready. Several issues can cause data corruption, incorrect warehouse status, runtime failures, or unauthorized database access.

This review is based on the source currently committed to GitHub. A full build and integration test could not be run in this review environment because the project depends on locally installed DevExpress assemblies and external WMS/database infrastructure.

## Critical findings

### 1. Database credentials are committed to source control
- `ChoseEveroimentcs.cs` embeds SQL Server connection strings and privileged credentials.
- `App.config` also contains database credentials and internal server details.
- Anyone able to read the public repository can retrieve committed credentials. Removing them in a later commit does not invalidate the leaked values.

**Required action:** Rotate the exposed SQL Server credential immediately, audit its use, and remove excessive privileges. Move connection strings to a protected deployment configuration or Windows Credential Manager/environment-specific secret store. Use a dedicated least-privilege SQL login; do not run the application as `sa`. Ensure production secrets are not committed again.

### 2. WMS provider implementation is missing from the repository
Several source files instantiate `Sql.WMSPROVIDER`, but the recursive repository tree does not contain a corresponding `WMSPROVIDER.cs` source file. This is a likely compile blocker unless the type is supplied by an external assembly/reference that is not documented in the repository.

**Required action:** identify and document the assembly/source that provides `Sql.WMSPROVIDER`, its Oracle connection configuration, and deployment requirements. Do not replace it with guessed database logic.

### 3. SQL injection and unsafe SQL construction
- `Sql/sqlProvider.cs` builds SQL statements by concatenating table/column names and data values.
- `SaveDataSQLClient` interpolates imported cell values, IP address, station name, and timestamps directly into SQL.
- Other forms build filters from UI values (for example model selection in `View/Frm_MH_INTEM.cs`).

**Required action:** parameterize every value using explicitly named `SqlParameter` instances. Validate identifiers against schema metadata and quote identifiers safely; SQL parameters cannot be used for table or column names.

### 4. Warehouse synchronization can mark stock incorrectly
`LayoutPrint/SynStock.cs`:
- The update query interpolates lot numbers into a `NOT IN` clause.
- It uses `Ma_Hoa` in the update predicate while the WMS result is based on `Lot_No`; these identifiers need a verified business mapping.
- It issues one update per row and does not wrap the full reconciliation in a transaction.
- Location formatting assumes a non-null string of at least eight characters.
- A failure midway can leave the AutoWH stock table partially updated.

**Required action:** confirm the authoritative key and stock-state rules with the warehouse owner. Reconcile using staging/temp tables or a table-valued parameter, execute in one transaction, validate all source rows before writes, and log counts of inserted/updated/unchanged/rejected rows. Do not deploy a rewritten reconciliation until the Lot_No/Ma_Hoa mapping is confirmed.

### 5. Window-function query is invalid or logically incorrect
The CTE query repeated in `SynStock.cs`, `ChartStock.cs`, and `FR_IN_OUT_HIS.cs` filters on `row_num` in the same SELECT level where that alias is defined. SQL Server does not allow that alias in the same-level WHERE clause. The query must rank in one CTE/subquery and filter in an outer query. Its use of event counts to infer current stock also needs validation against the actual WMS event semantics.

### 6. Singleton controls are disposed and then reused
`MainApp.cs` disposes every control in `div_container`, but navigation later reuses static singleton instances such as `ChartStock.intansce`, `SynStock.intansce`, and `FR_IN_OUT_HIS.intansce`. Reusing a disposed WinForms control can cause runtime failures. Navigation should remove/hide controls without disposing cached instances, or create fresh instances and clear the singleton references.

### 7. Wait-form cleanup is not exception-safe
Several UI handlers call `ShowWaitForm()`, perform database/UI work, then call `CloseWaitForm()` without `try/finally`. Exceptions can leave the wait form visible and make the application appear hung. Use a shared safe wrapper or `try/finally`, and display a user-safe error while logging diagnostic details.

## Additional maintainability and reliability findings

- `Sql/sqlProvider.cs` discovers parameters by splitting SQL text on spaces and checking for `@`. This is fragile (repeated parameters, punctuation, multiline SQL, and parameter order) and should be replaced with typed parameter definitions.
- Database helper methods do not consistently set command timeouts, cancellation, or structured error logging.
- `CheckTableIsExsit` and `GetAllColumnInTable` interpolate identifiers without validation.
- Several event handlers in `FR_IN_OUT_HIS.cs` trigger the same database load for multiple overlapping events; this can issue duplicate expensive queries.
- Some code assumes non-null columns, exact DataColumn types, and fixed string lengths. Add schema validation and safe conversion helpers before LINQ projections and substring operations.
- `ImportDataExcel` is unimplemented and should either be implemented with validation or removed from the exposed workflow.
- Build dependencies are not reproducible from the repository: DevExpress references are machine-installed and the project does not document the exact required installer/license/runtime setup.

## Recommended remediation order

1. Rotate leaked database credentials; replace hard-coded connection strings with protected deployment configuration.
2. Restore/document the missing WMS provider and verify all external dependencies.
3. Establish a reproducible build on a Windows runner with the licensed DevExpress 22.2 assemblies.
4. Add automated tests for stock reconciliation and SQL query logic using a non-production database.
5. Fix SQL parameterization and transaction boundaries.
6. Correct and validate the WMS stock-state query with representative inbound/outbound histories.
7. Fix WinForms control lifetime and wait-form exception handling.
8. Add structured logging, operational audit trails, and deployment/runbook documentation.

## Acceptance criteria before production

- No secrets or privileged credentials in the repository or build artifacts.
- Clean Release build on a documented Windows environment.
- Stock reconciliation is repeatable (running twice produces no unintended changes).
- Tests cover inbound-only, outbound-only, balanced, duplicate, null/invalid location, and unknown lot scenarios.
- All reconciliation writes are atomic and auditable.
- Application handles database outages without leaving the UI blocked.
- A rollback/recovery procedure is documented and tested.

## Scope note

This branch contains this review report only. No warehouse reconciliation logic or database credentials were changed because the source does not establish the authoritative WMS schema/key mapping, and an unverified change could corrupt live inventory.
