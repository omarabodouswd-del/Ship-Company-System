# Lecture Rules — Databases, Constraints, and Data Integrity

## Database Systems versus File Systems

Storing data in separate files processed by separate programs creates structural problems that a database management system is designed to remove:

- Data redundancy: the same facts are stored in many places, wasting space and inviting contradictions.
- Data inconsistency: copies of the same data disagree because they are updated independently.
- Data isolation: data scattered across files and formats is hard to query as one whole.
- Access anomalies: concurrent additions, updates, and deletions leave files in an inconsistent state without coordination.
- Integrity problems: nothing inside the files enforces the rules of the business; each program must enforce them again by hand.
- Security problems: file-level permissions are coarse and easy to bypass by opening the files directly.
- Atomicity and recovery: a crash in the middle of a multi-file update leaves partial, broken state.
- Concurrent access: multiple users updating the same files at the same time overwrite each other's work.

A database management system centralizes the data, enforces rules once at the storage layer, coordinates concurrent access, and guarantees that operations succeed completely or not at all. The course position is therefore: the database is the single source of truth, and rules belong in the database, not only in application code.

## Constraints

Constraints are the mechanism the database uses to reject invalid data:

- PRIMARY KEY: uniquely identifies every row; implies NOT NULL and a unique index; one per entity.
- FOREIGN KEY: links a row to a row in another entity and guarantees referential validity; the child value must exist in the parent key, and deletion rules (CASCADE, SET NULL, NO ACTION) define what happens to children when a parent is removed.
- NOT NULL: guarantees that a value is always present.
- UNIQUE: guarantees that values in a column or column group never repeat, while still allowing NULL where semantics permit.
- CHECK: guarantees that values satisfy a boolean condition, such as ranges, formats, and cross-column rules.
- DEFAULT: supplies a value when the insert omits one; it is a convenience rule, not a substitute for constraints.

Constraints must be declared in the schema itself so that every client, script, and tool receives the same protection.

## Data Integrity

Data integrity means that the data remains correct, complete, and consistent over its whole life:

- Entity integrity: every row is uniquely identifiable through its primary key.
- Domain integrity: every column holds only values of its permitted type, format, and range.
- Referential integrity: every relationship points at an existing row; no orphan children and no accidental loss of parents.
- User-defined and business integrity: rules of the business, expressed through CHECK constraints, triggers, and stored procedures, are enforced even when applications change.

Integrity that is enforced in the database survives every future application, import, and repair job. Integrity that lives only in one program fails the moment a second program touches the data. The database is the last line of defense and the final authority on valid state.
