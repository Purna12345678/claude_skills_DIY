# Database Design Guide: Basic to Advanced

A learning document about databases, from "what is a table?" to replication, sharding and zero-downtime migrations. It is self-contained and uses generic example domains (online bookstore, library, bank, ride sharing, social feed). SQL is PostgreSQL unless stated; notes mark where MySQL, SQL Server, Oracle or SQLite differ. Numbers given as sizes or timings are rough orders of magnitude for intuition, not benchmarks: always measure on your own data.

## How to use this guide

| Level | Theme | You will be able to |
|---|---|---|
| 1 | Foundations | Read and write basic SQL (joins, aggregates, subqueries, set operations, CASE, time zones) and explain how a query is evaluated |
| 2 | Modelling | Turn requirements into normalised tables with correct keys and constraints; use LATERAL, self-joins and MERGE |
| 3 | Performance fundamentals | Read real query plans (misestimates, bitmap scans, spilling sorts), choose indexes, avoid N+1, paginate correctly (keyset caveats) |
| 4 | Transactions and concurrency | Prevent lost updates, deadlocks and double processing; read isolation transcripts; write retry-safe application code; tune vacuum and bloat |
| 5 | Advanced SQL and design | Use CTEs, windows, JSONB, partitioning (including its rules and operations), safe migrations, multi-tenancy |
| 6 | Distributed and operational | 6A: reason about replication, consensus, consistency, sharding, NoSQL, caching. 6B: run backups, HA, security, monitoring, capacity, and a hands-on operations lab |
| Case studies | Applied | Design inventory, ledgers, feeds, geo lookups, big migrations |
| Trade-off cheat sheet | Reference | Compare the usual either/or decisions at a glance |
| Common mistakes | Reference | Check a design against the 22 most frequent errors |
| Practice exercises | Hands-on | Eleven build-it-yourself tasks with hints |
| Glossary | Reference | Look up a term |
| Recommended study path | Plan | Order the topics over about 12 weeks and find further reading |
| Appendix A | Setup | Create the canonical bookstore schema and seed data that every example uses |

Read in order. Each level ends with a scenario and exercises. Try the exercises on paper before reading the short answers.

**Run every example.** Install PostgreSQL 18 locally (or run it in a container; most examples work on 13 or newer and are tagged "PG >= n" where a newer feature is needed). Create an empty database and run **Appendix A: Canonical schema and seed data** first: every example from Level 1 onwards uses that one schema (`customers`, `books`, `orders`, `order_items`, `accounts` and a few helper tables), and its sample rows match the diagrams. Sections that need extra tables print a short prerequisite block right before the example, and the lab sections generate their own data. Examples that change data are wrapped in `BEGIN ... ROLLBACK` where practical; if you drift, drop the database and rerun Appendix A. Reading SQL is not the same as running it. Sections whose results depend on timing (transactions in 4.12, the operations lab in 6.22) say which outputs were captured from a real run.

**Version tags.** Features that need a recent PostgreSQL carry a note: `PG >= 12` (generated columns, CTE inlining, `REINDEX CONCURRENTLY`), `PG >= 15` (`MERGE`), `PG >= 17` (`MERGE ... RETURNING`, `JSON_TABLE`), `PG >= 18` (B-tree skip scan, virtual generated columns, `uuidv7()`, temporal `WITHOUT OVERLAPS` keys).

---

# Appendix A: Canonical schema and seed data (run this first)

Every example in this guide uses the same small bookstore schema, so each query can be run as written. Create an empty database, connect with `psql` (or any client), and run the script below once. Where a section needs extra tables (a library, a partitioned table, a lab with generated rows) it prints a short prerequisite block right before the example. To reset, drop and recreate the database and run the script again.

Conventions used everywhere: the primary key of a table is `<table singular>_id` (`customer_id`, `book_id`, `order_id`, `account_id`); a foreign key has the same name as the key it points to; the order line quantity is always `quantity`; money is `numeric`; instants are `timestamptz`. The sample rows match the tables in Level 1 (customers 7, 8, 9; orders 101 to 104). Tested on PostgreSQL 18; it also runs on PostgreSQL 13 or newer (version-specific examples are tagged "PG >= n" where they appear).

```
categories <---- books <---- order_items ----> orders ----> customers
 (self FK:         |  (PK: order_id, book_id)
  parent_id)       +-- category_id (nullable FK)

 stand-alone helper tables:  accounts, page_views, processed_events, jobs, outbox
```

```sql
CREATE TABLE categories (
    category_id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name        text NOT NULL,
    parent_id   bigint REFERENCES categories (category_id)
);

CREATE TABLE customers (
    customer_id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    email       text NOT NULL CONSTRAINT customers_email_key UNIQUE,
    name        text NOT NULL,
    phone       text                                   -- nullable on purpose
);

CREATE TABLE books (
    book_id     bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    title       text NOT NULL,
    price       numeric(8,2) NOT NULL CHECK (price >= 0),
    stock       integer NOT NULL DEFAULT 0 CHECK (stock >= 0),
    category_id bigint REFERENCES categories (category_id),
    sales_count integer NOT NULL DEFAULT 0,
    blurb       text,
    updated_at  timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE orders (
    order_id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    customer_id bigint NOT NULL REFERENCES customers (customer_id),
    placed_at   timestamptz NOT NULL DEFAULT now(),
    status      text NOT NULL DEFAULT 'pending'
                CHECK (status IN ('pending','paid','shipped','cancelled')),
    total       numeric(10,2) NOT NULL DEFAULT 0 CHECK (total >= 0)
);

CREATE TABLE order_items (
    order_id   bigint  NOT NULL REFERENCES orders (order_id) ON DELETE CASCADE,
    book_id    bigint  NOT NULL REFERENCES books (book_id),
    quantity   integer NOT NULL CHECK (quantity > 0),
    unit_price numeric(8,2) NOT NULL,
    PRIMARY KEY (order_id, book_id)
);

CREATE TABLE accounts (
    account_id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    owner      text NOT NULL,
    balance    numeric(14,2) NOT NULL DEFAULT 0 CHECK (balance >= 0)
);

CREATE TABLE page_views (
    page_id bigint NOT NULL,
    day     date   NOT NULL,
    views   bigint NOT NULL DEFAULT 0,
    PRIMARY KEY (page_id, day)
);

CREATE TABLE processed_events (
    event_id     text PRIMARY KEY,
    processed_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE jobs (
    job_id      bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    status      text NOT NULL DEFAULT 'queued' CHECK (status IN ('queued','running','done')),
    payload     jsonb NOT NULL DEFAULT '{}',
    started_at  timestamptz
);

CREATE TABLE outbox (
    id           bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    event_id     uuid NOT NULL DEFAULT gen_random_uuid(),
    topic        text NOT NULL,
    payload      jsonb NOT NULL,
    created_at   timestamptz NOT NULL DEFAULT now(),
    published_at timestamptz
);

-- Seed data (the sample rows used in Level 1)
INSERT INTO categories (category_id, name, parent_id) OVERRIDING SYSTEM VALUE VALUES
    (1, 'Books', NULL), (2, 'Programming', 1), (3, 'Fiction', 1), (4, 'Databases', 2), (5, 'Web', 2);

INSERT INTO customers (customer_id, email, name, phone) OVERRIDING SYSTEM VALUE VALUES
    (7, 'asha@example.com', 'Asha', '555-0107'),
    (8, 'ben@example.com',  'Ben',  NULL),
    (9, 'chen@example.com', 'Chen', '555-0109');

INSERT INTO books (book_id, title, price, stock, category_id, sales_count, blurb) OVERRIDING SYSTEM VALUE VALUES
    (1, 'The Pragmatic Programmer', 39.50, 12, 2, 120, 'Practical advice for working programmers'),
    (2, 'Database Internals',       54.00,  3, 4,  80, 'A guide to storage engines, the query plan and distributed systems'),
    (3, 'Clean Code',               35.00,  0, 2, 200, 'Writing readable code');

INSERT INTO orders (order_id, customer_id, placed_at, status, total) OVERRIDING SYSTEM VALUE VALUES
    (101, 7, '2026-01-02 10:00+00', 'paid',      74.50),
    (102, 7, '2026-01-09 11:30+00', 'shipped',   35.00),
    (103, 9, '2026-01-05 09:15+00', 'paid',      54.00),
    (104, 9, '2026-03-01 16:45+00', 'cancelled', 39.50);

INSERT INTO order_items (order_id, book_id, quantity, unit_price) VALUES
    (101, 1, 1, 39.50), (101, 3, 1, 35.00), (102, 3, 1, 35.00), (103, 2, 1, 54.00), (104, 1, 1, 39.50);

INSERT INTO accounts (account_id, owner, balance) OVERRIDING SYSTEM VALUE VALUES (1, 'Alice', 100.00), (2, 'Bob', 50.00);
INSERT INTO jobs (payload) SELECT jsonb_build_object('n', g) FROM generate_series(1, 5) g;

-- Let identity columns continue after the explicit ids
ALTER TABLE categories ALTER COLUMN category_id RESTART WITH 6;
ALTER TABLE customers  ALTER COLUMN customer_id RESTART WITH 10;
ALTER TABLE books      ALTER COLUMN book_id     RESTART WITH 4;
ALTER TABLE orders     ALTER COLUMN order_id    RESTART WITH 105;
ALTER TABLE accounts   ALTER COLUMN account_id  RESTART WITH 3;
```

Notes: the seed rows are inserted with `OVERRIDING SYSTEM VALUE` so their ids match the diagrams, and the final `ALTER ... RESTART WITH` lines let the identity columns continue after them (without that, the next insert would collide with id 7, 101 and so on). `customers.phone` is nullable on purpose (NULL examples in 1.5), and `orders.total` is a stored copy of the sum of the order lines (a deliberate denormalisation, 2.6) that the application keeps in step. Checks you can run after loading:

```sql
SELECT (SELECT count(*) FROM customers) AS customers, (SELECT count(*) FROM books) AS books,
       (SELECT count(*) FROM orders) AS orders, (SELECT count(*) FROM order_items) AS order_items;
-- 3 | 3 | 4 | 5
SELECT o.order_id FROM orders o JOIN order_items i USING (order_id)
GROUP BY o.order_id, o.total HAVING sum(i.quantity * i.unit_price) <> o.total;   -- no rows: totals agree
```

Exercises: (1) Why is `orders.total` not a violation of 3NF in this schema? (2) Why must the seed insert use `OVERRIDING SYSTEM VALUE`? Answers: (1) It is a derived, intentionally stored copy (2.6), kept consistent by the application or a trigger and verifiable with the check above; strictly it is denormalised. (2) The id columns are `GENERATED ALWAYS`, which rejects explicit values unless you override it deliberately.

---

# Level 1: Foundations

## 1.1 What is a database?

A **database** is an organised collection of data that survives restarts, can be queried efficiently, and can be shared safely by many users at once. A **DBMS** (database management system) is the software that does this: PostgreSQL, MySQL, SQL Server, Oracle, SQLite, MongoDB, Redis and so on.

A DBMS gives you more than a file would:

| Capability | Why a plain file cannot do it well |
|---|---|
| Durability | Data is not lost on crash (write-ahead log, see Level 4) |
| Concurrency | Many readers and writers without corrupting each other |
| Querying | Find rows by any column quickly (indexes) |
| Integrity | Rules (keys, types, constraints) enforced centrally |
| Security | Users, roles, permissions |
| Recovery | Backups, point-in-time restore |

```
+--------------+   SQL text    +-----------------------------+   files    +--------+
| Application  | ------------> | DBMS                        | ---------> |  Disk  |
| (any lang.)  | <------------ |  parser -> planner ->       | <--------- |        |
+--------------+   result rows |  executor -> storage engine |            +--------+
                               +-----------------------------+
```

## 1.2 Relational vs non-relational (overview)

| | Relational (SQL) | Non-relational (NoSQL) |
|---|---|---|
| Model | Tables of rows and columns, linked by keys | Key-value, documents, wide-column, graph, ... |
| Schema | Defined up front, enforced | Often flexible or enforced by the application |
| Query | SQL, joins, aggregates | Engine-specific APIs; joins limited or absent |
| Consistency | Strong, ACID transactions are the norm | Varies; many trade it for scale or latency |
| Best at | Structured data with relationships, reporting | Huge scale, simple access patterns, special shapes |

"NoSQL" is a family, not one thing. Level 6 compares the families. A good default: start relational; move a specific workload elsewhere only when you can name the reason.

## 1.3 Tables, rows, columns

A **table** holds one kind of thing. A **row** is one instance. A **column** is one attribute with a fixed type.

```
books
+---------+----------------------------+--------+-------+
| book_id | title                      | price  | stock |   <- columns (header)
+---------+----------------------------+--------+-------+
|    1    | The Pragmatic Programmer   |  39.50 |  12   |   <- row
|    2    | Database Internals         |  54.00 |   3   |   <- row
|    3    | Clean Code                 |  35.00 |   0   |   <- row
+---------+----------------------------+--------+-------+
```

```sql
-- Excerpt of the canonical definition in Appendix A (do not run it separately: Appendix A also adds
-- category_id, sales_count, blurb and updated_at, used from Level 5 on). identity = the database numbers the rows.
CREATE TABLE books (
    book_id  bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    title    text           NOT NULL,
    price    numeric(8,2)   NOT NULL CHECK (price >= 0),
    stock    integer        NOT NULL DEFAULT 0 CHECK (stock >= 0)
    -- ... category_id, sales_count, blurb, updated_at (Appendix A)
);
```

## 1.4 Data types

Choose the narrowest type that is correct. Types are a form of validation.

| Need | PostgreSQL type | Notes |
|---|---|---|
| Whole numbers | `smallint`, `integer`, `bigint` | 2, 4, 8 bytes. `integer` tops out near 2.1 billion |
| Exact decimals (money) | `numeric(p,s)` | Never use `float` for money; binary floats cannot represent 0.10 exactly |
| Approximate decimals | `real`, `double precision` | Fine for measurements |
| Text | `text`, `varchar(n)` | In PostgreSQL both perform the same; `text` plus a CHECK is common. MySQL differs: row-size and index limits matter |
| True/false | `boolean` | MySQL uses `tinyint(1)`; SQL Server uses `bit` |
| Dates | `date`, `time`, `timestamp`, `timestamptz` | Prefer `timestamptz` (stored as UTC instant) for events |
| Unique ids | `uuid` | 16 bytes |
| Semi-structured | `jsonb` | Level 5 |
| Enumerations | `enum` types or a lookup table or `text` + CHECK | Lookup tables are easiest to change |
| Arrays, ranges, geo | `int[]`, `daterange`, PostGIS `geometry` | PostgreSQL specific |

Rule: store instants in UTC with `timestamptz`; convert to local time only for display.

## 1.5 Primary keys and NULL

A **primary key** (PK) uniquely identifies a row. It is `UNIQUE` and `NOT NULL`, and the table has at most one. It can be one column or several (composite).

**NULL** means "unknown or not applicable". It is not zero and not an empty string. NULL follows three-valued logic: comparisons with NULL give neither true nor false but UNKNOWN, and `WHERE` keeps only rows where the condition is TRUE.

| Expression | Result |
|---|---|
| `NULL = NULL` | NULL (unknown), not true |
| `x = NULL` | NULL, never true; write `x IS NULL` |
| `NULL AND false` | false |
| `NULL OR true` | true |
| `1 + NULL` | NULL |
| `COUNT(col)` | skips NULLs; `COUNT(*)` counts rows |
| `NOT IN (1, NULL)` | never true: a classic trap, use `NOT EXISTS` |

```sql
SELECT * FROM customers WHERE phone IS NULL;                      -- correct (Ben has no phone)
SELECT name, coalesce(phone, 'n/a') FROM customers;               -- default for NULL
SELECT * FROM customers WHERE phone IS DISTINCT FROM '555-0107';  -- NULL-safe inequality: Ben is included
```

## 1.6 Basic SQL

Sample data used below:

```
books                                   orders
+---------+-----------------+-------+   +----------+-------------+--------+------------+
| book_id | title           | price |   | order_id | customer_id | total  | status     |
+---------+-----------------+-------+   +----------+-------------+--------+------------+
|   1     | Pragmatic Prog. | 39.50 |   |   101    |     7       |  74.50 | paid       |
|   2     | DB Internals    | 54.00 |   |   102    |     7       |  35.00 | shipped    |
|   3     | Clean Code      | 35.00 |   |   103    |     9       |  54.00 | paid       |
+---------+-----------------+-------+   |   104    |     9       |  39.50 | cancelled  |
                                        +----------+-------------+--------+------------+
```

```sql
BEGIN;                                   -- experiment safely: the ROLLBACK at the end undoes everything
-- Create (book_id is generated by the database, so it is not listed)
INSERT INTO books (title, price) VALUES ('Refactoring', 47.00);

-- Read
SELECT title, price FROM books WHERE price < 50 ORDER BY price DESC LIMIT 2;   -- Refactoring 47.00, The Pragmatic Programmer 39.50

-- Update (always check the WHERE!)
UPDATE books SET price = price * 0.9 WHERE book_id = 2;                        -- 54.00 becomes 48.60

-- Delete
DELETE FROM books WHERE title = 'Refactoring';
ROLLBACK;
```

Useful predicates: `=`, `<>`, `<`, `BETWEEN a AND b`, `IN (...)`, `LIKE 'Cl%'` (`ILIKE` is case-insensitive in PostgreSQL), `IS NULL`, `AND`, `OR`, `NOT`.

Tip: run `UPDATE`/`DELETE` inside a transaction first (`BEGIN; ... ; SELECT ...; ROLLBACK;`) when working on real data.

### Aggregates, GROUP BY, HAVING

```sql
SELECT count(*) AS n, sum(total) AS revenue, avg(total) AS avg_order
FROM orders WHERE status <> 'cancelled';
-- n=3, revenue=163.50, avg_order=54.50

SELECT customer_id, count(*) AS orders, sum(total) AS spent
FROM orders
WHERE status <> 'cancelled'        -- filters ROWS before grouping
GROUP BY customer_id
HAVING sum(total) > 60             -- filters GROUPS after aggregating
ORDER BY spent DESC;
```

```
rows after WHERE:           groups:                    after HAVING (>60):
 7 | 74.50                   7 -> 74.50 + 35.00=109.50   7 | 2 | 109.50
 7 | 35.00        ------>    9 -> 54.00                  (9 removed: 54 <= 60)
 9 | 54.00
```

Every selected column must be either in `GROUP BY` or inside an aggregate.

## 1.7 How SQL executes (logical order)

You write SELECT first, but the database conceptually evaluates it last. This explains many errors, such as why you cannot use a SELECT alias in WHERE.

```
 Written order        Logical evaluation order
 -------------        ------------------------
 SELECT  ...          1. FROM / JOIN    build the working row set
 FROM    ...          2. WHERE          filter rows
 WHERE   ...          3. GROUP BY       form groups
 GROUP BY ...         4. HAVING         filter groups
 HAVING  ...          5. SELECT         compute expressions, aliases, windows
 ORDER BY ...         6. DISTINCT
 LIMIT   ...          7. ORDER BY       (can use aliases)
                      8. LIMIT / OFFSET
```

The physical plan may differ (the planner reorders for speed), but results must match this logical meaning.

## 1.8 Subqueries

A **subquery** is a SELECT inside another statement. Four shapes cover almost every case:

| Shape | Returns | Where it is used |
|---|---|---|
| Scalar subquery | One value (one row, one column) | Anywhere an expression is allowed |
| `IN (subquery)` | A list of values | Membership test in `WHERE` |
| `EXISTS (subquery)` | true or false | Semi-join: "is there at least one matching row?" |
| Derived table (in `FROM`) | A whole result set | Treat a query as a temporary table |

A **correlated** subquery refers to a column of the outer query, so conceptually it runs once per outer row; the planner often turns it into a join.

```
 outer row (order 101, customer 7) ---> inner query runs with customer_id = 7 ---> avg = 54.75
 outer row (order 103, customer 9) ---> inner query runs with customer_id = 9 ---> avg = 46.75
```

```sql
-- Scalar: books priced above the average price
SELECT title, price FROM books WHERE price > (SELECT avg(price) FROM books);
-- Database Internals | 54.00

-- IN: customers with at least one paid order
SELECT name FROM customers WHERE customer_id IN (SELECT customer_id FROM orders WHERE status = 'paid');
-- Asha, Chen

-- EXISTS: customers with a shipped order (stops at the first match)
SELECT name FROM customers c
WHERE EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.customer_id AND o.status = 'shipped');
-- Asha

-- Correlated scalar: each order next to its customer's average order
SELECT o.order_id, o.total,
       (SELECT round(avg(o2.total), 2) FROM orders o2 WHERE o2.customer_id = o.customer_id) AS customer_avg
FROM orders o ORDER BY o.order_id;
-- 101 | 74.50 | 54.75    102 | 35.00 | 54.75    103 | 54.00 | 46.75    104 | 39.50 | 46.75

-- Derived table: statuses that occur more than once
SELECT status, n FROM (SELECT status, count(*) AS n FROM orders GROUP BY status) s WHERE n > 1;
-- paid | 2
```

The NULL trap from 1.5 in practice: `NOT IN` returns nothing as soon as the subquery yields one NULL, while `NOT EXISTS` behaves as expected.

```sql
SELECT name FROM customers WHERE customer_id NOT IN (SELECT customer_id FROM orders);                 -- Ben
SELECT 1 WHERE 1 NOT IN (2, NULL);                                                                     -- no rows: UNKNOWN, not true
SELECT name FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.customer_id);  -- Ben (always safe)
```

Use `EXISTS`/`NOT EXISTS` for presence tests, a join when you need columns from both sides, and a scalar subquery sparingly (a correlated one in the select list can mean one extra lookup per row).

## 1.9 Set operations, DISTINCT, DISTINCT ON and CASE

**Set operations** combine whole result sets that have the same number and types of columns.

| Operator | Result | Duplicates |
|---|---|---|
| `UNION` | Rows in either query | Removed |
| `UNION ALL` | Rows in either query | Kept (faster: no sort or hash) |
| `INTERSECT` | Rows in both | Removed |
| `EXCEPT` | Rows in the first but not the second | Removed |

```
 paid customers   {7, 9}            UNION      {7, 9}
 cancelled        {9}               INTERSECT  {9}
                                    EXCEPT     {7}    (paid minus cancelled)
```

```sql
SELECT customer_id FROM orders WHERE status = 'paid'
UNION SELECT customer_id FROM orders WHERE status = 'cancelled' ORDER BY 1;     -- 7, 9
SELECT customer_id FROM orders WHERE status = 'paid'
UNION ALL SELECT customer_id FROM orders WHERE status = 'cancelled' ORDER BY 1; -- 7, 9, 9
SELECT customer_id FROM orders WHERE status = 'paid'
INTERSECT SELECT customer_id FROM orders WHERE status = 'cancelled';             -- 9
SELECT customer_id FROM customers EXCEPT SELECT customer_id FROM orders;         -- 8 (never ordered)
```

**DISTINCT** removes duplicate rows from the result. **DISTINCT ON (expr)** is a PostgreSQL feature that keeps the first row of each group according to `ORDER BY`: the shortest way to write "latest order per customer".

```sql
SELECT DISTINCT customer_id FROM orders ORDER BY 1;                              -- 7, 9
SELECT DISTINCT ON (customer_id) customer_id, order_id, placed_at
FROM orders ORDER BY customer_id, placed_at DESC;                                -- 7: order 102, 9: order 104
```

`DISTINCT` used to hide duplicates from a bad join is a smell: fix the join. **CASE** is SQL's conditional expression; with aggregates it pivots rows into columns (`FILTER` is the PostgreSQL shorthand).

```sql
SELECT title, stock,
       CASE WHEN stock = 0 THEN 'sold out' WHEN stock < 5 THEN 'low' ELSE 'ok' END AS availability
FROM books ORDER BY book_id;                      -- ok / low / sold out

SELECT sum(total) FILTER (WHERE status = 'paid') AS paid,
       sum(CASE WHEN status = 'cancelled' THEN total ELSE 0 END) AS cancelled
FROM orders;                                       -- 128.50 | 39.50
```

## 1.10 Dates, time zones: timestamptz versus timestamp

| Type | Stores | Meaning |
|---|---|---|
| `timestamptz` | A single instant (internally UTC) | "This moment in the world"; displayed in the session's `TimeZone` |
| `timestamp` (without time zone) | A calendar date and wall-clock reading, no zone | "12:00 on the wall", ambiguous across zones |
| `date`, `time`, `interval` | A calendar day, a clock time, a duration | |

```
 One instant: 2026-03-01 12:00 UTC
   session TimeZone = UTC            shows  2026-03-01 12:00:00+00
   session TimeZone = Asia/Kolkata   shows  2026-03-01 17:30:00+05:30     (same instant)
   session TimeZone = America/New_York shows 2026-03-01 07:00:00-05:00
```

```sql
SET timezone = 'UTC';
SELECT '2026-03-01 12:00:00+00'::timestamptz AS utc_instant, timestamp '2026-03-01 12:00:00' AS wall_clock;
SET timezone = 'Asia/Kolkata';
SELECT '2026-03-01 12:00:00+00'::timestamptz;      -- 2026-03-01 17:30:00+05:30  (same instant, shown locally)
SELECT '2026-03-01 12:00:00'::timestamptz;         -- 2026-03-01 12:00:00+05:30  (no offset typed: the SESSION zone is assumed)
SELECT '2026-03-01 12:00:00+00'::timestamptz AT TIME ZONE 'America/New_York';   -- 2026-03-01 07:00:00 (a plain timestamp)
```

`AT TIME ZONE` flips between the two types: applied to a `timestamptz` it yields the wall-clock `timestamp` in that zone; applied to a `timestamp` it interprets it as wall-clock in that zone and yields a `timestamptz`. Two practical rules: store `timestamptz`, and group "per day" in the zone the business means.

```sql
SELECT (placed_at AT TIME ZONE 'Asia/Kolkata')::date AS local_day, count(*) FROM orders GROUP BY 1 ORDER BY 1;
```

Daylight-saving arithmetic: `+ interval '1 day'` means "same wall clock tomorrow", `+ interval '24 hours'` means exactly 24 hours elapsed. They differ across a DST change.

```sql
SET timezone = 'America/New_York';
SELECT '2026-03-07 12:00'::timestamptz + interval '1 day'   AS plus_1_day,     -- 2026-03-08 12:00:00-04
       '2026-03-07 12:00'::timestamptz + interval '24 hours' AS plus_24_hours;  -- 2026-03-08 13:00:00-04
```

(The United States switched to daylight time on 2026-03-08, so the day was 23 hours long.) Also available: `date_trunc('month', ts)`, `extract(dow FROM ts)`, `age(a, b)`, `generate_series(start, stop, interval)` for calendar tables.

## Level 1 extra exercises (1.8 to 1.10)

1. Which customers have no orders, written with `NOT EXISTS`? Why not `NOT IN`?
2. Write "the most expensive order of each customer" with `DISTINCT ON`.
3. A report groups orders by `placed_at::date` on a server whose `TimeZone` is `UTC`, but the shop is in Kolkata. What goes wrong?

Answers: (1) `SELECT name FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.customer_id)`; `NOT IN` returns nothing if the subquery produces a NULL. (2) `SELECT DISTINCT ON (customer_id) customer_id, order_id, total FROM orders ORDER BY customer_id, total DESC`. (3) The cast uses the session zone, so orders placed between 00:00 and 05:30 Kolkata time land on the previous UTC day; convert first: `(placed_at AT TIME ZONE 'Asia/Kolkata')::date`.

## Level 1 scenario: first report for a bookstore

Question: "Which customers spent more than 50 on non-cancelled orders, and how many orders did each place?" Using the sample data: filter out cancelled (WHERE), group per customer, sum, keep groups above 50 (HAVING). Customer 7 spent 109.50 over 2 orders; customer 9 spent 54.00 over 1 order (the cancelled 39.50 does not count).

```sql
SELECT customer_id, count(*) AS orders, sum(total) AS spent
FROM orders WHERE status <> 'cancelled'
GROUP BY customer_id HAVING sum(total) > 50 ORDER BY spent DESC;
```

## Level 1 exercises

1. Why does `WHERE price = NULL` return no rows even if prices are NULL?
2. What is the difference between `WHERE` and `HAVING`?
3. Why is `numeric(10,2)` preferred over `double precision` for prices?
4. `SELECT count(*), count(phone) FROM customers;` returns 3 and 2. What does that tell you?
5. Can you write `SELECT price * 2 AS p2 FROM books WHERE p2 > 10`? Why?

Answers: (1) Comparison with NULL is UNKNOWN; use `IS NULL`. (2) WHERE filters rows before grouping, HAVING filters aggregated groups. (3) Floats are binary approximations (0.1 + 0.2 is not exactly 0.3); numeric is exact. (4) One row has a NULL phone: `count(*)` counts rows, `count(column)` skips NULLs. (5) No: aliases are created in step 5 but WHERE runs in step 2; repeat the expression or use a subquery.

---

# Level 2: Modelling

## 2.1 Entities and relationships

An **entity** is a thing you store (customer, book, order). A **relationship** links entities. Cardinality describes how many of each side:

| Type | Meaning | Bookstore example | Implementation |
|---|---|---|---|
| 1:1 | One to one | customer and their login profile | FK with UNIQUE, or same PK |
| 1:N | One to many | customer has many orders | FK on the "many" side |
| M:N | Many to many | orders contain many books; a book is in many orders | Junction (link) table |

```
ER diagram (crow's foot style in ASCII)

 +-----------+ 1          N +-----------+ 1          N +--------------+ N          1 +---------+
 | customers |-------------<| orders    |-------------<| order_items  |>-------------| books   |
 +-----------+              +-----------+              +--------------+              +---------+
 | customer_id PK           | order_id PK              | order_id  PK,FK              | book_id PK
 | email UNIQUE             | customer_id FK           | book_id   PK,FK              | title
 | name                     | placed_at                | quantity                     | price
 +-----------+              | status                   | unit_price                   +---------+
                            +-----------+              +--------------+
```

`order_items` is the **junction table** for the M:N between orders and books. It often carries its own data (`quantity`, `unit_price`): the price at the time of purchase must be copied, because the book's price changes later.

These are the same definitions as Appendix A (shown here to read, not to run again; `books` is the table from 1.3). The email constraint is named explicitly because 2.9 replaces it.

```sql
CREATE TABLE customers (
    customer_id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    email       text NOT NULL CONSTRAINT customers_email_key UNIQUE,
    name        text NOT NULL,
    phone       text                                   -- nullable on purpose
);

CREATE TABLE orders (
    order_id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    customer_id bigint NOT NULL REFERENCES customers (customer_id),
    placed_at   timestamptz NOT NULL DEFAULT now(),
    status      text NOT NULL DEFAULT 'pending'
                CHECK (status IN ('pending','paid','shipped','cancelled')),
    total       numeric(10,2) NOT NULL DEFAULT 0 CHECK (total >= 0)   -- stored copy of the line total (2.6)
);

CREATE TABLE order_items (
    order_id   bigint  NOT NULL REFERENCES orders (order_id) ON DELETE CASCADE,
    book_id    bigint  NOT NULL REFERENCES books (book_id),
    quantity   integer NOT NULL CHECK (quantity > 0),
    unit_price numeric(8,2) NOT NULL,
    PRIMARY KEY (order_id, book_id)          -- composite PK: one line per book per order
);
```

## 2.2 Foreign keys and referential actions

A **foreign key** (FK) says "this value must exist in that other table". It prevents orphans. Referential actions decide what happens when the parent row is deleted or its key changes.

| Action | On parent delete | Use when |
|---|---|---|
| `NO ACTION` (default) | Error at end of statement | You want a safe default |
| `RESTRICT` | Error immediately | Must not delete a parent that has children (customer with orders) |
| `CASCADE` | Delete children too | Children are meaningless alone (order lines of a deleted order) |
| `SET NULL` | Child FK becomes NULL (column must be nullable) | Optional link (book's `publisher_id`) |
| `SET DEFAULT` | Child FK becomes default | Rare |

```
DELETE customer 7          RESTRICT: error, orders exist
   |
   +--> orders (7)         CASCADE: orders deleted -> their order_items deleted too
                           SET NULL: orders.customer_id = NULL (needs nullable column)
```

Warnings: CASCADE chains can delete far more than expected, so use them deliberately. **PostgreSQL does not automatically index the FK column** on the child table; create that index yourself, because joins and parent deletes scan it (MySQL InnoDB does create one automatically).

```sql
CREATE INDEX idx_orders_customer_id ON orders (customer_id);
```

## 2.3 Join types

A join combines rows of two tables on a condition. This is a separate **toy dataset** (tables `demo_customers` and `demo_orders`, created below) so it can show a guest order with no customer; the canonical `orders.customer_id` is `NOT NULL`, so Appendix A has no such row.

```
demo_customers             demo_orders
+-------------+-------+    +----------+-------------+
| customer_id | name  |    | order_id | customer_id |
+-------------+-------+    +----------+-------------+
| 7           | Asha  |    | 101      | 7           |
| 8           | Ben   |    | 102      | 7           |
| 9           | Chen  |    | 103      | 9           |
+-------------+-------+    | 104      | NULL        |  (guest checkout)
                           +----------+-------------+
```

```sql
CREATE TABLE demo_customers (customer_id int PRIMARY KEY, name text);
CREATE TABLE demo_orders (order_id int PRIMARY KEY, customer_id int);
INSERT INTO demo_customers VALUES (7, 'Asha'), (8, 'Ben'), (9, 'Chen');
INSERT INTO demo_orders VALUES (101, 7), (102, 7), (103, 9), (104, NULL);
```

```
INNER JOIN         only matches on both sides
   A (  ( A∩B )  ) B       -> Asha-101, Asha-102, Chen-103

LEFT JOIN          all of A, matches from B (NULL if none)
   ( A (A∩B) ) B           -> + Ben-NULL

RIGHT JOIN         all of B, matches from A
   A ( (A∩B) B  )          -> + NULL-104

FULL OUTER JOIN    everything from both
   ( A (A∩B) B )           -> Ben-NULL and NULL-104 both appear

CROSS JOIN         every A paired with every B (3 x 4 = 12 rows)
```

```sql
SELECT c.name, o.order_id
FROM demo_customers c
LEFT JOIN demo_orders o ON o.customer_id = c.customer_id;   -- Ben appears with NULL order_id

-- Customers with NO orders (anti-join):
SELECT c.* FROM demo_customers c
WHERE NOT EXISTS (SELECT 1 FROM demo_orders o WHERE o.customer_id = c.customer_id);

-- Semi-join: customers with at least one order (no duplicates):
SELECT c.* FROM demo_customers c
WHERE EXISTS (SELECT 1 FROM demo_orders o WHERE o.customer_id = c.customer_id);
```

Other forms: **self join** (an employee table joined to itself for manager; a worked example is in 2.10), **`USING (col)`**, **`LATERAL`** (a subquery that may refer to preceding tables, handy for "top 3 per group"; also 2.10). Pitfall: a filter on the right table in `WHERE` after a LEFT JOIN turns it into an inner join; put it in the `ON` clause instead.

## 2.4 Constraints

Constraints put rules in the database so no application bug can break them.

| Constraint | Meaning | Example |
|---|---|---|
| `NOT NULL` | Value required | `email text NOT NULL` |
| `UNIQUE` | No duplicates (NULLs are allowed and distinct in PostgreSQL; `NULLS NOT DISTINCT` in 15+) | `UNIQUE (email)` |
| `CHECK` | Boolean rule on the row | `CHECK (end_date >= start_date)` |
| `PRIMARY KEY` | UNIQUE + NOT NULL | |
| `FOREIGN KEY` | Must reference an existing parent | |
| `EXCLUDE` (PostgreSQL) | No two rows may "overlap" | no double-booked room |

```sql
CREATE EXTENSION IF NOT EXISTS btree_gist;
CREATE TABLE room_bookings (
    room_id int  NOT NULL,
    during  tstzrange NOT NULL,
    EXCLUDE USING gist (room_id WITH =, during WITH &&)   -- same room, overlapping time: rejected
);
```

Principle: enforce invariants as close to the data as possible. Application validation gives friendly messages; constraints give guarantees.

## 2.5 Normalisation

**Normalisation** removes redundancy so each fact is stored once, preventing update, insert and delete anomalies.

A **functional dependency** `A -> B` means: knowing A determines B (`book_id -> title`).

Worked example. A single messy table:

```
orders_flat (BEFORE)
+----------+------------+---------------+------------------------+------------------+
| order_id | cust_email | cust_city     | books                  | author_country   |
+----------+------------+---------------+------------------------+------------------+
| 101      | a@x.com    | Pune          | "SQL Basics, Indexing" | "IN, US"         |
| 102      | a@x.com    | Pune          | "Indexing"             | "US"             |
+----------+------------+---------------+------------------------+------------------+
```

Problems: lists in one cell; the customer's city repeated (change it and you must edit many rows: update anomaly).

| Normal form | Rule | Fix in the example |
|---|---|---|
| 1NF | Atomic values, no repeating groups, each row identifiable | One row per (order, book): split the "books" list into rows |
| 2NF | 1NF + no non-key column depends on only part of a composite key | Key is (order_id, book_id); `title` depends only on `book_id`, so move it to `books`; `cust_email` depends only on `order_id`, so move it to `orders` |
| 3NF | 2NF + no non-key column depends on another non-key column (transitive) | `cust_city` depends on `cust_email`, not on the order, so move it to `customers` |
| BCNF | Every determinant is a candidate key (a **candidate key** is a minimal set of columns that uniquely identifies a row; the primary key is the one you chose) | Matters when a table has overlapping candidate keys (see below) |

```
AFTER (3NF)
customers(customer_id PK, email UNIQUE, city)
books(book_id PK, title, author_id FK)
authors(author_id PK, name, country)
orders(order_id PK, customer_id FK)
order_items(order_id FK, book_id FK, PK(order_id, book_id))
```

BCNF example: `teaching(student, course, teacher)` where each teacher teaches one course (`teacher -> course`) and a student has one teacher per course. `teacher` is a determinant but not a key, so it is in 3NF but not BCNF. Split into `(teacher, course)` and `(student, teacher)`.

Mnemonic for 3NF: every non-key attribute depends on "the key, the whole key, and nothing but the key".

## 2.6 When to denormalise

Denormalising means deliberately storing redundant data to speed reads or simplify queries. Do it after you measured a problem, and own the cost of keeping copies consistent.

| Technique | Example | Cost |
|---|---|---|
| Copy a value | `order_items.unit_price` (history, not just speed: this one is correct modelling) | Intentional |
| Counter column | `books.review_count` | Must update atomically on each change |
| Precomputed summary | Materialized view of daily sales | Staleness |
| Embedding JSONB | Address snapshot on an order | Hard to query/update parts |
| Wide reporting table | Star schema in a warehouse | Rebuild pipeline |

Rule: normalise for writes and correctness, denormalise selectively for reads. (The stored `orders.total` of Appendix A is exactly this kind of copy.)

## 2.7 Naming conventions

Pick one convention and apply it everywhere. A common PostgreSQL style:

| Thing | Convention | Example |
|---|---|---|
| Tables | lower_snake_case, plural or singular consistently | `orders`, `order_items` |
| Columns | lower_snake_case, no type prefix | `placed_at`, `customer_id` |
| PK | `id` or `<table>_id`, consistently | `order_id` |
| FK | same name as the parent key | `orders.customer_id` |
| Booleans | `is_` / `has_` | `is_active` |
| Timestamps | `_at` suffix | `created_at`, `deleted_at` |
| Indexes | `idx_<table>_<cols>` | `idx_orders_customer_id` |
| Avoid | Reserved words, mixed case needing quotes, abbreviations | |

PostgreSQL folds unquoted identifiers to lowercase; quoting `"Order"` forces you to quote forever.

## 2.8 Surrogate vs natural keys, and key types

A **natural key** is real-world data (email, ISBN). A **surrogate key** is meaningless and generated (1, 2, 3 or a UUID).

| | Natural | Surrogate |
|---|---|---|
| Pros | Meaningful, no extra column | Never changes, small, uniform |
| Cons | Can change (email), can be large, may not be truly unique | Needs a UNIQUE constraint on the natural key too |

Typical advice: use a surrogate PK and keep a UNIQUE constraint on the natural key (`email`).

| Surrogate type | Size | Strengths | Weaknesses |
|---|---|---|---|
| `serial` (legacy) / `GENERATED ... AS IDENTITY` | 4 or 8 bytes | Small, ordered, index-friendly, standard SQL (prefer identity over serial) | Guessable, hard to generate across many nodes, reveals volume |
| `uuid` v4 (random) | 16 bytes | Generated anywhere, unguessable | Random inserts fragment B-tree indexes, poor cache locality, larger |
| UUIDv7 (time-ordered) | 16 bytes | Globally generated and roughly sorted by time, so index-friendly | Embeds creation time (leak risk if that matters); native generation arrives with PostgreSQL 18 (`uuidv7()`), otherwise via extension or application |
| Snowflake-style bigint | 8 bytes | Time-ordered, compact | Needs a generator service |

```
Random UUID inserts:            Time-ordered ids (identity / UUIDv7):
 new rows land anywhere in       new rows append at the right edge
 the index -> many page splits   of the index -> few splits, hot pages
 and cold-cache misses           stay in memory
```

Use `bigint` identity for a single database; UUIDv7 when ids are generated by many clients or services, or merged across systems.

## 2.9 Soft delete vs hard delete

**Hard delete** removes the row. **Soft delete** marks it (`deleted_at timestamptz NULL`) and filters it out in queries.

| | Hard | Soft |
|---|---|---|
| Recovery | Backups only | Easy undelete |
| Audit | Lost unless logged | Retained |
| Complexity | None | Every query must filter; unique rules get tricky; FK cascades do not fire |
| Privacy | Real erasure | Data still present (GDPR concern) |

The unique-constraint problem: with soft delete, a user deletes the account `a@x.com` and signs up again. The plain `UNIQUE` on `email` from 2.1 (constraint `customers_email_key`) blocks it: the soft-deleted row still holds the value. Adding a partial index alone does not help, because the old constraint keeps rejecting the insert; you must **drop it first** and replace it with a **partial unique index**:

```sql
ALTER TABLE customers ADD COLUMN deleted_at timestamptz;
ALTER TABLE customers DROP CONSTRAINT customers_email_key;       -- the plain UNIQUE from 2.1

CREATE UNIQUE INDEX uq_customers_email_active
    ON customers (email)
    WHERE deleted_at IS NULL;          -- uniqueness only among live rows

-- A view or default filter keeps queries honest:
CREATE VIEW active_customers AS SELECT * FROM customers WHERE deleted_at IS NULL;
-- Test: UPDATE customers SET deleted_at = now() WHERE customer_id = 8;
--       INSERT INTO customers (email, name) VALUES ('ben@example.com', 'Ben again');   -- now succeeds
--       the same insert again fails: duplicate key value violates unique constraint "uq_customers_email_active"
```

(Alternatively declare the table without a plain UNIQUE from the start and create only the partial index; the soft-delete decision is then made on day one.)

Soft delete is a business decision, not a default. Often a separate history/archive table (section 5.14) is cleaner.

## 2.10 LATERAL joins and self-joins in practice

A normal subquery in `FROM` cannot see the other tables in the same `FROM`. **`LATERAL`** lifts that rule: the subquery runs once per row of the preceding table and may refer to its columns. It is the clean way to write "the latest N rows per parent".

```
 customers row  --->  LATERAL (SELECT ... FROM orders WHERE customer_id = <this row> ORDER BY placed_at DESC LIMIT 1)
 Asha (7)             -> order 102
 Ben (8)              -> (nothing)   CROSS JOIN LATERAL drops Ben; LEFT JOIN LATERAL ... ON true keeps him
 Chen (9)             -> order 104
```

```sql
-- Latest order per customer (customers without orders disappear)
SELECT c.name, o.order_id, o.placed_at
FROM customers c
CROSS JOIN LATERAL (SELECT order_id, placed_at FROM orders
                    WHERE customer_id = c.customer_id ORDER BY placed_at DESC LIMIT 1) o
ORDER BY c.customer_id;
-- Asha | 102 | 2026-01-09 11:30:00+00      Chen | 104 | 2026-03-01 16:45:00+00

-- Keep customers without orders
SELECT c.name, o.order_id, o.placed_at
FROM customers c
LEFT JOIN LATERAL (SELECT order_id, placed_at FROM orders
                   WHERE customer_id = c.customer_id ORDER BY placed_at DESC LIMIT 1) o ON true
ORDER BY c.customer_id;
-- Asha | 102 | ...     Ben | NULL | NULL     Chen | 104 | ...
```

With an index on `orders (customer_id, placed_at DESC)` each inner query is a tiny index probe, which beats a window function over the whole table when you want few rows per group. (`DISTINCT ON`, 1.9, is the shorter form for exactly one row per group.)

A **self-join** joins a table to itself under two aliases; the standard textbook case is a hierarchy stored as a parent pointer, or pairing rows of the same table.

```sql
-- Each category next to its parent (categories.parent_id points to categories.category_id)
SELECT c.name AS category, p.name AS parent
FROM categories c LEFT JOIN categories p ON p.category_id = c.parent_id
ORDER BY c.category_id;
-- Books | NULL, Programming | Books, Fiction | Books, Databases | Programming, Web | Programming

-- Pairs of orders from the same customer; a.order_id < b.order_id avoids (x,x) and mirrored duplicates
SELECT a.order_id AS order_a, b.order_id AS order_b
FROM orders a JOIN orders b ON a.customer_id = b.customer_id AND a.order_id < b.order_id;
-- 101 | 102     103 | 104
```

## 2.11 MERGE: conditional insert, update and delete in one statement

`MERGE` (SQL standard; **PG >= 15**) compares a source row set with a target table and runs a different action per case. **PG >= 17** adds `RETURNING` (with `merge_action()`) and `WHEN NOT MATCHED BY SOURCE`.

```
 source rows                 target table                     action
 (page 42, day, +1)  ---->   row exists?   yes ->  UPDATE views = views + 1
                                           no  ->  INSERT
```

```sql
-- Count a page view: insert the first one of the day, add to it afterwards
MERGE INTO page_views t
USING (VALUES (42, date '2026-03-01', 1)) AS s(page_id, day, views)
   ON t.page_id = s.page_id AND t.day = s.day
WHEN MATCHED     THEN UPDATE SET views = t.views + s.views
WHEN NOT MATCHED THEN INSERT (page_id, day, views) VALUES (s.page_id, s.day, s.views)
RETURNING merge_action(), t.*;            -- first run: INSERT | 42 | 2026-03-01 | 1 ; second run: UPDATE | ... | 2

-- Receive a delivery: add stock to known books, create unknown titles
BEGIN;
MERGE INTO books b
USING (VALUES ('Database Internals', 10), ('Refactoring', 4)) AS d(title, qty) ON b.title = d.title
WHEN MATCHED     THEN UPDATE SET stock = b.stock + d.qty, updated_at = now()
WHEN NOT MATCHED THEN INSERT (title, price, stock) VALUES (d.title, 47.00, d.qty)
RETURNING merge_action() AS action, b.book_id, b.title, b.stock;
-- UPDATE | 2 | Database Internals | 13      INSERT | 5 | Refactoring | 4  (the new id depends on earlier inserts)
ROLLBACK;
```

`MERGE` also supports `WHEN MATCHED AND <condition> THEN DELETE` and `DO NOTHING`. Concurrency caveat: two sessions merging the same new key can still hit a unique violation; for a plain "insert or update" on a unique key, `INSERT ... ON CONFLICT` (4.9) is the safer primitive, and `MERGE` is for multi-branch synchronisation (loading a feed, applying a change set).

Scenario: a nightly file of price changes arrives. `MERGE` with `WHEN MATCHED AND t.price <> s.price THEN UPDATE`, `WHEN NOT MATCHED THEN INSERT`, and (PG 17+) `WHEN NOT MATCHED BY SOURCE THEN UPDATE SET stock = 0` for titles missing from the file, in one atomic statement.

## Level 2 extra exercises (2.10 to 2.11)

1. Write "the two most recent orders per customer" with `LATERAL`.
2. When would you pick `ON CONFLICT` over `MERGE`?
3. What does a `LEFT JOIN LATERAL (...) ON true` do that `CROSS JOIN LATERAL` does not?

Answers: (1) Same query as above with `LIMIT 2`. (2) A simple atomic upsert on a unique key under concurrency: `ON CONFLICT` is designed never to fail with a unique violation there. (3) It keeps outer rows for which the subquery returns nothing (NULLs), like any LEFT JOIN.

## Level 2 scenario: a library

Requirements: members borrow copies of books; a book can have several authors; a physical copy can be on loan to only one member at a time; a member may not hold more than 5 loans.

```
 members 1---N loans N---1 copies N---1 books N---M authors
                                              (book_authors junction)
```

```sql
-- Prerequisite tables (books comes from Appendix A)
CREATE TABLE members (member_id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, name text NOT NULL);
CREATE TABLE copies  (copy_id   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, book_id bigint NOT NULL REFERENCES books (book_id));

CREATE TABLE loans (
    loan_id     bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    member_id   bigint NOT NULL REFERENCES members,
    copy_id     bigint NOT NULL REFERENCES copies,
    loaned_at   timestamptz NOT NULL DEFAULT now(),
    returned_at timestamptz
);
-- A copy may have only ONE open loan: partial unique index.
CREATE UNIQUE INDEX uq_one_open_loan_per_copy ON loans (copy_id) WHERE returned_at IS NULL;
```

The "5 loans" rule needs a count across rows, which a CHECK cannot express; enforce it in a transaction (lock the member row, count, insert) or a trigger. Notice how the partial index encodes a business rule that no application bug can violate.

## Level 2 exercises

1. Which relationship type needs a junction table, and what is its usual primary key?
2. Why index the FK column on the child side in PostgreSQL?
3. Why is `cust_city` in an orders table a 3NF violation?
4. After a LEFT JOIN, `WHERE o.status = 'paid'` removes customers without orders. Why, and what is the fix?
5. Give two reasons to prefer time-ordered ids over random UUIDs as an index key.
6. Name an "intentional denormalisation" that is actually correct modelling.

Answers: (1) M:N; composite PK of both FKs (or a surrogate id plus a UNIQUE on the pair). (2) Joins from parent to child and parent deletes/updates would otherwise scan the whole child table. (3) City depends on the customer, not on the order (transitive dependency). (4) Unmatched rows have NULL status, which fails the WHERE; move the condition to `ON`. (5) Fewer page splits and better cache locality. (6) Snapshotting `unit_price` on order lines, since history must not change when the catalogue price does.

---

# Level 3: Performance fundamentals

## 3.1 How data is stored

PostgreSQL stores a table as a **heap**: an unordered collection of fixed-size **pages** (8 KB by default). Each page holds many row versions ("tuples"). Disk is read in whole pages, and a **buffer cache** in memory keeps hot pages.

```
Table file (heap)
+--------- page 0 (8 KB) --------+ +--------- page 1 ---------+ ...
| header | ptr1 ptr2 ptr3 ...    | | header | ptrs ...        |
|        free space             | |        free space        |
| ... tuple3 | tuple2 | tuple1   | | ... tuples ...           |
+-------------------------------+ +--------------------------+
Tuple identifier (ctid) = (page number, slot)  e.g. (0,2)
```

Consequences: cost is dominated by **pages touched**, not rows returned. Reading 10 rows from 10 different pages costs more than 100 rows from one page. Wide rows mean fewer rows per page and more I/O. Large values (long text, jsonb) are moved out-of-line by TOAST. MySQL InnoDB differs: the table itself is a B-tree clustered on the primary key.

## 3.2 What is an index?

An **index** is a separate sorted structure that maps column values to row locations so the database can avoid reading the whole table. The default is a **B-tree**.

```
                      [ 40 | 80 ]                    <- root page
                    /      |      \
          [10|20|30]   [50|60|70]   [90|100|110]     <- internal pages
          /  |  |  \     ...            ...
   leaf pages (sorted, linked left to right):
   [1,3,7]->[10,12,18]->[20,25,29]->[30,33,38]-> ...
     each entry: key value + pointer (ctid) to the heap row
```

- Lookup of one key: walk root to leaf, typically 3 to 4 page reads even for hundreds of millions of rows (logarithmic).
- Range scan: find the start in the tree, then follow the leaf links in order. Also gives sorted output for free (`ORDER BY`).
- Supports `=`, `<`, `>`, `BETWEEN`, `IN`, prefix `LIKE 'abc%'` (with suitable collation or `text_pattern_ops`).
- Cannot help with `LIKE '%abc'` or functions applied to the column (unless an expression index matches).

PostgreSQL also offers Hash, GIN, GiST, SP-GiST and BRIN indexes for other kinds of question (full-text, JSONB, geometry, huge append-only tables); section 3.11 compares them all.

```sql
CREATE INDEX IF NOT EXISTS idx_orders_customer_id ON orders (customer_id);     -- already created in 2.2
```

## 3.3 Composite indexes and column order

An index on `(a, b, c)` is sorted by a, then b within equal a, then c. It is useful for queries that constrain a **leftmost prefix**.

```
index on (customer_id, placed_at)
(7,  Jan 02)
(7,  Jan 09)     WHERE customer_id = 7                          -> fast (prefix)
(7,  Feb 11)     WHERE customer_id = 7 AND placed_at > Feb 1    -> fast (range on 2nd col)
(9,  Jan 05)     WHERE placed_at > Feb 1                        -> poor (skips the leading column)
(9,  Mar 01)     WHERE customer_id = 7 ORDER BY placed_at DESC  -> fast, no sort needed
```

**PG >= 18: skip scan.** The "poor" case above is no longer always poor. When the leading column has few distinct values, PostgreSQL 18 can probe the index once per leading value ("skip" through it) and still use the second column: on a 500,000-row table with an index on `(a, b)` and five distinct values of `a`, `WHERE b = 12346` showed `Index Scan using sk_ab` with `Index Cond: (b = 12346)` and `Index Searches: 7`. It does not help when the leading column has many distinct values, and on PostgreSQL 17 and older such a query cannot use that index well; so still put equality columns first.

Rules of thumb:

1. Put equality columns first, then the range or sort column.
2. Among equality columns, put the one most used by itself, or the most selective, first.
3. An index on `(a, b)` makes a separate index on `(a)` redundant.

## 3.4 Covering indexes (index-only scans)

If the index contains every column the query needs, the database may skip the heap entirely (**index-only scan**), provided the page is marked all-visible by VACUUM.

```sql
-- Query: SELECT total FROM orders WHERE customer_id = 7;
CREATE INDEX idx_orders_cust_cover ON orders (customer_id) INCLUDE (total);       -- PG >= 11
```

`INCLUDE` columns are stored in the leaf but not used for searching or ordering. PostgreSQL 11+. SQL Server has the same `INCLUDE`; MySQL has no direct equivalent (add columns to the key).

## 3.5 Partial and expression indexes

```sql
-- Partial: index only the rows you query (small and fast)
CREATE INDEX idx_orders_open ON orders (placed_at) WHERE status = 'pending';

-- Expression: index a computed value
CREATE INDEX idx_customers_lower_email ON customers (lower(email));
-- Now this can use it:  WHERE lower(email) = 'a@x.com'
```

A query uses a partial index only if its WHERE implies the index predicate.

## 3.6 When indexes hurt

An index is not free:

| Cost | Detail |
|---|---|
| Write amplification | Every INSERT, and every UPDATE of an indexed column, must update each index |
| Space | Indexes can be as large as the table |
| Planner time and cache pressure | More indexes compete for memory |
| Little benefit | Low-selectivity columns (a boolean) or tiny tables: a sequential scan is faster |
| HOT updates blocked | Updating an indexed column prevents the cheap in-page "heap-only tuple" update |

Find unused indexes with `pg_stat_user_indexes` (`idx_scan = 0` over a long period) and drop them. A write-heavy table with 12 indexes is a smell.

## 3.7 EXPLAIN and EXPLAIN ANALYZE

`EXPLAIN` shows the **plan** the planner chose with estimates. `EXPLAIN ANALYZE` actually runs the query and adds real timings and row counts (careful: it executes writes; wrap in `BEGIN ... ROLLBACK`). `BUFFERS` adds page I/O; on PostgreSQL 18 `EXPLAIN ANALYZE` includes buffer counts by default, on 17 and older ask for them explicitly as below. Section 3.12 walks through three real plans.

```sql
EXPLAIN (ANALYZE, BUFFERS)
SELECT * FROM orders WHERE customer_id = 7;
```

Illustrative output (numbers are made up to show the shape):

```
Index Scan using idx_orders_customer_id on orders  (cost=0.43..8.45 rows=3 width=40)
                                       (actual time=0.030..0.041 rows=2 loops=1)
  Index Cond: (customer_id = 7)
  Buffers: shared hit=4
Planning Time: 0.15 ms
Execution Time: 0.07 ms
```

How to read it:

- Plans are trees; read from the innermost, most-indented node outward.
- `cost=startup..total` is in arbitrary planner units, useful only for comparison.
- `rows` (estimate) vs `actual rows`: a large mismatch means bad statistics and usually bad plan choices.
- `loops`: actual time and rows are per loop; multiply.
- `Buffers: shared hit` (cache) vs `read` (disk).

| Scan node | What it does | Chosen when |
|---|---|---|
| Seq Scan | Reads the whole heap | Small table or a large fraction of rows needed |
| Index Scan | Walks the index, fetches each row from the heap | Few rows match |
| Index Only Scan | Index alone | Covering index and visibility map is fresh |
| Bitmap Index Scan + Bitmap Heap Scan | Collects matching page numbers from the index, then reads those pages in physical order | Medium number of rows; combining several indexes (OR / AND) |

| Join node | Behaviour | Good for |
|---|---|---|
| Nested Loop | For each outer row, probe inner (ideally by index) | Small outer set, indexed inner |
| Hash Join | Build a hash table from one side, probe with the other | Larger unsorted inputs, equality joins |
| Merge Join | Merge two sorted inputs | Both inputs already sorted (or index-ordered) |

Things to look for (more in 3.12): `Seq Scan` on a big table with a selective filter (missing index), `Rows Removed by Filter` very large, `Sort Method: external merge Disk` (not enough `work_mem`), nested loop with huge `loops`, estimates off by 10x or more.

## 3.8 Statistics, ANALYZE and selectivity

The planner chooses plans from **statistics** about each column: row count, number of distinct values, most common values, histograms of value distribution. `ANALYZE` collects them (autovacuum normally does it). **Selectivity** is the fraction of rows a predicate keeps. A predicate that keeps few rows (e.g. `email = ...`) is "highly selective" and favours indexes; one that keeps 40% of rows favours a sequential scan.

```
status column distribution:  paid 70%, shipped 25%, cancelled 4.9%, pending 0.1%
 WHERE status = 'pending'  -> index (0.1%)
 WHERE status = 'paid'     -> sequential scan (70%)
```

```sql
ANALYZE orders;                                            -- refresh stats
ALTER TABLE orders ALTER COLUMN status SET STATISTICS 500; -- finer histogram
-- correlated columns: needs a table with such columns, e.g. addresses(city, postal_code)
CREATE TABLE addresses (address_id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, city text, postal_code text);
CREATE STATISTICS st_city_postal (dependencies) ON city, postal_code FROM addresses;
```

After a bulk load, run `ANALYZE` manually. Stale statistics are a top cause of sudden slowness.

## 3.9 The N+1 query problem

The application runs 1 query for a list, then 1 more per row.

```
-- N+1 (101 round trips for 100 orders)
SELECT * FROM orders LIMIT 100;
  for each order:  SELECT * FROM order_items WHERE order_id = ?;

-- Fix 1: join (one trip)
SELECT o.order_id, i.book_id, i.quantity
FROM orders o JOIN order_items i USING (order_id)
WHERE o.order_id = ANY ($1);        -- or the page's filter

-- Fix 2: two queries with a batched IN / ANY
SELECT * FROM orders ORDER BY order_id LIMIT 100;
SELECT * FROM order_items WHERE order_id = ANY ($1::bigint[]);
```

```
N+1:  app -> db, db -> app  repeated 101 times    (latency x 101)
Fixed: app -> db (1 or 2 times), results grouped in the app
```

Each round trip pays network latency (often a fraction of a millisecond to a few milliseconds inside one data centre, much more across regions), so 100 tiny queries are slower than one moderate query even if each is fast. Many ORMs cause N+1 through lazy loading; use their eager-loading or batch features, and log the SQL count per request in tests.

## 3.10 Pagination: offset vs keyset

**Offset pagination:**

```sql
SELECT order_id, placed_at, total
FROM orders
ORDER BY placed_at DESC, order_id DESC
LIMIT 25 OFFSET 100000;
```

The database must produce and discard the first 100,000 rows, so page 4000 is much slower than page 1. Concurrent inserts also shift rows between pages (items repeat or vanish).

**Keyset (seek) pagination:** remember the last row of the previous page and ask for rows after it.

```sql
-- First page
SELECT order_id, placed_at, total FROM orders
ORDER BY placed_at DESC, order_id DESC LIMIT 25;

-- Next page: client sends the last row's (placed_at, order_id)
SELECT order_id, placed_at, total FROM orders
WHERE (placed_at, order_id) < ($1, $2)          -- row-value comparison
ORDER BY placed_at DESC, order_id DESC
LIMIT 25;

CREATE INDEX idx_orders_page ON orders (placed_at DESC, order_id DESC);
```

Caveats (mixed ASC/DESC, NULLs, going backwards, cursor tokens) are worked through in 3.13.

```
offset:  scan+discard N rows, return 25         cost grows with page number
keyset:  jump into index at the cursor, read 25 cost roughly constant
```

| | Offset | Keyset |
|---|---|---|
| Jump to page 500 | Easy | Not possible directly |
| Deep pages | Slow | Fast |
| Stable under inserts | No | Yes |
| Needs unique tie-breaker | No | Yes (add the PK to the sort) |
| Total count | `count(*)` (itself costly) | Usually omitted or approximated |

Use offset for small, bounded lists with page numbers in the UI; keyset for feeds, exports and large tables. If you need totals, consider an estimate (`pg_class.reltuples`) or a cached count. Note that SQL Server uses `OFFSET ... FETCH`, Oracle 12c+ `FETCH FIRST`, and PostgreSQL/MySQL use `LIMIT`.

## 3.11 Index structures beyond the B-tree

Different questions need different structures. Knowing the family tells you what each is good and bad at.

| Structure | Core idea | Strong at | Weak at | Where you meet it |
|---|---|---|---|---|
| B-tree / B+tree | Sorted, balanced tree of pages | Equality, ranges, ordering; balanced reads and writes | Random write amplification on huge write rates | Default in PostgreSQL, MySQL, SQL Server, Oracle |
| Hash index | Hash of key picks a bucket | Pure equality, O(1) lookups | No ranges, no ordering | PostgreSQL `USING hash`, in-memory stores |
| LSM tree | Writes go to memory then flush as immutable sorted files, merged in background | Very high write throughput, sequential disk writes | Reads may check several files; compaction cost; space amplification | Cassandra, RocksDB, LevelDB, HBase, ScyllaDB |
| GIN | Inverted index: value -> list of rows containing it | Full-text, jsonb, arrays ("contains") | Slow updates (mitigated by a pending list) | PostgreSQL |
| GiST / SP-GiST | Generalised search trees (bounding boxes, ranges) | Geometry, nearest neighbour, overlap, ranges | Not exact-ordering | PostgreSQL, PostGIS |
| BRIN | Min/max per block range | Giant append-only tables correlated with physical order (and tiny) | Useless for randomly ordered data | PostgreSQL |
| Bitmap index | One bit-vector per distinct value | Low-cardinality columns, AND/OR combos in analytics | Terrible under concurrent writes | Oracle, many warehouses; PostgreSQL builds temporary bitmaps in plans |
| Bloom filter | Probabilistic "definitely not present" test | Skip files/blocks cheaply | False positives; no deletes | LSM engines, PostgreSQL `bloom` extension |

**LSM tree in a diagram.** A B-tree updates pages in place (random I/O). An LSM tree turns writes into sequential appends:

```
 write --> [WAL append] --> [memtable: sorted, in RAM]
                                   | full
                                   v flush
 Level 0:   [SST a] [SST b]            immutable sorted files, may overlap
                 \   /   compaction (merge sort, drop overwritten/deleted keys)
 Level 1:   [   SST  ] [   SST  ]      larger, non-overlapping
                 \   /
 Level 2:   [      bigger SSTs       ]

 read(key): memtable -> L0 files (bloom filter says skip/maybe) -> L1 -> L2 ...
 delete(key): writes a "tombstone" marker, removed later by compaction
```

Trade-offs: B-trees give predictable reads and in-place updates; LSMs give much higher sustained write rates but pay in read amplification (check multiple files), write amplification from compaction, and background I/O spikes.

**Inverted index (GIN) in a diagram:**

```
 docs: 1 "red apple"   2 "green apple"   3 "red car"
 index:   red   -> [1, 3]
          apple -> [1, 2]
          green -> [2]
          car   -> [3]
 query "red AND apple" -> intersect [1,3] and [1,2] -> [1]
```

**Bitmap idea (analytics):**

```
 country = 'IN' : 1 0 1 1 0 0 1
 plan   = 'pro'  : 0 0 1 1 0 1 1
 AND             : 0 0 1 1 0 0 1   -> rows 3, 4, 7 (cheap CPU bit operations)
```

**Worked scenario:** a metrics ingest pipeline writing 200,000 events per second is a poor fit for a single B-tree-indexed table (many random page updates), but a good fit for an LSM store, or for append-only partitions with a BRIN index. A product catalogue with ad-hoc "contains" queries on attributes fits GIN. Choose the structure from the access pattern.

## 3.12 Reading real plans: three worked examples

Section 3.7 described plan nodes; here are three real plans (PostgreSQL 18, abridged: costs, buffers and timings removed unless they matter; your numbers will differ). First build a lab of generated rows:

```sql
CREATE TABLE lab_customers (customer_id bigint PRIMARY KEY, country text NOT NULL, state text NOT NULL, city text NOT NULL);
INSERT INTO lab_customers                              -- each city lies in one state, each state in one country
SELECT g, 'country_' || (g % 10), 'state_' || (g % 100), 'city_' || (g % 1000) FROM generate_series(1, 100000) g;

CREATE TABLE lab_orders (order_id bigint PRIMARY KEY, customer_id bigint NOT NULL, placed_at timestamptz NOT NULL,
                         total numeric(10,2) NOT NULL, note text);
INSERT INTO lab_orders
SELECT g, 1 + (random() * 99999)::int, now() - (random() * interval '365 days'), round((random() * 500)::numeric, 2), md5(g::text)
FROM generate_series(1, 500000) g;
CREATE INDEX idx_lab_orders_customer ON lab_orders (customer_id);
ANALYZE lab_customers; ANALYZE lab_orders;
```

**How to read a plan, inner to outer.** The most indented node runs first and feeds its parent. For a join, the first child is the outer (driving) side, the second is the inner side, which is executed once per outer row (`loops=N`) for a nested loop. Compare `rows=` (estimate) with `actual rows=` at every node, and multiply `actual` by `loops` for totals.

### Example 1: a join with a row-count misestimate

```sql
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF)
SELECT o.order_id, o.total FROM lab_customers c JOIN lab_orders o USING (customer_id)
WHERE c.country = 'country_3' AND c.state = 'state_43' AND c.city = 'city_443';
```

```
 Nested Loop  (cost=4.47..2612.02 rows=5 width=14) (actual rows=487.00 loops=1)
   ->  Seq Scan on lab_customers c  (cost=0.00..2584.00 rows=1 width=8) (actual rows=100.00 loops=1)
         Filter: ((country = 'country_3') AND (state = 'state_43') AND (city = 'city_443'))
         Rows Removed by Filter: 99900
   ->  Bitmap Heap Scan on lab_orders o  (cost=4.47..27.96 rows=6 width=22) (actual rows=4.87 loops=100)
         ->  Bitmap Index Scan on idx_lab_orders_customer  (actual rows=4.87 loops=100)
               Index Cond: (customer_id = c.customer_id)
```

Reading: innermost first. The `Seq Scan` on `lab_customers` was estimated at 1 row and returned 100 (100x off). The planner multiplied the selectivity of three predicates as if the columns were independent (1/10 x 1/100 x 1/1000), but a city determines its state and country. That wrong 1 then feeds the join: `rows=5` estimated, 487 real. At this size the shape survives; with a bigger error the planner may pick a nested loop where a hash join is needed, or the reverse. Fix: tell the planner about the dependency.

```sql
CREATE STATISTICS st_lab_geo (dependencies) ON country, state, city FROM lab_customers;
ANALYZE lab_customers;
```

```
 Nested Loop  (cost=0.42..5298.74 rows=500 width=14) (actual rows=487.00 loops=1)
   ->  Seq Scan on lab_customers c  (rows=100 width=8) (actual rows=100.00 loops=1)
   ->  Index Scan using idx_lab_orders_customer on lab_orders o  (rows=6 width=22) (actual rows=4.87 loops=100)
```

The scan estimate is now 100, the join estimate 500 (close to 487), and the inner side changed from a bitmap scan to a plain index scan. Other fixes for misestimates: `ANALYZE` after bulk loads, a higher `SET STATISTICS` on skewed columns, rewriting the predicate so the planner can see it, and (for functions of columns) expression indexes or generated columns.

### Example 2: a Bitmap Heap Scan

```sql
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF) SELECT order_id, total FROM lab_orders WHERE customer_id < 2000;
```

```
 Bitmap Heap Scan on lab_orders  (cost=136.43..6114.65 rows=9807 width=14) (actual rows=9924.00 loops=1)
   Recheck Cond: (customer_id < 2000)
   Heap Blocks: exact=4713
   Buffers: shared hit=4718 read=12
   ->  Bitmap Index Scan on idx_lab_orders_customer  (cost=0.00..133.98 rows=9807 width=0) (actual rows=9924.00 loops=1)
         Index Cond: (customer_id < 2000)
         Index Searches: 1
```

```
 index (customer_id < 2000)          bitmap of heap pages           heap, read in physical order
 [entry -> page 17][-> page 903] ...  { 17, 903, 904, 1420, ... } --> page 17, 903, 904, ... (each once)
```

Reading: about 2% of rows (about 10,000 of 500,000) match, scattered over 4,713 pages. A plain Index Scan would jump randomly (a page may be visited many times); a Seq Scan would read all 5,682 pages. The Bitmap Index Scan collects the page numbers first, the Bitmap Heap Scan then reads each needed page once, in disk order. `Recheck Cond` appears because a bitmap can become lossy (page-level) when `work_mem` is small: then `Heap Blocks: lossy=...` shows and every row on those pages is rechecked. If you see lossy blocks, raise `work_mem` or narrow the query. A bitmap also lets PostgreSQL combine indexes with `BitmapAnd` / `BitmapOr`. On PostgreSQL 18, `EXPLAIN ANALYZE` prints `Buffers` by default and index nodes show `Index Searches`.

### Example 3: a sort that spills to disk

```sql
SET work_mem = '1MB';
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF) SELECT order_id, total, note FROM lab_orders ORDER BY total DESC, order_id;
```

```
 Sort  (cost=88775.92..90025.92 rows=500000 width=47) (actual rows=500000.00 loops=1)
   Sort Key: total DESC, order_id
   Sort Method: external merge  Disk: 28400kB
   Buffers: shared hit=5685, temp read=10646 written=10690
   ->  Seq Scan on lab_orders  (rows=500000 width=47) (actual rows=500000.00 loops=1)
```

Reading: the `Seq Scan` (inner) feeds the `Sort` (outer). `external merge Disk: 28400kB` and `temp read/written` mean the data did not fit in `work_mem`, so PostgreSQL wrote sorted runs to temporary files and merged them. Three fixes:

```sql
SET work_mem = '64MB';       -- 1. more memory for this sort: "Sort Method: quicksort  Memory: 43539kB", estimated cost drops from 88776 to 58011
-- 2. return fewer rows: ORDER BY ... LIMIT 10 becomes "top-N heapsort  Memory: 26kB" (a parallel plan here)
-- 3. let an index provide the order, so no sort is needed:
CREATE INDEX idx_lab_orders_total ON lab_orders (total DESC, order_id);
```

`work_mem` is per sort or hash node per query, so a large global value multiplied by many connections can exhaust RAM: set it per session or per role for the heavy reports, and size it with `temp read/written` or `log_temp_files` in view.

## 3.13 Keyset pagination caveats

Keyset pagination (3.10) is simple when the sort is one unique, non-null column or a pair sorted in the same direction. Four situations need care. The examples use a small table with a nullable score:

```sql
CREATE TABLE lab_posts (
    post_id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    score      integer,                       -- NULL = not rated yet
    created_at timestamptz NOT NULL
);
INSERT INTO lab_posts (score, created_at)
SELECT CASE WHEN g % 7 = 0 THEN NULL ELSE g % 10 END,
       timestamptz '2026-01-01 00:00+00' + (g / 3) * interval '1 minute'      -- three rows share each timestamp
FROM generate_series(1, 100) g;
```

### 1. Mixed ASC and DESC

Row-value comparison `(a, b) < (x, y)` assumes both columns sort the same way. For `ORDER BY score DESC, post_id ASC` expand the condition by hand and give the index the same directions:

```sql
CREATE INDEX idx_lab_posts_score ON lab_posts (score DESC NULLS LAST, post_id ASC);
SELECT post_id, score FROM lab_posts
WHERE score < 9 OR (score = 9 AND post_id > 39)          -- cursor (score 9, post 39)
ORDER BY score DESC NULLS LAST, post_id ASC LIMIT 5;
```

(For numbers you can also sort by `-post_id` instead and keep a row comparison; the expanded form works for any type.)

### 2. NULLs in sort keys

By default `DESC` puts NULLs first and `ASC` puts them last, and any comparison with NULL is UNKNOWN, so a row-value condition silently drops NULL rows: `(score, post_id) < (5, 1000)` returns 52 rows while 14 rows have a NULL score and never qualify. Decide where NULLs go (`NULLS LAST` above) and handle three cases: cursor on a non-NULL score (rows with lower score, rows with the same score after the cursor, and then all NULL-score rows), cursor inside the NULL group (only NULL rows after the cursor id), and the first page. A function that covers them, checked by walking every page:

```sql
CREATE FUNCTION posts_page(p_has_cursor boolean, p_score integer, p_id bigint, p_limit integer)
RETURNS TABLE (post_id bigint, score integer) LANGUAGE sql STABLE AS $$
    SELECT l.post_id, l.score FROM lab_posts l
    WHERE NOT p_has_cursor
       OR (p_score IS NOT NULL AND (l.score < p_score OR (l.score = p_score AND l.post_id > p_id) OR l.score IS NULL))
       OR (p_score IS NULL AND l.score IS NULL AND l.post_id > p_id)
    ORDER BY l.score DESC NULLS LAST, l.post_id
    LIMIT p_limit
$$;

DO $$
DECLARE c_score integer; c_id bigint; c_has boolean := false; r record; n integer; ids bigint[] := '{}';
BEGIN
  LOOP
    n := 0;
    FOR r IN SELECT * FROM posts_page(c_has, c_score, c_id, 10) LOOP
      ids := ids || r.post_id; n := n + 1; c_score := r.score; c_id := r.post_id; c_has := true;
    END LOOP;
    EXIT WHEN n < 10;
  END LOOP;
  RAISE NOTICE 'rows paged: %, distinct: %, table rows: %', cardinality(ids), (SELECT count(DISTINCT x) FROM unnest(ids) x), (SELECT count(*) FROM lab_posts);
END $$;
-- NOTICE:  rows paged: 100, distinct: 100, table rows: 100
```

(The single combined `OR` form is easy to read but hard for the planner to use with an index; application code usually builds the one branch that applies. Alternatives: forbid NULL in sort columns with `NOT NULL DEFAULT 0`, or sort by `coalesce(score, -1)` with a matching expression index.)

### 3. Paging backwards

Flip the comparison and the sort, take the page, then flip the page back:

```sql
CREATE INDEX idx_lab_posts_created ON lab_posts (created_at DESC, post_id DESC);
SET timezone = 'UTC';
SELECT post_id, created_at FROM lab_posts ORDER BY created_at DESC, post_id DESC LIMIT 4;     -- 100, 99, 98, 97
SELECT post_id, created_at FROM lab_posts WHERE (created_at, post_id) < ('2026-01-01 00:32+00', 97)
ORDER BY created_at DESC, post_id DESC LIMIT 4;                                              -- 96, 95, 94, 93 (next page)
-- previous page: the 4 rows just newer than the first row of the current page (96), shown in the original order
SELECT * FROM (
  SELECT post_id, created_at FROM lab_posts WHERE (created_at, post_id) > ('2026-01-01 00:32+00', 96)
  ORDER BY created_at ASC, post_id ASC LIMIT 4
) back ORDER BY created_at DESC, post_id DESC;                                               -- 100, 99, 98, 97
```

To know whether another page exists, ask for `limit + 1` rows and drop the extra one; this avoids a `count(*)`. Note that three rows share each `created_at`: the `post_id` tie-breaker is what keeps the comparison exact.

### 4. Cursor encoding

Give the client an opaque token, not raw column values: encode the sort key (full microsecond precision, otherwise rows with equal rounded timestamps are skipped or repeated) as base64url JSON, and sign it if clients must not forge cursors.

```sql
SELECT translate(encode(convert_to(jsonb_build_object(
         't', to_char(created_at AT TIME ZONE 'UTC', 'YYYY-MM-DD"T"HH24:MI:SS.US"Z"'), 'id', post_id)::text, 'UTF8'), 'base64'),
       '+/=' || E'\n', '-_') AS cursor
FROM lab_posts ORDER BY created_at DESC, post_id DESC LIMIT 1;          -- eyJ0IjogIjIwMjYtMDEtMDFUMDA6MzM6MDAuMDAwMDAwWiIsICJpZCI6IDEwMH0

WITH c(token) AS (VALUES ('eyJ0IjogIjIwMjYtMDEtMDFUMDA6MzM6MDAuMDAwMDAwWiIsICJpZCI6IDEwMH0'))
SELECT convert_from(decode(rpad(translate(token, '-_', '+/'), (length(token) + 3) / 4 * 4, '='), 'base64'), 'UTF8')::jsonb FROM c;   -- restore the padding the token dropped
-- {"t": "2026-01-01T00:33:00.000000Z", "id": 100}
```

In real code encode and decode in the application; the SQL shows the shape. Reject a cursor whose sort order or filter no longer matches the request.

Scenario: an infinite-scroll feed sorted by score with ties and unrated items. A page of 20 uses the expanded condition, `limit 21` for "has more", a base64 cursor with `(score, post_id)` and an index `(score DESC NULLS LAST, post_id)`.

Exercises: (1) Why does `WHERE (score, post_id) < (5, 1000)` miss rows? (2) Why must the tie-breaker be unique? (3) How do you detect "no previous page"? Answers: (1) NULL score rows compare as UNKNOWN and are dropped, and a mixed-direction sort cannot be expressed as a row comparison. (2) Otherwise rows with equal sort keys could straddle a page boundary and be skipped or repeated. (3) Run the backwards query for `limit + 1` rows; fewer rows than requested (or no extra row) means you are on the first page.

## Level 3 scenario: a slow "my orders" page

Symptom: `GET /my-orders` takes about two seconds for a customer with 3 orders on a table of 20 million rows. Investigation:

1. `EXPLAIN (ANALYZE, BUFFERS)` shows `Seq Scan on orders` with a huge `Rows Removed by Filter`.
2. No index on `customer_id` (PostgreSQL does not auto-index FKs).
3. Create `CREATE INDEX CONCURRENTLY idx_orders_customer_placed ON orders (customer_id, placed_at DESC);`.
4. Re-run: `Index Scan`, a handful of buffers, typically around a millisecond.
5. The page then loads items per order in a loop: fix the N+1 with one `ANY (...)` query.

Lesson: measure with the plan first, change one thing, re-measure.

## Level 3 exercises

1. Table has an index on `(last_name, first_name)`. Which of these use it well: `WHERE last_name='Lee'`; `WHERE first_name='Ann'`; `WHERE last_name='Lee' AND first_name LIKE 'A%'`?
2. Why might the planner ignore an index on a column with 3 distinct values?
3. `EXPLAIN` estimates 10 rows but `ANALYZE` shows 900,000. What do you do first?
4. Why does `LIMIT 25 OFFSET 1000000` get slower as the offset grows?
5. Write the keyset query for sorting by `created_at DESC, id DESC`.
6. When does an index-only scan still read the heap?

Answers: (1) The first uses the index fully. The third is only fully index-driven with a `C` collation or a `text_pattern_ops` index; with a typical non-C collation the index narrows by `last_name = ...` and the `LIKE` on `first_name` is applied as a filter on those rows. The second skips the leading column (on PostgreSQL 18 skip scan can help only if `last_name` has few distinct values). (2) Low selectivity: reading most of the table by sequential scan is cheaper. (3) `ANALYZE` the table (stale or insufficient statistics), then consider extended statistics. (4) It must walk and discard the first million rows. (5) `WHERE (created_at, id) < ($1,$2) ORDER BY created_at DESC, id DESC LIMIT 25`. (6) When the visibility map shows pages are not all-visible (recent changes, VACUUM has not run).

---

# Level 4: Transactions and concurrency

## 4.1 Transactions and ACID

A **transaction** groups statements into one all-or-nothing unit.

```sql
BEGIN;
UPDATE accounts SET balance = balance - 25 WHERE account_id = 1;
UPDATE accounts SET balance = balance + 25 WHERE account_id = 2;
COMMIT;      -- or ROLLBACK; to undo everything
```

| Letter | Property | Meaning | Mechanism (PostgreSQL) |
|---|---|---|---|
| A | Atomicity | All or nothing | WAL plus MVCC: uncommitted changes are invisible and discarded |
| C | Consistency | Constraints hold before and after | Constraints, triggers, your logic |
| I | Isolation | Concurrent transactions do not see each other's partial work | MVCC and locks |
| D | Durability | Committed means it survives a crash | Write-ahead log flushed to disk (`fsync`) |

**Write-ahead log (WAL):** changes are first appended to a sequential log and flushed at commit; data pages are written lazily and the log is replayed after a crash. The mechanism is explained once, under Durability below. The WAL also powers replication and point-in-time recovery (Level 6).

Savepoints allow partial rollback: `SAVEPOINT s1; ... ROLLBACK TO s1;`. In PostgreSQL an error inside a transaction aborts it until you roll back (or roll back to a savepoint). Outside `BEGIN`, each statement is its own auto-committed transaction.

Keep transactions **short**. A transaction left open while waiting on a user or an HTTP call holds locks and blocks VACUUM.

### ACID in depth

The table above listed the four properties. Here is what breaks without each, and how it is achieved.

#### Atomicity: all or nothing

Without it, a failure halfway leaves the world in an impossible state.

```
 Transfer 20 from account 1 to account 2, NO transaction:

   t1  UPDATE accounts SET balance = balance - 20 WHERE account_id = 1;   OK
   t2  *** server crashes ***
   t3  UPDATE accounts SET balance = balance + 20 WHERE account_id = 2;   never runs

   Result: 20 vanished.  Total money in the system changed.
```

With a transaction, the crash at t2 means the first update was never committed; on restart recovery treats it as aborted and it is invisible. Mechanism: changes are tagged with the transaction id and become visible only when the commit record is written to the WAL. In PostgreSQL the uncommitted row version is simply never visible; in undo-log engines (MySQL, Oracle) recovery rolls changes back using the undo log.

```sql
BEGIN;
UPDATE accounts SET balance = balance - 20 WHERE account_id = 1;
-- crash here -> after restart: balance unchanged
UPDATE accounts SET balance = balance + 20 WHERE account_id = 2;
COMMIT;   -- the commit record in the WAL is the instant both become real
```

Atomicity also covers errors: any failed statement in a transaction can be rolled back, taking the earlier statements with it.

#### Consistency: the rules always hold

"Consistency" in ACID means the database moves from one **valid** state to another: all declared rules (types, NOT NULL, UNIQUE, CHECK, foreign keys) hold at commit. (It is not the same word as "consistency" in CAP, section 6.4.)

```sql
-- accounts (Appendix A) has CHECK (balance >= 0); account 1 holds at most 100.00 (less after the transfers above)
UPDATE accounts SET balance = balance - 500 WHERE account_id = 1;
-- ERROR:  new row for relation "accounts" violates check constraint "accounts_balance_check"
-- the statement fails and the transaction must roll back
```

Without constraints, a bug lets the balance go to -400 and nothing stops it. The database guarantees only the rules you declare; business rules you did not encode are your responsibility. Deferrable constraints (`DEFERRABLE INITIALLY DEFERRED`) are checked at COMMIT, allowing temporarily inconsistent states inside the transaction (swapping two unique values, circular FKs).

#### Isolation: concurrent work behaves as if it were alone

Without it, interleaving produces the anomalies of 4.2; transcripts of them are in 4.12.

```
 Without isolation (dirty read):
   Tx A: UPDATE books SET stock = 0 WHERE book_id = 2;   (not committed)
   Tx B: SELECT stock ... -> 0  -> "sold out" email sent
   Tx A: ROLLBACK;                                       (stock is really 3)

 Non-repeatable read:
   Tx A: SELECT balance -> 100 ... (Tx B commits: balance 40) ... SELECT balance -> 40
   A report that reads twice now disagrees with itself.
```

Perfect isolation is **serializability**: the outcome equals some one-at-a-time ordering of the transactions. It costs throughput, so engines offer weaker levels (4.2). Implementations: two-phase locking (lock what you touch, release at end), MVCC snapshots (4.3), and optimistic validation (Serializable Snapshot Isolation detects dangerous dependency cycles and aborts one transaction).

#### Durability: committed means it stays committed

Without it, a "successful" commit can disappear after a power cut. Mechanism: **write-ahead logging**. The rule: the log record describing a change must reach stable storage **before** the changed data page does, and COMMIT does not return until its log record is flushed.

```
 UPDATE ... ; COMMIT
   1. change applied to the page in the buffer cache (memory only)
   2. WAL record appended to the WAL buffer (sequential)
   3. COMMIT: WAL flushed to disk with fsync        <-- durability point
   4. client receives "COMMIT OK"
   5. later, a background writer / checkpoint writes the dirty data page to its file

 crash between 4 and 5 -> on restart, replay WAL from the last checkpoint -> change reappears
```

```
 time ------------------------------------------------------------>
 WAL:   [rec][rec][rec][CHECKPOINT][rec][rec][rec][rec]  ... crash!
                          ^ all pages older than this are safely in data files
 recovery: start at the last checkpoint, redo records forward
```

A **checkpoint** forces all dirty pages up to a point to disk, bounding recovery time (and allowing old WAL to be recycled). More frequent checkpoints mean faster recovery but more write I/O.

Knobs and traps:

| Setting | Effect |
|---|---|
| `fsync = on` | Must stay on; off risks corruption after a crash |
| `synchronous_commit = on` | Wait for local WAL flush (default). `off` returns early: a crash can lose the last fraction of a second of commits (but never corrupts); a deliberate latency/durability trade |
| `full_page_writes` | Protects against torn (half-written) pages |
| Hardware caches | Disks/controllers that lie about flushing break durability; use battery-backed caches or honest SSDs |
| Replication | Local durability is not survival of losing the machine; see synchronous replication (6.1) and backups (6.14) |

Worked scenario: a payment service sets `synchronous_commit = off` for speed. After a power failure the customer's card was charged (external API) but the payment row is missing. Fix: keep it on for money tables, or use `SET LOCAL synchronous_commit = off` only for low-value writes such as page-view counters.

## 4.2 Isolation levels and anomalies

When transactions overlap, these anomalies can appear:

| Anomaly | Description | Example |
|---|---|---|
| Dirty read | Read another transaction's uncommitted change | See a payment that is later rolled back |
| Non-repeatable read | Same row read twice, different value | Balance changes between two reads in one transaction |
| Phantom read | Same query twice, different set of rows | A new matching order appears |
| Lost update | Two read-modify-write cycles overwrite each other | Both subtract from the same stock |
| Write skew | Two transactions read overlapping data, each writes something different, jointly breaking a rule | Two doctors both go off call; nobody is left on call |

SQL standard levels, with what PostgreSQL actually does:

| Level | Dirty read | Non-repeatable | Phantom | Write skew | Notes in PostgreSQL |
|---|---|---|---|---|---|
| Read Uncommitted | Not possible | Possible | Possible | Possible | Behaves exactly like Read Committed |
| Read Committed (default) | Not possible | Possible | Possible | Possible | Each statement sees data committed before that statement began |
| Repeatable Read | Not possible | Not possible | Not possible (snapshot isolation is stronger than the standard requires) | Possible | One snapshot for the whole transaction; conflicting concurrent updates of the same row raise a serialization error |
| Serializable | Not possible | Not possible | Not possible | Not possible | Serializable Snapshot Isolation; may abort with SQLSTATE 40001, so your code must retry |

Lost updates by plain read-modify-write are possible at Read Committed; Repeatable Read and Serializable turn them into errors you retry. Other engines differ: MySQL InnoDB defaults to Repeatable Read with gap locks; SQL Server and Oracle default to Read Committed (SQL Server by locking unless snapshot options are on); Oracle has no true Read Uncommitted or Repeatable Read.

```sql
BEGIN ISOLATION LEVEL REPEATABLE READ;   -- or SERIALIZABLE
-- ... statements ...
COMMIT;
```

Rule: stay on Read Committed and use explicit locks or atomic statements for hot spots; use Serializable plus retry loops when rules span many rows and you prefer correctness by default.

## 4.3 MVCC: how readers and writers avoid blocking

**Multi-Version Concurrency Control** keeps several versions of a row. Writers create a new version instead of overwriting; readers see the version visible to their snapshot. Readers never block writers and writers never block readers (writers still block other writers of the same row).

```
Row for account 1 (balance)

 version A: balance=500  xmin=100  xmax=205        <- created by tx 100, replaced by tx 205
 version B: balance=400  xmin=205  xmax=0          <- current version, created by tx 205

 Tx 200 (snapshot before 205 committed): sees version A (500)
 Tx 210 (snapshot after 205 committed):  sees version B (400)
```

Every row version carries `xmin` (the creating transaction id) and `xmax` (the deleting/updating one). A snapshot lists which transaction ids count as committed for you. An UPDATE is "insert a new version, mark the old one dead". Oracle and MySQL keep old versions in undo logs instead of in the table.

## 4.4 VACUUM and bloat

Dead row versions pile up. **VACUUM** marks the space reusable (and updates the visibility map for index-only scans); **autovacuum** runs it automatically. **Bloat** is the wasted space when dead versions accumulate faster than they are cleaned: tables and indexes grow, scans slow down.

```
Heap page before VACUUM:   [live][dead][live][dead][dead][live]
After VACUUM:              [live][free][live][free][free][live]   (space reusable, file not shrunk)
VACUUM FULL / pg_repack:   rewrites the table compactly (VACUUM FULL takes an exclusive lock)
```

Common causes of bloat: long-running transactions (they pin old versions so VACUUM cannot remove them), very high update rates, autovacuum thresholds too relaxed for big tables. Fixes: keep transactions short, tune per-table `autovacuum_vacuum_scale_factor`, monitor `n_dead_tup` in `pg_stat_user_tables` (hands-on tuning, HOT updates and `REINDEX CONCURRENTLY` are in 4.14). VACUUM also freezes old transaction ids to prevent **transaction id wraparound**, a rare but serious failure if autovacuum is blocked for a very long time.

## 4.5 Locks

| Lock | Taken by | Blocks |
|---|---|---|
| Row-level lock | UPDATE, DELETE, `SELECT ... FOR UPDATE` | Other writers of the same row (not readers) |
| Table lock `ACCESS SHARE` | Plain SELECT | Only `ACCESS EXCLUSIVE` |
| `ROW EXCLUSIVE` | INSERT/UPDATE/DELETE | Conflicts with schema-changing locks |
| `ACCESS EXCLUSIVE` | Most `ALTER TABLE`, `DROP`, `VACUUM FULL` | Everything, including SELECT |

```sql
-- Pessimistic lock: reserve the row, others wait
BEGIN;
SELECT stock FROM books WHERE book_id = 2 FOR UPDATE;
UPDATE books SET stock = stock - 1 WHERE book_id = 2;
COMMIT;

-- Variants
SELECT ... FOR UPDATE NOWAIT;        -- error instead of waiting
SELECT ... FOR UPDATE SKIP LOCKED;   -- skip rows others hold: ideal for job queues
SELECT ... FOR SHARE;                -- block writers, allow other shared lockers
SELECT ... FOR NO KEY UPDATE;        -- weaker; does not block FK checks
```

**Job queue with SKIP LOCKED** (many workers, no double processing):

```sql
WITH next AS (
    SELECT job_id FROM jobs
    WHERE status = 'queued'
    ORDER BY job_id
    LIMIT 1
    FOR UPDATE SKIP LOCKED
)
UPDATE jobs SET status = 'running', started_at = now()
FROM next WHERE jobs.job_id = next.job_id
RETURNING jobs.*;
```

Always set `lock_timeout` for DDL so a migration waits seconds, not forever: `SET lock_timeout = '3s';` (the queueing effect that makes this essential is explained in 5.12).

## 4.6 Deadlocks

A **deadlock** is a cycle of waits. PostgreSQL detects it (after `deadlock_timeout`, 1 s by default) and aborts one transaction with an error.

```
 Tx A: holds row 1 ----> wants row 2 (held by B)
 Tx B: holds row 2 ----> wants row 1 (held by A)

   A ---waits for---> B
   ^                  |
   +----waits for-----+        cycle = deadlock
```

```sql
-- A:  UPDATE accounts SET ... WHERE id = 1;   -- then id = 2
-- B:  UPDATE accounts SET ... WHERE id = 2;   -- then id = 1   -> deadlock
```

Avoidance:

1. **Consistent lock ordering**: always touch rows in the same order (for example by ascending id).
2. Keep transactions short; do slow work outside.
3. Lock everything needed up front (`SELECT ... WHERE id IN (...) ORDER BY id FOR UPDATE`).
4. Catch the deadlock error (SQLSTATE 40P01) and **retry** the transaction.
5. Index foreign keys (unindexed FKs make referential checks scan and hold locks longer).

## 4.7 Lost update: the bank transfer scenario

Two users withdraw from an account holding 100 at the same moment, each withdrawing 30, using read-modify-write in the application:

```
 Time   Tx A (withdraw 30)                 Tx B (withdraw 30)
  1     SELECT balance  -> 100
  2                                        SELECT balance  -> 100
  3     UPDATE ... SET balance = 70
  4                                        UPDATE ... SET balance = 70   <- overwrites A
  5     COMMIT                             COMMIT
        Final: 70.  Should be 40.  30 was lost.
```

Fixes, from simplest:

```sql
-- (Each variant below starts from a balance of 100; reset with: UPDATE accounts SET balance = 100 WHERE account_id = 1;)
-- 1. Atomic update: let the database do the arithmetic, with the rule in the WHERE
UPDATE accounts SET balance = balance - 30
WHERE account_id = 1 AND balance >= 30;     -- check rows affected: 0 means insufficient funds

-- 2. Pessimistic lock
BEGIN;
SELECT balance FROM accounts WHERE account_id = 1 FOR UPDATE;   -- B waits here
UPDATE accounts SET balance = balance - 30 WHERE account_id = 1;
COMMIT;

-- 3. Optimistic concurrency (see 4.8)
-- 4. Serializable isolation with retry
```

A safe transfer locks both accounts in id order, then moves the money:

```sql
BEGIN;
SELECT account_id FROM accounts WHERE account_id IN (1, 2) ORDER BY account_id FOR UPDATE;
UPDATE accounts SET balance = balance - 30 WHERE account_id = 1 AND balance >= 30;
-- if 0 rows updated: ROLLBACK and report insufficient funds
UPDATE accounts SET balance = balance + 30 WHERE account_id = 2;
COMMIT;
```

## 4.8 Optimistic vs pessimistic concurrency

| | Pessimistic | Optimistic |
|---|---|---|
| Idea | Lock first, then work | Work, then detect a conflict at write time |
| Mechanism | `SELECT FOR UPDATE` | Version column (or `xmin`), compare on UPDATE |
| Best when | Conflicts are frequent, work is short | Conflicts are rare, user "think time" is long (edit forms) |
| Cost | Waiting, deadlock risk, held locks | Retries or "someone else changed this" messages |

```sql
ALTER TABLE books ADD COLUMN version integer NOT NULL DEFAULT 1;

-- Read: title='X', version=3. User edits for two minutes. Then:
UPDATE books SET title = 'Y', version = version + 1
WHERE book_id = 2 AND version = 3;
-- 1 row updated: success.  0 rows: someone else changed it; reload and ask the user.
```

PostgreSQL's hidden system column `xmin` can serve as a version token, and some ORMs map it for concurrency checks; an explicit version column is more portable and clearer. Pass the version through the API (for example in an ETag) so the check spans the user's whole edit session.

## 4.9 Idempotent writes and upsert

An operation is **idempotent** if running it twice equals running it once. Networks retry; consumers receive duplicates; so writes must tolerate it.

```sql
-- Upsert: insert or update, atomically
INSERT INTO page_views (page_id, day, views)
VALUES (42, current_date, 1)
ON CONFLICT (page_id, day)
DO UPDATE SET views = page_views.views + 1;

-- Insert once, ignore duplicates (idempotent event processing)
INSERT INTO processed_events (event_id) VALUES ($1)
ON CONFLICT (event_id) DO NOTHING;
-- 0 rows affected -> already processed, skip the side effects
```

For HTTP APIs, accept an **idempotency key** from the client, store it with a UNIQUE constraint, and return the original result on a repeat. `MERGE` (PostgreSQL 15+, standard SQL) covers more complex cases; MySQL uses `ON DUPLICATE KEY UPDATE`; SQL Server and Oracle use `MERGE`. Avoid the race-prone pattern "SELECT then INSERT if missing".

## 4.10 Advisory locks

**Advisory locks** are application-defined locks on arbitrary numbers; the database does not tie them to rows. Useful for "only one instance runs this job" or serialising work per business key.

```sql
-- Session-level, non-blocking attempt: the two-integer form (class, id) avoids hashing text
SELECT pg_try_advisory_lock(1, 7);          -- true if acquired (class 1 = "nightly job", id 7)
-- ... do the work ...
SELECT pg_advisory_unlock(1, 7);

-- Transaction-level (auto-released at COMMIT/ROLLBACK): safer with connection pools
SELECT pg_advisory_xact_lock(2, 7);         -- class 2 = "customer", id 7
```

If you derive the number from a name with `hashtext('nightly-report')`, note that `hashtext` is an internal, undocumented function with a 32-bit result: two different names can collide (they would then block each other for no reason) and the value may change between versions. Prefer the two-key form with ids you assign, or hash in the application.

Caution: session-level advisory locks and transaction-pooling poolers (PgBouncer, section 5.9) do not mix; prefer the `xact` variants.

## 4.11 BASE vs ACID

Many large-scale distributed stores relax ACID to keep working across many machines and partitions. The contrasting acronym:

| | ACID | BASE |
|---|---|---|
| Stands for | Atomicity, Consistency, Isolation, Durability | Basically Available, Soft state, Eventual consistency |
| Priority | Correctness of each transaction | Availability and scale |
| State | Always valid at commit | May be temporarily inconsistent (soft) across replicas |
| Reads | See the latest committed data | May see stale data; converge later |
| Typical systems | PostgreSQL, MySQL, SQL Server, Oracle, Spanner | Cassandra, DynamoDB (default reads), many caches and document stores |
| Fits | Money, inventory, bookings | Feeds, counters, carts, telemetry, catalogue reads |

```
 ACID write:   client -> [validate, lock, commit everywhere] -> "done"  (may wait or fail)
 BASE write:   client -> [accept on any node] -> "done"
                              |  async replication, repair, merge
                              v
               all replicas agree "eventually" (usually milliseconds to seconds)
```

BASE does not mean sloppy: it means you design around staleness. Techniques: idempotent operations, commutative updates (counters, sets), conflict resolution (6.1), compensating actions (sagas, 6.6), and reading your own writes via sessions (6.2). The line is blurring: many "NoSQL" systems now offer transactions, and many SQL systems replicate asynchronously.

Worked scenario (shopping cart): two devices add different items to the same cart while offline. A BASE design stores the cart as a set and merges both sets when they reconnect (union), so no item is lost and no coordination is needed. The same design for a bank balance would be wrong: merging two withdrawals is not a union.

## 4.12 Isolation in practice: two-session transcripts

Reading the table in 4.2 is not the same as seeing it happen. These transcripts were produced by driving two connections ("S1" and "S2") against the Appendix A schema, using the `dblink` extension so the interleaving is deterministic (in two `psql` windows you type the same statements in the same order). Errors are the server's real messages (the extra `CONTEXT` line comes from `dblink`). Reset `accounts.balance` of account 1 to 100 between runs.

### Read Committed: each statement gets a new snapshot

```
 step  S1                                              S2
  1    BEGIN;
  2    SELECT balance FROM accounts WHERE account_id=1;  -> 70.00
  3                                                    UPDATE accounts SET balance = balance - 30 WHERE account_id=1;  (autocommit)
  4    SELECT balance FROM accounts WHERE account_id=1;  -> 40.00      <- changed inside one transaction
  5    COMMIT;
```

(Account 1 held 70.00 at the start of this particular run; what matters is that the value changes between two reads of one transaction.) That is a **non-repeatable read**, allowed at Read Committed.

Lost update by read-modify-write, both sessions reading 100:

```
 step  S1                                              S2
  1    BEGIN;                                          BEGIN;
  2    SELECT balance ... -> 100.00                    SELECT balance ... -> 100.00
  3    UPDATE accounts SET balance = 70 WHERE account_id=1;      (the application computed 100 - 30)
  4                                                    UPDATE accounts SET balance = 70 WHERE account_id=1;   ... waits for S1's row lock
  5    COMMIT;                                         (unblocks: UPDATE 1)
  6                                                    COMMIT;
       final balance = 70.00  (should be 40.00: one withdrawal was lost)
```

The fix is to let the database do the arithmetic (`SET balance = balance - 30`, 4.7): after S1 commits, S2's update re-reads the new row version and subtracts from 70.

### Repeatable Read: one snapshot, and first-updater-wins

```
 step  S1 (REPEATABLE READ)                            S2
  1    BEGIN ISOLATION LEVEL REPEATABLE READ;
  2    SELECT balance ... -> 100.00
  3                                                    UPDATE accounts SET balance = balance - 30 WHERE account_id=1;  (commits)
  4    SELECT balance ... -> 100.00                    <- still the old snapshot
  5    UPDATE accounts SET balance = balance - 10 WHERE account_id=1;
       ERROR:  could not serialize access due to concurrent update       (SQLSTATE 40001)
  6    ROLLBACK;   (the application retries the whole transaction)
```

### Write skew: the on-call doctors

Rule: at least one doctor must stay on call. Each transaction checks the rule, then takes a different doctor off call, so row-level conflict detection sees nothing wrong.

```sql
CREATE TABLE doctors (doctor text PRIMARY KEY, on_call boolean NOT NULL);
INSERT INTO doctors VALUES ('alice', true), ('bob', true);
```

```
 step  S1 (REPEATABLE READ)                            S2 (REPEATABLE READ)
  1    BEGIN ISOLATION LEVEL REPEATABLE READ;          BEGIN ISOLATION LEVEL REPEATABLE READ;
  2    SELECT count(*) FROM doctors WHERE on_call; -> 2   SELECT count(*) FROM doctors WHERE on_call; -> 2
  3    UPDATE doctors SET on_call = false WHERE doctor = 'alice';   (different rows: no conflict)
  4                                                    UPDATE doctors SET on_call = false WHERE doctor = 'bob';
  5    COMMIT;  -> ok                                  COMMIT;  -> ok
       SELECT count(*) FROM doctors WHERE on_call;  -> 0      The rule is broken.
```

The same steps at SERIALIZABLE (reset `on_call` to true first):

```
  1    BEGIN ISOLATION LEVEL SERIALIZABLE;             BEGIN ISOLATION LEVEL SERIALIZABLE;
  2    SELECT count(*) ... -> 2                        SELECT count(*) ... -> 2
  3    UPDATE ... 'alice'                              UPDATE ... 'bob'
  4    COMMIT;  -> ok
  5                                                    COMMIT;
       ERROR:  could not serialize access due to read/write dependencies among transactions
       DETAIL:  Reason code: Canceled on identification as a pivot, during commit attempt.
       HINT:  The transaction might succeed if retried.                                  (SQLSTATE 40001)
       Final state: alice off call, bob on call. The retried S2 now sees count = 1 and refuses.
```

Alternatives to Serializable for this one rule: lock the rows the rule depends on (`SELECT ... FROM doctors WHERE on_call FOR UPDATE` makes the second transaction wait and then see the new count at Read Committed), or enforce it with a constraint on a summary row.

### Deadlock (SQLSTATE 40P01)

```
 step  S1                                              S2
  1    BEGIN;                                          BEGIN;
  2    UPDATE accounts ... WHERE account_id = 1;       UPDATE accounts ... WHERE account_id = 2;
  3    UPDATE accounts ... WHERE account_id = 2;  (waits for S2)
  4                                                    UPDATE accounts ... WHERE account_id = 1;  (would wait for S1: cycle)
       after deadlock_timeout (1 s) one transaction is aborted:
       ERROR:  deadlock detected
       DETAIL:  Process 2364 waits for ShareLock on transaction 835; blocked by process 23732.
                Process 23732 waits for ShareLock on transaction 834; blocked by process 2364.
       HINT:  See server log for query details.
       CONTEXT:  while updating tuple (0,2) in relation "accounts"
```

In this run S1 was the victim and S2 then finished; which side is chosen is not predictable, so both sides must be ready to retry.

### The retry loop for 40001 and 40P01

Both errors mean "nothing was wrong with your SQL; run the whole transaction again". Retry the **whole transaction** (not the failed statement), a bounded number of times, with exponential backoff and jitter, and only if the transaction is safe to repeat (idempotent, 4.9) or has no side effects outside the database before its commit.

```
function run_in_transaction(work, isolation = "SERIALIZABLE", max_attempts = 5):
    attempt = 0
    loop:
        attempt += 1
        connection = pool.acquire()
        try:
            connection.execute("BEGIN ISOLATION LEVEL " + isolation)
            result = work(connection)              # only database work; no HTTP calls, no emails
            connection.execute("COMMIT")           # 40001 can also be raised here
            return result
        catch error:
            connection.execute_ignoring_errors("ROLLBACK")
            if error.sqlstate in ("40001", "40P01") and attempt < max_attempts:
                sleep(random(0, min(2000 ms, 25 ms * 2^attempt)))     # backoff with jitter
                continue
            raise error
        finally:
            pool.release(connection)
```

Exercises: (1) Why does Repeatable Read still allow the doctors anomaly? (2) Why should the retry wrap `BEGIN` to `COMMIT` and not just the failing statement? (3) Which isolation level raised the error in the lost-update demonstration, and which did not?
Answers: (1) The two transactions write different rows, so first-updater-wins sees no conflict; the rule spans rows each one only read. (2) After an error the transaction is aborted and its snapshot is gone; the decisions made from earlier reads may no longer hold. (3) Repeatable Read (and Serializable) raise 40001; Read Committed silently re-reads and applies your stale computed value, losing an update.

## 4.13 Transactions in application code

Most real transaction bugs live in the application, not in SQL.

```
 request ---> [pool: borrow connection] ---> BEGIN ... statements ... COMMIT ---> [return to pool]
                      ^                                  |
                      +---- held for the WHOLE time -----+     everything between borrow and return pins one connection
```

| Concern | Rule |
|---|---|
| Pool interaction | A transaction holds one connection from `BEGIN` to `COMMIT`. A pool of 20 means 20 concurrent transactions at most; a slow transaction starves everyone else (pool exhaustion looks like a database outage) |
| Long transactions | Never wait for a user, an HTTP call or a queue inside a transaction. They hold locks, block `VACUUM` (4.14), and block DDL. Do the slow work first, then open a short transaction |
| Autocommit and ORMs | Know what opens a transaction: a unit of work, a decorator, a request middleware. "Open transaction in view" keeps it open while rendering |
| Transaction poolers | In transaction pooling mode, session state (`SET`, session advisory locks, temp tables) does not survive between transactions: use `SET LOCAL` and `pg_advisory_xact_lock` |
| Retries | Retry whole transactions on 40001/40P01 (4.12) and on connection loss during failover; never retry a non-idempotent side effect |
| Idempotency | Give each logical operation a key and make the write conditional (`INSERT ... ON CONFLICT DO NOTHING` on a unique key, 4.9); on a repeat return the stored result |
| Timeouts | `statement_timeout` for runaways, `lock_timeout` for waits, `idle_in_transaction_session_timeout` for forgotten transactions (4.14) |
| Side effects | A transaction can roll back, an email cannot: write an outbox row inside the transaction (6.10) and send after commit |

```sql
-- A checkout that is safe to retry: the idempotency key is the unique business key of the operation
BEGIN;
INSERT INTO processed_events (event_id) VALUES ('checkout:cart-9f3a') ON CONFLICT (event_id) DO NOTHING;
-- 0 rows inserted -> this checkout already happened: ROLLBACK and return the earlier result
UPDATE books SET stock = stock - 1 WHERE book_id = 1 AND stock >= 1;      -- 0 rows -> ROLLBACK, "sold out"
INSERT INTO outbox (topic, payload) VALUES ('order.created', '{"cart":"9f3a"}');
COMMIT;
```

Scenario: during peak traffic the API times out. Cause: a handler opens a transaction, calls a payment provider for 2 seconds, then writes. With a pool of 20 and 30 requests per second, every connection is busy waiting on HTTP. Fix: call the provider first (with its own idempotency key), then run the 5 ms transaction.

Exercises: (1) Why does a pool of 20 limit throughput to about 20 / transaction duration? (2) What breaks if you use `pg_advisory_lock` (session level) behind a transaction-mode pooler? Answers: (1) Each in-flight transaction needs its own connection, so throughput is bounded by pool size divided by average transaction time (Little's law). (2) The lock belongs to the server connection, which may be handed to another client or be a different connection when you unlock, so the lock leaks or the unlock does nothing; use `pg_advisory_xact_lock`.

## 4.14 MVCC in operation: HOT updates, vacuum tuning and bloat

Section 4.3 and 4.4 gave the theory; here is how to see and steer it. An UPDATE writes a new row version. If no indexed column changed **and** the new version fits on the same page, PostgreSQL makes a **HOT** (heap-only tuple) update: no new index entries, and the old version is pruned cheaply later. Free space on the page is what makes HOT possible, which is what `fillfactor` reserves.

```
 page, fillfactor 100 (full)          page, fillfactor 70 (30% kept free for updates)
 [row][row][row][row][row][row]       [row][row][row][row] [free: room for new versions]
 update -> new version must go to       update -> new version goes in the same page = HOT
 another page and every index gets
 a new entry
```

```sql
CREATE TABLE hot_full  (id int PRIMARY KEY, hits int NOT NULL DEFAULT 0, pad text) WITH (fillfactor = 100, autovacuum_enabled = false);
CREATE TABLE hot_roomy (id int PRIMARY KEY, hits int NOT NULL DEFAULT 0, pad text) WITH (fillfactor = 70,  autovacuum_enabled = false);
INSERT INTO hot_full  SELECT g, 0, repeat('x', 50) FROM generate_series(1, 20000) g;
INSERT INTO hot_roomy SELECT g, 0, repeat('x', 50) FROM generate_series(1, 20000) g;
UPDATE hot_full  SET hits = hits + 1;     -- hits is not indexed, so HOT is possible
UPDATE hot_roomy SET hits = hits + 1;
SELECT pg_stat_force_next_flush();        -- statistics are flushed lazily; force it for the demo
SELECT relname, n_tup_upd, n_tup_hot_upd FROM pg_stat_user_tables WHERE relname IN ('hot_full', 'hot_roomy');
```

```
  relname  | n_tup_upd | n_tup_hot_upd
 hot_full  |     20000 |             0        <- no free space, nothing could be HOT
 hot_roomy |     20000 |          8398        <- about 42% HOT; further updates are pruned in place
```

Use a lower `fillfactor` (70 to 90) on small, hot, frequently updated tables; leave append-only tables at 100. Updating an indexed column is never HOT.

**Detect bloat.** Dead tuples are visible in statistics; `pgstattuple` (contrib) measures them exactly.

```sql
SELECT relname, n_live_tup, n_dead_tup, last_autovacuum FROM pg_stat_user_tables ORDER BY n_dead_tup DESC LIMIT 10;
CREATE EXTENSION IF NOT EXISTS pgstattuple;
SELECT table_len, tuple_count, dead_tuple_count, round(dead_tuple_percent::numeric,1) AS dead_pct, round(free_percent::numeric,1) AS free_pct
FROM pgstattuple('hot_full');       -- right after a full-table non-HOT update: dead_pct 44.5, free_pct 1.0
VACUUM hot_full;
-- same call afterwards: dead_pct 0.0, free_pct 50.3 (space is reusable but the file did not shrink)
```

Indexes bloat too (updates of indexed columns leave dead entries). Rebuild one without blocking writes (PG >= 12):

```sql
SELECT pg_size_pretty(pg_relation_size('hot_full_pkey'));            -- 896 kB
UPDATE hot_full SET id = id + 1000000;
SELECT pg_size_pretty(pg_relation_size('hot_full_pkey'));            -- 1328 kB (bloated)
VACUUM hot_full;
REINDEX INDEX CONCURRENTLY hot_full_pkey;                             -- builds a new index beside the old one, then swaps
SELECT pg_size_pretty(pg_relation_size('hot_full_pkey'));            -- 456 kB
SELECT indexrelid::regclass FROM pg_index WHERE NOT indisvalid;      -- a failed CONCURRENTLY build leaves an INVALID index: drop it
```

`REINDEX CONCURRENTLY` needs about the index size in extra space and cannot run inside a transaction block; plain `VACUUM FULL` or `CLUSTER` rewrite the table under an exclusive lock (use `pg_repack` online).

**Per-table autovacuum tuning.** The default trigger is `autovacuum_vacuum_threshold` (50 rows) plus `autovacuum_vacuum_scale_factor` (0.2 = 20% of the table). On a 100-million-row table that waits for 20 million dead rows. Lower the factor for big or hot tables:

```sql
ALTER TABLE hot_full SET (autovacuum_enabled = true, autovacuum_vacuum_scale_factor = 0.02,
                          autovacuum_vacuum_threshold = 500, autovacuum_vacuum_cost_delay = 2);
SELECT reloptions FROM pg_class WHERE relname = 'hot_full';
```

**Forgotten transactions.** A session that opened a transaction and went idle pins the oldest snapshot and stops VACUUM from removing anything newer, so bloat grows everywhere. Find them and cap them:

```sql
SELECT pid, state, now() - xact_start AS xact_age, left(query, 50)
FROM pg_stat_activity WHERE state = 'idle in transaction' ORDER BY xact_start;
ALTER ROLE app_rw SET idle_in_transaction_session_timeout = '30s';     -- the server ends such sessions
```

When the timeout fires the client's next statement fails with `FATAL: terminating connection due to idle-in-transaction timeout`, so the application must treat a lost connection as retryable (4.13).

Scenario: a nightly job's table doubles in size every week although row counts are constant. Check `n_dead_tup` and `last_autovacuum` (autovacuum too lazy for the table), `idle in transaction` sessions (VACUUM blocked), and whether the updates touch an indexed column (no HOT). Fix in that order: per-table settings, timeout, fillfactor, `REINDEX CONCURRENTLY` for the already-bloated indexes.

Exercises: (1) Why does a lower fillfactor speed up updates? (2) Why can `VACUUM` leave the file size unchanged? (3) How does one idle-in-transaction session slow queries on unrelated tables? Answers: (1) More updates stay on the same page (HOT), avoiding new index entries and extra page writes. (2) It marks space reusable inside the file; only a rewrite (or trailing empty pages) shrinks it. (3) It holds an old snapshot, so dead row versions created after it cannot be removed anywhere, and every scan wades through them.

## Level 4 scenario: two buyers, one copy

Stock of a rare book is 1 and two checkouts arrive together: the lost-update pattern of 4.7 applied to stock (both read 1, both decrement, two promised shipments). The same fix applies: the atomic conditional update `UPDATE books SET stock = stock - 1 WHERE book_id = 2 AND stock > 0` (check rows affected) with the table's `CHECK (stock >= 0)` as a safety net; the second buyer gets 0 rows affected and a "sold out" message. See case study C1 for the full order flow.

## Level 4 exercises

1. What does PostgreSQL's Read Committed guarantee about a single statement?
2. Why do long transactions cause table bloat?
3. Transaction A updates rows (1,2); transaction B updates rows (2,1). Result and fix?
4. Write an idempotent insert for a payment webhook identified by `event_id`.
5. Optimistic or pessimistic: a wiki page edited by users over several minutes?
6. Why does `SKIP LOCKED` make a good queue primitive?
7. Which anomaly can Repeatable Read still allow in PostgreSQL?

Answers: (1) It sees one consistent snapshot of data committed before the statement began. (2) VACUUM cannot remove row versions that an old snapshot might still need. (3) Possible deadlock; one transaction is aborted. Lock in a consistent order and retry. (4) `INSERT INTO processed_events (event_id) VALUES ($1) ON CONFLICT DO NOTHING`, then act only if one row was inserted (0 rows: already handled). (5) Optimistic with a version column (do not hold locks across user think time). (6) Workers take different unlocked rows without waiting on each other. (7) Write skew.

---

# Level 5: Advanced SQL and design

## 5.1 Common table expressions (CTEs)

A **CTE** (`WITH name AS (...)`) names a subquery so a long query reads top to bottom.

```sql
WITH monthly AS (
    SELECT customer_id, date_trunc('month', placed_at) AS month, sum(total) AS spent
    FROM orders WHERE status <> 'cancelled'
    GROUP BY 1, 2
),
big AS (
    SELECT * FROM monthly WHERE spent > 500
)
SELECT c.name, b.month, b.spent
FROM big b JOIN customers c USING (customer_id)
ORDER BY b.spent DESC;
```

Since PostgreSQL 12, a CTE referenced once is inlined like a subquery; before that it was always an optimisation fence (computed separately). Force either behaviour with `WITH x AS MATERIALIZED (...)` or `NOT MATERIALIZED`. CTEs can also contain data-modifying statements (`INSERT ... RETURNING`) to chain writes in one statement.

## 5.2 Recursive CTEs

A recursive CTE walks hierarchies and graphs: an **anchor** query (starting rows) `UNION ALL` a **recursive** query that refers to the CTE itself, repeated until it returns nothing.

```
categories (in Appendix A)
+-------------+-------------+-----------+          Books (category_id 1)
| category_id | name        | parent_id |            +-- Programming (2)
+-------------+-------------+-----------+            |     +-- Databases (4)
| 1           | Books       | NULL      |            |     +-- Web (5)
| 2           | Programming | 1         |            +-- Fiction (3)
| 3           | Fiction     | 1         |
| 4           | Databases   | 2         |
| 5           | Web         | 2         |
+-------------+-------------+-----------+
```

```sql
WITH RECURSIVE tree AS (
    SELECT category_id, name, parent_id, 0 AS depth, name::text AS path
    FROM categories WHERE parent_id IS NULL                    -- anchor: the root
    UNION ALL
    SELECT c.category_id, c.name, c.parent_id, t.depth + 1, t.path || ' > ' || c.name
    FROM categories c JOIN tree t ON c.parent_id = t.category_id   -- recursive step
)
SELECT depth, path FROM tree ORDER BY path;
-- 0 Books | 1 Books > Fiction | 1 Books > Programming | 2 Books > Programming > Databases | ...
```

```
iteration 0: Books
iteration 1: Programming, Fiction            (children of iteration 0)
iteration 2: Databases, Web                  (children of iteration 1)
iteration 3: nothing -> stop
```

The same shape answers "all reports under a manager" in an org chart (`employees.manager_id`). Guard against cycles in graph data: track visited ids in an array (`path_ids || id` and `WHERE NOT id = ANY(path_ids)`) or use the `CYCLE` clause (PostgreSQL 14+). Alternative hierarchy models: materialised path (`'1/2/4'`), nested sets, closure table (read-fast, write-heavy), and the `ltree` extension.

## 5.3 Window functions

A **window function** computes a value over a set of rows related to the current row **without collapsing** them (unlike GROUP BY).

```sql
SELECT order_id, customer_id, placed_at, total,
       row_number() OVER w                         AS nth_order,
       rank()       OVER (ORDER BY total DESC)     AS total_rank,
       lag(total)   OVER w                         AS prev_total,
       sum(total)   OVER w                         AS running_total
FROM orders
WINDOW w AS (PARTITION BY customer_id ORDER BY placed_at);
```

```
customer 7 (partition), ordered by placed_at (the sample data has two orders for customer 7):
 order  total  nth_order  prev_total  running_total
 101    74.50     1         NULL         74.50
 102    35.00     2         74.50       109.50
```

| Function | Meaning |
|---|---|
| `row_number()` | 1,2,3,... unique within partition |
| `rank()` | Ties share a rank, then gaps (1,1,3) |
| `dense_rank()` | Ties share a rank, no gaps (1,1,2) |
| `lag(x, n)` / `lead(x, n)` | Value from n rows before or after |
| `first_value`, `last_value`, `nth_value` | Value at a position in the frame |
| `sum/avg/count(...) OVER` | Running or moving aggregates |
| `ntile(4)` | Quartile buckets |

The **frame** (`ROWS BETWEEN 6 PRECEDING AND CURRENT ROW`) limits which rows are aggregated, giving a 7-row moving average. Note the default frame when `ORDER BY` is present is "range from start to current row, including ties".

"Top N per group" is the classic use:

```sql
SELECT * FROM (
    SELECT b.*, row_number() OVER (PARTITION BY category_id ORDER BY sales_count DESC) AS rn
    FROM books b
) t WHERE rn <= 3;
```

## 5.4 JSONB and GIN indexes

`jsonb` stores parsed JSON in a binary form: indexable and fast to query (plain `json` keeps the text and is rarely preferable). Use it for genuinely variable attributes (product specs that differ by category), not to avoid designing a schema.

```sql
CREATE TABLE products (
    product_id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name       text NOT NULL,
    attrs      jsonb NOT NULL DEFAULT '{}'
);
INSERT INTO products (name, attrs)
VALUES ('Laptop', '{"ram_gb": 16, "tags": ["work","portable"], "dims": {"w": 31, "h": 2}}');

SELECT attrs->'dims'->>'w'                 FROM products;   -- ->> returns text
SELECT * FROM products WHERE attrs @> '{"ram_gb": 16}';     -- containment
SELECT * FROM products WHERE attrs ? 'tags';                -- key exists
SELECT * FROM products WHERE (attrs->>'ram_gb')::int >= 16; -- cast for numeric compare

CREATE INDEX idx_products_attrs ON products USING gin (attrs);              -- supports @>, ?, ?|, ?&
CREATE INDEX idx_products_ram ON products (((attrs->>'ram_gb')::int));      -- expression B-tree for one key
```

| Pros | Cons |
|---|---|
| Flexible shape, no migration per attribute | No FK or type enforcement inside the document (use CHECK constraints sparingly) |
| GIN index on the whole document | Partial updates rewrite the whole value; big documents bloat |
| Good for sparse or evolving data | Planner has weak statistics about inner keys |

Rule: columns you filter, join, or constrain on regularly should be real columns; keep the long tail in JSONB. MySQL has `JSON`, SQL Server has JSON functions over text, Oracle has JSON types, all with less indexing power.

## 5.5 Full-text search

`LIKE '%word%'` cannot use a B-tree and has no stemming or ranking. PostgreSQL has built-in full-text search: a **tsvector** (normalised words with positions) matched by a **tsquery**.

```sql
SELECT to_tsvector('english', 'The quick brown foxes jumped');
-- 'brown':3 'fox':4 'jump':5 'quick':2        (stop words dropped, stems used)

ALTER TABLE books ADD COLUMN search tsvector                        -- blurb is a column of books (Appendix A)
    GENERATED ALWAYS AS (
        setweight(to_tsvector('english', coalesce(title, '')), 'A') ||
        setweight(to_tsvector('english', coalesce(blurb, '')), 'B')
    ) STORED;
CREATE INDEX idx_books_search ON books USING gin (search);

SELECT title, ts_rank(search, q) AS rank
FROM books, websearch_to_tsquery('english', 'database "query plan" -mongodb') AS q
WHERE search @@ q
ORDER BY rank DESC LIMIT 10;
```

For typo tolerance use the `pg_trgm` extension (trigram similarity, also accelerates `LIKE '%abc%'` with a GIN/GiST index). Beyond a certain scale, or for facets, relevance tuning and multi-language analysis, a dedicated search engine (Elasticsearch/OpenSearch, Lucene based) fits better; keep the database as the source of truth and feed the index (see outbox, 6.10).

## 5.6 Views and materialized views

A **view** is a stored query: no data of its own, evaluated each time. It simplifies queries and can hide columns for security.

```sql
CREATE VIEW customer_spend AS
SELECT c.customer_id, c.name, coalesce(sum(o.total), 0) AS spent
FROM customers c LEFT JOIN orders o ON o.customer_id = c.customer_id
GROUP BY c.customer_id, c.name;
```

A **materialized view** stores the result physically; you refresh it.

```sql
CREATE MATERIALIZED VIEW daily_sales AS
SELECT date_trunc('day', placed_at) AS day, sum(total) AS revenue, count(*) AS orders
FROM orders WHERE status <> 'cancelled' GROUP BY 1;

CREATE UNIQUE INDEX ON daily_sales (day);              -- required for CONCURRENTLY
REFRESH MATERIALIZED VIEW CONCURRENTLY daily_sales;    -- readers are not blocked
```

| | View | Materialized view |
|---|---|---|
| Fresh data | Always | As of last refresh |
| Read speed | Same as the underlying query | Fast (indexable) |
| Storage | None | Yes |
| Typical use | Abstraction, security | Dashboards, expensive aggregates |

PostgreSQL has no automatic incremental refresh built in; schedule refreshes (cron, pg_cron) or maintain a summary table yourself. SQL Server "indexed views" and Oracle fast-refresh materialized views are maintained automatically.

## 5.7 Triggers and stored functions (and caution)

A **function** (PL/pgSQL, SQL) stores logic in the database. A **trigger** runs a function automatically before or after INSERT/UPDATE/DELETE.

```sql
CREATE FUNCTION touch_updated_at() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    NEW.updated_at := now();
    RETURN NEW;
END $$;

CREATE TRIGGER trg_books_touch BEFORE UPDATE ON books
FOR EACH ROW EXECUTE FUNCTION touch_updated_at();
```

Good uses: maintaining `updated_at`, audit logging that must not be bypassed, enforcing cross-row invariants a CHECK cannot express.

Why to be cautious:

| Risk | Explanation |
|---|---|
| Hidden behaviour | Writes cause invisible side effects; surprising to developers and ORMs |
| Performance | A row-level trigger runs once per row; bulk loads slow dramatically |
| Debugging and testing | Logic split between app and database; harder to version and test |
| Cascading triggers | Trigger A fires B fires A... |
| Portability | Syntax differs on every engine |

Guidelines: keep triggers small and deterministic; no network calls inside; prefer constraints over triggers, and application or outbox patterns for side effects.

## 5.8 Generated columns

A **generated column** is computed from other columns in the same row and stored, so it can be indexed and cannot drift.

```sql
CREATE TABLE order_items2 (
    quantity   int NOT NULL,
    unit_price numeric(8,2) NOT NULL,
    line_total numeric(10,2) GENERATED ALWAYS AS (quantity * unit_price) STORED
);
```

PostgreSQL 12 to 17 support `STORED` generated columns only. **PG >= 18** adds `VIRTUAL` generated columns (computed when read, taking no storage) and makes virtual the default when you omit the keyword (a verified check: `attgenerated` was `s` for `STORED` and `v` for both the explicit `VIRTUAL` and the default). Use `STORED` if you need to index the column or want it fixed at write time. MySQL and SQL Server support virtual/computed columns too. The expression must be immutable and can reference only the same row; use a view for anything cross-row. Identity columns (`GENERATED ... AS IDENTITY`) are a different feature.

## 5.9 Connection pooling (PgBouncer)

In PostgreSQL each connection is a separate server process using memory (on the order of several MB each) and costing a process switch. Hundreds of app instances each opening dozens of connections will exhaust the server, and the useful concurrency is limited by CPU cores anyway (often a few times the core count).

```
 many app connections                       few real connections
 +-----+ +-----+ +-----+ ... (1000)        +----------+      +------------+
 | app | | app | | app |  ---------------> | PgBouncer| ---> | PostgreSQL |
 +-----+ +-----+ +-----+                   | (pooler) |      | (20-100)   |
                                           +----------+      +------------+
```

| Pool mode | Server connection is returned | Caveats |
|---|---|---|
| Session | When the client disconnects | Least benefit, fewest restrictions |
| Transaction | At each COMMIT/ROLLBACK | Best density; no session state across transactions: session-level advisory locks, `SET`, temp tables, `LISTEN` break; prepared statements need care |
| Statement | After every statement | No multi-statement transactions |

Also: application-side pools (for example HikariCP, pgx pool or your driver's built-in pool) are still useful; size them modestly (a pool of 10 to 30 per instance is common) and set timeouts. A bigger pool is not faster: past the point of CPU saturation it only adds queueing. Other tools: PgBouncer, Pgpool-II, Odyssey, and managed offerings (RDS Proxy and similar). MySQL uses threads and handles many connections more cheaply, but still benefits from pooling.

## 5.10 Table partitioning

**Partitioning** splits one logical table into physical pieces. Queries that filter on the partition key touch only the relevant pieces (**partition pruning**); old data can be dropped instantly by dropping a partition.

```
measurements (parent, holds no rows itself)
   |
   +-- measurements_2026_01  (Jan rows)
   +-- measurements_2026_02  (Feb rows)
   +-- measurements_2026_03  (Mar rows)

WHERE recorded_at >= '2026-02-01' AND recorded_at < '2026-03-01'  -> only the Feb partition is read
```

```sql
-- RANGE (time series)
CREATE TABLE measurements (
    sensor_id   int NOT NULL,
    recorded_at timestamptz NOT NULL,
    value       double precision,
    PRIMARY KEY (sensor_id, recorded_at)     -- PK must include the partition key
) PARTITION BY RANGE (recorded_at);

CREATE TABLE measurements_2026_01 PARTITION OF measurements
    FOR VALUES FROM ('2026-01-01') TO ('2026-02-01');
CREATE TABLE measurements_2026_02 PARTITION OF measurements
    FOR VALUES FROM ('2026-02-01') TO ('2026-03-01');

-- LIST (discrete categories, e.g. region)
CREATE TABLE orders_by_region (order_id bigint, region text, total numeric)
    PARTITION BY LIST (region);
CREATE TABLE orders_eu PARTITION OF orders_by_region FOR VALUES IN ('DE','FR','IT');

-- HASH (spread evenly)
CREATE TABLE sessions (session_id uuid, data jsonb) PARTITION BY HASH (session_id);
CREATE TABLE sessions_p0 PARTITION OF sessions FOR VALUES WITH (modulus 4, remainder 0);

EXPLAIN SELECT * FROM measurements
WHERE recorded_at >= '2026-02-01' AND recorded_at < '2026-03-01';   -- scans only the Feb partition
```

| Method | Choose when |
|---|---|
| Range | Time-based data, retention by age |
| List | Natural categories (region, tenant tier) |
| Hash | No natural key, need even spread (reduce lock or index hotspots) |

Retention is instant, with no bloat and no long `DELETE`: detach and drop the oldest partition (`ALTER TABLE measurements DETACH PARTITION measurements_2026_01;` then `DROP TABLE`; the concurrent form and its restrictions are in 5.16, so do not run it yet if you want to follow 5.15).

Cautions: partitioning is a maintenance and data-lifecycle tool more than a speed-up; queries without the partition key scan all partitions; unique constraints must include the key (details and operations in 5.16); too many partitions (thousands) slow planning; you must create future partitions ahead of time (cron or `pg_partman`). Partitioning is not sharding: all partitions live on one server (sharding is Level 6).

## 5.11 Query tuning checklist

Work top to bottom; stop when fast enough.

```
[ ] 1. Is it actually slow? Measure (pg_stat_statements, EXPLAIN ANALYZE), on realistic data volume.
[ ] 2. Read the plan: Seq Scan on big table? estimates vs actuals far apart?
[ ] 3. Statistics fresh? (ANALYZE; extended statistics for correlated columns)
[ ] 4. Right index? (predicate columns, leftmost prefix, sort order, partial, covering)
[ ] 5. Predicates sargable? ("search-ARGument-able": the column stands alone on one side so an index can be used; no function on the column: WHERE created_at >= ... not date(created_at) = ...)
[ ] 6. Selecting only needed columns? (avoid SELECT *; allows index-only scans, less I/O)
[ ] 7. Joins on indexed, same-typed columns? Implicit casts defeat indexes.
[ ] 8. N+1 or chatty access from the application? Batch.
[ ] 9. Pagination: keyset instead of deep OFFSET?
[ ] 10. Sorting/hash spilling to disk? (work_mem, or index to give order)
[ ] 11. Lock waits or long transactions? (pg_stat_activity, pg_locks)
[ ] 12. Bloat or autovacuum falling behind?
[ ] 13. Rewrite: EXISTS vs IN, remove DISTINCT used to hide a bad join, pre-aggregate.
[ ] 14. Still slow: cache, materialized view, read replica, partition, or denormalise.
```

## 5.12 Schema migrations and zero-downtime changes

Schema changes run on a live system. The challenge: old and new application versions run side by side during a deploy, and some DDL takes locks that block everything.

**Expand / contract** (parallel change) in steps, each independently deployable and reversible:

```
1. EXPAND    add the new column/table (nullable or defaulted); old code ignores it
2. DUAL-WRITE new code writes old and new
3. BACKFILL  copy old data to new in small batches
4. SWITCH    reads move to the new structure; verify
5. CONTRACT  stop writing old; later drop the old column (a separate release)
```

Example: rename `customers.name` to `full_name`. Never `ALTER ... RENAME` while old code runs. Instead add `full_name`, dual-write, backfill, switch reads, then drop `name` in a later release.

Safe and unsafe DDL in PostgreSQL:

| Operation | Safety | Notes |
|---|---|---|
| `ADD COLUMN` nullable, or with a constant `DEFAULT` | Fast (metadata only since PG 11) | Volatile defaults like `random()` still rewrite the table |
| `ADD COLUMN ... NOT NULL` without default | Fails on non-empty table | Add nullable, backfill, then constrain |
| `CREATE INDEX` | Blocks writes while building | Use `CREATE INDEX CONCURRENTLY` (slower, no write lock; cannot run in a transaction block; if it fails it leaves an INVALID index to drop) |
| `ALTER COLUMN TYPE` | Often rewrites the whole table under an exclusive lock | Add a new column and migrate instead; some changes (varchar widening) are metadata-only |
| `SET NOT NULL` | Scans table under lock | Add `CHECK (col IS NOT NULL) NOT VALID`, `VALIDATE CONSTRAINT` (lighter lock), then `SET NOT NULL` (PG 12+ skips the scan) |
| `ADD FOREIGN KEY` / `ADD CHECK` | Validates all rows under lock | Add `NOT VALID`, then `VALIDATE CONSTRAINT` separately |
| `DROP COLUMN` | Fast, but breaks old code | Do it in the contract phase |

```sql
SET lock_timeout = '3s';                       -- fail fast instead of queueing behind a long query
SET statement_timeout = '15min';               -- only for the build

CREATE INDEX CONCURRENTLY idx_orders_status ON orders (status);

ALTER TABLE orders ADD CONSTRAINT fk_orders_customer
    FOREIGN KEY (customer_id) REFERENCES customers (customer_id) NOT VALID;
ALTER TABLE orders VALIDATE CONSTRAINT fk_orders_customer;   -- takes a weaker lock
```

Why `lock_timeout` matters: an `ALTER TABLE` waiting for `ACCESS EXCLUSIVE` queues behind a slow query, and every new query then queues behind the ALTER, so the table appears frozen.

Backfill in batches (small transactions, pause between them, keyed by primary key range) rather than one giant UPDATE:

```sql
ALTER TABLE customers ADD COLUMN full_name text;                        -- expand step
UPDATE customers SET full_name = name
WHERE customer_id BETWEEN $1 AND $2 AND full_name IS NULL;   -- loop over id ranges from the application
```

Keep migrations in version control, run them with a migration tool (for example Flyway, Liquibase or Alembic, or your framework's own), make each one idempotent or tracked, and test them on a production-sized copy. MySQL 8 has `ALGORITHM=INSTANT/INPLACE` online DDL; tools like gh-ost and pt-online-schema-change copy tables in the background.

## 5.13 Multi-tenancy models

A multi-tenant system serves many customers (tenants) from one platform. The central question: how isolated is each tenant's data?

```
A) Shared schema, tenant_id column      B) Schema per tenant           C) Database per tenant
+--------------------------------+      +--------------------+         +---------+ +---------+
| orders                         |      | db                 |         | db_acme | | db_zeta |
| tenant_id | order_id | ...     |      |  schema acme.orders|         |  orders | |  orders |
|   acme    |   1      |         |      |  schema zeta.orders|         +---------+ +---------+
|   zeta    |   1      |         |      +--------------------+
+--------------------------------+
```

| | Shared schema (A) | Schema per tenant (B) | DB per tenant (C) |
|---|---|---|---|
| Isolation | Logical (rules) | Medium | Strongest |
| Cost per tenant | Lowest | Moderate | Highest |
| Tenant count | Millions feasible | Thousands (catalog bloat) | Hundreds to low thousands |
| Migrations | One change | Run per schema | Run per database |
| Noisy neighbour | Hard to contain | Some | Contained (per-tenant resources) |
| Per-tenant backup/restore | Hard | Possible | Easy |
| Data residency, per-tenant encryption | Hard | Hard | Natural |

Model A needs discipline: every table has `tenant_id`, every unique key and index includes it, and every query filters by it. Make the database enforce that with **row-level security** (RLS). The example uses its own small table (the Appendix A bookstore is single-tenant) and a non-superuser role:

```sql
CREATE TABLE tenant_orders (order_id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, tenant_id uuid NOT NULL, total numeric(10,2) NOT NULL);
INSERT INTO tenant_orders (tenant_id, total) VALUES ('7c0e0000-0000-0000-0000-000000000001', 10), ('7c0e0000-0000-0000-0000-000000000002', 20);
CREATE ROLE app_rls LOGIN;
GRANT SELECT, INSERT ON tenant_orders TO app_rls;

ALTER TABLE tenant_orders ENABLE ROW LEVEL SECURITY;
ALTER TABLE tenant_orders FORCE ROW LEVEL SECURITY;            -- applies to the table owner too

CREATE POLICY tenant_isolation ON tenant_orders
    USING      (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
    WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);

-- Per request, inside the transaction (works with transaction pooling):
SET ROLE app_rls;                                              -- stand-in for connecting as the application role
BEGIN;
SELECT set_config('app.tenant_id', '7c0e0000-0000-0000-0000-000000000001', true);   -- true = local to this transaction
SELECT total FROM tenant_orders;                               -- 10.00: only that tenant's rows
COMMIT;
RESET ROLE;
```

**Fail-closed traps.** The obvious policy `tenant_id = current_setting('app.tenant_id')::uuid` fails in two different ways when the setting is missing, and a failure mode you did not plan for becomes an outage:

| Situation | Plain `current_setting('app.tenant_id')::uuid` | With `NULLIF(current_setting('app.tenant_id', true), '')::uuid` |
|---|---|---|
| Setting never defined in this session | `ERROR:  unrecognized configuration parameter "app.tenant_id"` | `current_setting(..., true)` returns NULL: the comparison is NULL, **zero rows** visible |
| Setting defined earlier and now empty (after `RESET` or a transaction-local `set_config` ends, the name stays defined as an empty string) | `ERROR:  invalid input syntax for type uuid: ""` | `NULLIF` turns `''` into NULL: zero rows |

(Both errors and the zero-row result were observed.) Zero rows is the safe failure: nothing leaks and nothing crashes; still log it, because a request that sees no data is a bug in the application. The application role must not be a superuser or have `BYPASSRLS`, or the policy is skipped. Hybrids are common: shared schema for small tenants, dedicated database for large or regulated ones.

## 5.14 Audit, history and temporal data

Three different needs:

| Need | Pattern |
|---|---|
| "Who changed what and when?" | Audit log table |
| "What did this row look like on date X?" | History / temporal table |
| "Keep only the latest state but never lose events" | Event sourcing (an event log is the source of truth) |

**Audit via trigger** (cannot be bypassed by application code):

```sql
CREATE TABLE audit_log (
    audit_id   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    table_name text NOT NULL,
    row_id     text NOT NULL,
    action     text NOT NULL,                -- INSERT / UPDATE / DELETE
    old_data   jsonb,
    new_data   jsonb,
    changed_by text NOT NULL DEFAULT current_user,
    changed_at timestamptz NOT NULL DEFAULT now()
);

CREATE FUNCTION log_book_change() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    INSERT INTO audit_log (table_name, row_id, action, old_data, new_data)
    VALUES ('books',
            coalesce(NEW.book_id, OLD.book_id)::text,
            TG_OP,
            CASE WHEN TG_OP <> 'INSERT' THEN to_jsonb(OLD) END,
            CASE WHEN TG_OP <> 'DELETE' THEN to_jsonb(NEW) END);
    RETURN NULL;                              -- AFTER trigger: return value ignored
END $$;

CREATE TRIGGER trg_books_audit AFTER INSERT OR UPDATE OR DELETE ON books
FOR EACH ROW EXECUTE FUNCTION log_book_change();
```

**Valid-time history table** (a "slowly changing dimension", type 2): never update, close the old row and open a new one.

```
product_prices
+------------+--------+------------+------------+
| product_id | price  | valid_from | valid_to   |
+------------+--------+------------+------------+
| 2          | 50.00  | 2026-01-01 | 2026-06-01 |   closed
| 2          | 54.00  | 2026-06-01 | NULL       |   current (NULL = open ended)
+------------+--------+------------+------------+
```

```sql
CREATE EXTENSION IF NOT EXISTS btree_gist;                  -- lets a gist index compare plain integers with =
CREATE TABLE product_prices (
    product_id bigint       NOT NULL,
    price      numeric(8,2) NOT NULL,
    valid_from date         NOT NULL,
    valid_to   date,                                         -- NULL = open ended
    -- Prevent overlapping periods for the same product (EXCLUDE, see 2.4).
    -- daterange(a, b) with b NULL means "no upper bound". Do NOT use tstzrange here: casting date to
    -- timestamptz depends on the session time zone, so PostgreSQL rejects it:
    --   ERROR:  functions in index expression must be marked IMMUTABLE
    EXCLUDE USING gist (product_id WITH =, daterange(valid_from, valid_to) WITH &&)
);
INSERT INTO product_prices VALUES (2, 50.00, '2026-01-01', '2026-06-01'), (2, 54.00, '2026-06-01', NULL);
INSERT INTO product_prices VALUES (2, 60.00, '2026-05-01', '2026-07-01');
-- ERROR:  conflicting key value violates exclusion constraint "product_prices_product_id_daterange_excl"

-- Price on a date:
SELECT price FROM product_prices
WHERE product_id = 2 AND valid_from <= '2026-03-15' AND (valid_to IS NULL OR valid_to > '2026-03-15');     -- 50.00
```

**PG >= 18: temporal keys.** Version 18 can express the same rule declaratively with `WITHOUT OVERLAPS` on a range column (it uses the same gist machinery and needs `btree_gist` for the non-range column):

```sql
CREATE TABLE product_prices_t (
    product_id bigint NOT NULL, price numeric(8,2) NOT NULL, valid_at daterange NOT NULL,
    PRIMARY KEY (product_id, valid_at WITHOUT OVERLAPS)
);
INSERT INTO product_prices_t VALUES (2, 50.00, '[2026-01-01,2026-06-01)'), (2, 54.00, '[2026-06-01,)');
INSERT INTO product_prices_t VALUES (2, 60.00, '[2026-05-01,2026-07-01)');   -- ERROR:  conflicting key value violates exclusion constraint "product_prices_t_pkey"
```

On older versions use the `EXCLUDE` form above. Note the difference from the table drawing: the range column replaces the pair `valid_from`/`valid_to`.

SQL:2011 defines system-versioned temporal tables (SQL Server and MariaDB implement them; PostgreSQL does not natively, use triggers or an extension). Distinguish **valid time** (when it was true in the real world) from **transaction time** (when the database learned it). Audit tables grow forever: partition by month and archive (5.15). If audit data has personal information, plan for erasure (6.16).

## 5.15 Time-series data and archiving

Time-series data (metrics, events, sensor readings, ride GPS pings) is append-heavy, rarely updated, queried by time range, and valuable mainly when recent.

Strategies, usually combined:

| Strategy | How |
|---|---|
| Time partitioning | Range partitions per day/week/month (5.10); `BRIN` index on the timestamp is tiny and effective for append-only data |
| Tiered retention | Raw data for 30 days; downsampled hourly rollups for 1 year; daily rollups afterwards |
| Rollup tables | A scheduled job (or materialized view) aggregates old partitions, then drops them |
| Compression and columnar storage | Extensions (TimescaleDB) or a purpose-built time-series or columnar store (6.12) |
| Archive to cheap storage | Export old partitions as compressed files (Parquet/CSV) to object storage; keep a catalogue; restore on demand |
| Batch ingest | Multi-row `INSERT` or `COPY` instead of one insert per event |

```sql
CREATE INDEX idx_meas_brin ON measurements USING brin (recorded_at);

-- Prerequisite: the rollup table (measurements and its January partition come from 5.10)
CREATE TABLE measurements_hourly (sensor_id int NOT NULL, hour timestamptz NOT NULL, avg_value double precision, max_value double precision,
                                  PRIMARY KEY (sensor_id, hour));

-- Rollup then archive an old partition
INSERT INTO measurements_hourly (sensor_id, hour, avg_value, max_value)
SELECT sensor_id, date_trunc('hour', recorded_at), avg(value), max(value)
FROM measurements_2026_01 GROUP BY 1, 2;
-- export measurements_2026_01 to object storage, then:
-- then detach and drop the partition: ALTER TABLE measurements DETACH PARTITION measurements_2026_01 CONCURRENTLY; (5.16)
```

Decide retention up front: it drives storage cost and legal exposure. Deleting by `DELETE ... WHERE ts < ...` on a huge table is slow and bloats; dropping partitions is instant (5.10, 5.16).

## 5.16 Partitioning in depth

Section 5.10 introduced the three methods. This section covers the rules and operations that decide whether partitioning helps or hurts (outputs below are from PostgreSQL 18; session time zone UTC).

```
 events (partitioned parent, no rows)
   |-- events_2026_01  [2026-01-01, 2026-02-01)
   |-- events_2026_02  [2026-02-01, 2026-03-01)
   |-- ...
   `-- events_default  (everything that fits no other partition)
```

### Primary keys and unique constraints must include the partition key

Each partition has its own index; PostgreSQL cannot enforce uniqueness across partitions unless the partition key is part of the key (so two equal keys always land in the same partition).

```sql
CREATE TABLE events_bad (event_id bigint PRIMARY KEY, created_at timestamptz NOT NULL) PARTITION BY RANGE (created_at);
-- ERROR:  unique constraint on partitioned table must include all partitioning columns
-- DETAIL:  PRIMARY KEY constraint on table "events_bad" lacks column "created_at" which is part of the partition key.

CREATE TABLE events (
    event_id   bigint GENERATED ALWAYS AS IDENTITY,
    created_at timestamptz NOT NULL,
    kind       text NOT NULL,
    PRIMARY KEY (event_id, created_at)
) PARTITION BY RANGE (created_at);
CREATE TABLE events_2026_01 PARTITION OF events FOR VALUES FROM ('2026-01-01') TO ('2026-02-01');
CREATE TABLE events_2026_02 PARTITION OF events FOR VALUES FROM ('2026-02-01') TO ('2026-03-01');
```

**No global indexes.** Consequence: `event_id` alone is *not* unique. The identity sequence makes collisions unlikely, but the database will accept a duplicate:

```sql
INSERT INTO events (created_at, kind) SELECT timestamptz '2026-01-01' + g * interval '1 day', 'view' FROM generate_series(0, 58) g;
INSERT INTO events OVERRIDING SYSTEM VALUE VALUES (5, '2026-02-15', 'dup');
SELECT event_id, created_at, kind FROM events WHERE event_id = 5 ORDER BY created_at;     -- two rows with event_id 5
```

A lookup by `event_id` alone has no partition key, so it probes every partition's index (a long `Append` in `EXPLAIN`). Keep the key in your queries and APIs (carry `created_at` or an id that encodes time, such as UUIDv7), or use an unpartitioned lookup table.

### The default partition

Rows that match no partition are rejected, unless a **default partition** exists:

```sql
CREATE TABLE events_nodefault (created_at timestamptz NOT NULL) PARTITION BY RANGE (created_at);
CREATE TABLE events_nd_jan PARTITION OF events_nodefault FOR VALUES FROM ('2026-01-01') TO ('2026-02-01');
INSERT INTO events_nodefault VALUES ('2026-05-01');
-- ERROR:  no partition of relation "events_nodefault" found for row
-- DETAIL:  Partition key of the failing row contains (created_at) = (2026-05-01 00:00:00+00).
CREATE TABLE events_default PARTITION OF events DEFAULT;
```

A default partition is a safety net, but it has a cost: creating a new partition scans the default partition to prove no rows belong to the new range, and fails if some do.

```sql
INSERT INTO events (created_at, kind) SELECT timestamptz '2026-03-01' + g * interval '1 day', 'view' FROM generate_series(0, 60) g;   -- lands in the default
CREATE TABLE events_2026_03 PARTITION OF events FOR VALUES FROM ('2026-03-01') TO ('2026-04-01');
-- ERROR:  updated partition constraint for default partition "events_default" would be violated by some row
```

Fix: move the rows. In one transaction detach the default, create the partitions, move the rows, re-attach:

```sql
BEGIN;
ALTER TABLE events DETACH PARTITION events_default;
CREATE TABLE events_2026_03 PARTITION OF events FOR VALUES FROM ('2026-03-01') TO ('2026-04-01');
CREATE TABLE events_2026_04 PARTITION OF events FOR VALUES FROM ('2026-04-01') TO ('2026-05-01');
INSERT INTO events OVERRIDING SYSTEM VALUE SELECT * FROM events_default WHERE created_at < '2026-05-01';
DELETE FROM events_default WHERE created_at < '2026-05-01';
ALTER TABLE events ATTACH PARTITION events_default DEFAULT;
COMMIT;
```

Better: create partitions ahead of time (cron or `pg_partman`) and alert when the default partition is not empty.

### ATTACH PARTITION with a pre-validated CHECK

Loading a big batch straight into a live partition blocks and bloats; instead load a standalone table, then attach it. `ATTACH` must verify every row fits the range, which scans the table under a lock, unless an existing `CHECK` constraint already proves it:

```sql
CREATE TABLE events_2026_05 (LIKE events INCLUDING DEFAULTS);
ALTER TABLE events_2026_05 ADD PRIMARY KEY (event_id, created_at);        -- matching index, so ATTACH does not build one under the lock
INSERT INTO events_2026_05 (event_id, created_at, kind)
SELECT 100000 + g, timestamptz '2026-05-01' + g * interval '1 hour', 'bulk' FROM generate_series(0, 199) g;
ALTER TABLE events_2026_05 ADD CONSTRAINT events_2026_05_range
    CHECK (created_at >= '2026-05-01' AND created_at < '2026-06-01');     -- the proof (can be added NOT VALID, then VALIDATEd)
ALTER TABLE events ATTACH PARTITION events_2026_05 FOR VALUES FROM ('2026-05-01') TO ('2026-06-01');
-- DEBUG:  partition constraint for table "events_2026_05" is implied by existing constraints   (no scan of the new table)
ALTER TABLE events_2026_05 DROP CONSTRAINT events_2026_05_range;          -- now redundant
```

(If a default partition exists, `ATTACH` also scans it for rows belonging to the new range, shown by `DEBUG: verifying table "events_default"`; move any such rows out first.)

### DETACH PARTITION ... CONCURRENTLY

Plain `DETACH` takes an `ACCESS EXCLUSIVE` lock on the parent. For retention and archiving use the concurrent form (PG >= 14), which waits only for a short lock and lets queries continue:

```sql
ALTER TABLE events DETACH PARTITION events_2026_01 CONCURRENTLY;     -- not allowed inside a transaction block
-- ERROR:  cannot detach partitions concurrently when a default partition exists     <- what happens here, because we created events_default above
-- so detach the default first (non-concurrent, or drop it) and retry the concurrent form:
ALTER TABLE events DETACH PARTITION events_default;
ALTER TABLE events DETACH PARTITION events_2026_01 CONCURRENTLY;
DROP TABLE events_2026_01;                                           -- or dump it and archive it first (5.15)
```

Two restrictions to remember: it cannot run in a transaction block, and it is refused while the table has a default partition. If it is interrupted, the partition is left half-detached; finish with `ALTER TABLE ... DETACH PARTITION ... FINALIZE`.

### Pruning and partition-wise joins

Queries that filter on the key touch only matching partitions (**pruning**); everything else scans all of them:

```sql
EXPLAIN (COSTS OFF) SELECT * FROM events WHERE created_at >= '2026-02-10' AND created_at < '2026-02-20';
-- Seq Scan on events_2026_02 events   (one partition)
EXPLAIN (COSTS OFF) SELECT * FROM events WHERE event_id = 5;
-- Append over every partition (Bitmap Index Scan on each *_pkey)
```

When two tables are partitioned **identically on the join key**, PostgreSQL can join partition to partition (smaller hash tables, better parallelism) with `enable_partitionwise_join` (off by default because planning costs more):

```sql
CREATE TABLE pw_orders (order_id bigint NOT NULL, total numeric, PRIMARY KEY (order_id)) PARTITION BY HASH (order_id);
CREATE TABLE pw_items  (order_id bigint NOT NULL, line int NOT NULL, qty int, PRIMARY KEY (order_id, line)) PARTITION BY HASH (order_id);
DO $$ BEGIN FOR i IN 0..3 LOOP
  EXECUTE format('CREATE TABLE pw_orders_%s PARTITION OF pw_orders FOR VALUES WITH (modulus 4, remainder %s)', i, i);
  EXECUTE format('CREATE TABLE pw_items_%s  PARTITION OF pw_items  FOR VALUES WITH (modulus 4, remainder %s)', i, i);
END LOOP; END $$;
INSERT INTO pw_orders SELECT g, g % 100 FROM generate_series(1, 40000) g;
INSERT INTO pw_items  SELECT g, l, 1 FROM generate_series(1, 40000) g, generate_series(1, 3) l;
ANALYZE pw_orders; ANALYZE pw_items;
SET enable_partitionwise_join = on;
EXPLAIN (COSTS OFF) SELECT count(*) FROM pw_orders o JOIN pw_items i USING (order_id);
```

```
 off:  Parallel Hash Join                          on:  Parallel Append
         Hash Cond: (i.order_id = o.order_id)            ->  Parallel Hash Join   (pw_items_1 x pw_orders_1)
         -> Parallel Append (all pw_items_*)             ->  Parallel Hash Join   (pw_items_0 x pw_orders_0)
         -> Parallel Hash -> Parallel Append (all pw_orders_*)   ...  one small join per partition pair
```

Scenario: a 2-billion-row `events` table with 90-day retention. Monthly range partitions pruned by `created_at`, PK `(event_id, created_at)`, partitions created two months ahead, a monitoring check that `events_default` is empty, and retention by `DETACH ... CONCURRENTLY` plus `DROP`.

Exercises: (1) Why can't `event_id` alone be the primary key? (2) Why might creating a new partition fail? (3) What do you give up by having a default partition? Answers: (1) Uniqueness is enforced per partition; including the key guarantees equal keys meet in one partition. (2) Rows already in the default partition fall in the new range. (3) Concurrent detach is unavailable and every new partition must scan the default.

## Level 5 scenario: a category page that must be fast

Requirement: show books in a category and all its subcategories, with an overall ranking, search box, and attributes that vary by product type.

1. Hierarchy: recursive CTE (5.2) to collect the category ids, or a materialised path column for read-heavy trees.
2. Ranking within category: `row_number() OVER (PARTITION BY category_id ORDER BY sales DESC)` (5.3).
3. Variable attributes (screen size, page count): JSONB plus a GIN index (5.4); hot filters promoted to real columns.
4. Search: generated `tsvector` column with GIN (5.5).
5. Expensive sales ranking: materialized view refreshed every few minutes with `CONCURRENTLY` (5.6).
6. Growth: when `book_views` reaches billions of rows, range-partition by month and drop old partitions (5.10).

Each tool is chosen for a stated need, not by default.

## Level 5 exercises

1. Which window function gives ties the same rank without gaps?
2. Why can a recursive CTE loop forever on graph data and how do you prevent it?
3. A migration adds `NOT NULL` column `status` to a 300 million row table. Outline a safe plan.
4. Why is `WHERE date(created_at) = '2026-03-01'` slow on an indexed `created_at`? Rewrite it.
5. When is a GIN index on JSONB a poor choice?
6. Name two reasons a partitioned table may not get faster.
7. Which RLS requirement is easy to forget when the application connects as the table owner?

Answers: (1) `dense_rank()`. (2) Cycles in the data; track visited ids or use `CYCLE`, and bound depth. (3) Add nullable column (fast), set a default for new rows, backfill in batches, add `CHECK (status IS NOT NULL) NOT VALID`, validate, then `SET NOT NULL`, then drop the check. If the new column can have one constant default for every existing row, the one-step route is `ADD COLUMN status text NOT NULL DEFAULT 'new'`, which is metadata-only and instant on PostgreSQL 11+ (a constant default is stored in the catalog, not written to each row); a volatile default or a per-row value still needs the batched plan. (4) The function hides the column from the index. Use `created_at >= '2026-03-01' AND created_at < '2026-03-02'`. (5) Write-heavy documents (large index maintenance), or when you only filter on one or two keys that deserve expression/B-tree indexes. (6) Queries lack the partition key so all partitions are scanned; too many partitions slow planning. (7) The owner bypasses RLS unless `FORCE ROW LEVEL SECURITY` is set (and superusers/`BYPASSRLS` roles always bypass).

---

# Level 6: Distributed and operational

One machine eventually runs out of CPU, disk, memory or availability. Distribution buys scale and resilience and costs complexity: networks fail, clocks drift, and nodes disagree. The level has two halves. **Part 6A** builds the distributed theory and the scale-out techniques: replication, read replicas, consensus, CAP, consistency and quorums, then sharding, consistent hashing, NoSQL, caching, the outbox and analytics storage. **Part 6B** is operations: high availability, backups and recovery, security, PII, monitoring, capacity planning, a hardening checklist, `pg_stat_statements`, and a hands-on lab. Each section ends with a one-line self-check.

```
 6A  Distributed theory and scale           6B  Operations
 6.1  replication        6.7  consistent hashing    6.13 high availability     6.19 other essentials
 6.2  read replicas      6.8  NoSQL families        6.14 backups and PITR      6.20 hardening checklist
 6.3  consensus          6.9  caching               6.15 security              6.21 pg_stat_statements
 6.4  CAP / PACELC       6.10 outbox, CDC           6.16 PII and erasure       6.22 operations lab
 6.5  consistency        6.11 OLTP vs OLAP          6.17 monitoring
 6.6  sharding           6.12 row vs column         6.18 capacity planning
```

Terms you will meet before their section: **RPO** (recovery point objective, how much recent data you can afford to lose, defined fully in 6.14), **LSN** (log sequence number: a position in the WAL), and **failover** (promoting a standby).

## Part 6A: Distributed theory and scale (6.1 to 6.12)



## 6.1 Replication in depth

**Replication** keeps copies of data on several nodes for availability, read scale and disaster recovery.

```
 Leader/follower (primary/replica) replication:

   writes --> [ LEADER ] --WAL / change stream--> [ FOLLOWER 1 ] <-- reads
                  |                              [ FOLLOWER 2 ] <-- reads
                  +--> (reads allowed, usually only for writes + critical reads)
```

In PostgreSQL, **streaming replication** ships WAL records from the primary to standbys that continuously replay them (physical replication: byte-for-byte identical copy). **Logical replication** ships row changes per table (publish/subscribe): it allows different versions, partial copies and cross-system feeds.

### Synchronous, asynchronous, semi-synchronous

```
 Asynchronous:   client -> leader commit -> "OK" ........ later: follower receives
 Synchronous:    client -> leader flush -> follower flush+ack -> "OK"
 Semi-sync /     wait for ONE (or a quorum) of several followers, not all
 quorum commit
```

| Mode | Commit waits for | Data loss on leader crash | Write latency | Availability impact |
|---|---|---|---|---|
| Async | Local flush only | Possible: recent commits not yet shipped (the gap is **replication lag**) | Lowest | Follower outage does not block writes |
| Sync (one standby) | Local flush and standby flush | None (RPO, the acceptable data-loss window defined in 6.14, near 0) | Adds a network round trip | If the standby is down, writes block unless you fall back |
| Quorum / semi-sync (e.g. `ANY 1 (s1, s2, s3)`) | Any N of M standbys | None if one acked copy survives | Moderate | Tolerates standby failures |

PostgreSQL: `synchronous_standby_names = 'ANY 1 (s1, s2)'`. MySQL calls the middle option semi-synchronous replication.

### Lag and what causes it

Replication lag is the delay between a commit on the leader and its visibility on a follower. Causes: slow network, a follower busy with long queries (replay conflicts), a huge transaction or bulk load, under-powered follower disks. Measure it in bytes and in time (`pg_stat_replication`, `pg_last_xact_replay_timestamp()`), and alert on it.

### Topologies

| Topology | Writes accepted at | Strengths | Problems |
|---|---|---|---|
| Single leader | One node | Simple, no write conflicts | Leader is a write bottleneck and failover target |
| Multi-leader | Several nodes (often one per region) | Local writes in each region, tolerates inter-region outage | **Write conflicts**; harder constraints |
| Leaderless (Dynamo style) | Any replica; client or coordinator writes to several | No failover needed, high availability | Quorum reasoning, conflict repair |

```
 Multi-leader:   [Leader EU] <----async both ways----> [Leader US]
                     |                                     |
                 followers                             followers

 Leaderless:     client --write--> replica A, B, C (needs W acks)
                 client <-read--- replica A, B, C (needs R replies)  -> see 6.5
```

### Conflict resolution

When two replicas accept different writes to the same item concurrently:

| Strategy | How it works | Drawback |
|---|---|---|
| Last write wins (LWW) | Highest timestamp wins | Silently drops a write; clocks skew |
| Version vectors / vector clocks | Track causality, detect true concurrency, keep both ("siblings") | Application must merge |
| CRDTs | Data types whose merge is automatic and commutative (counters, sets, registers) | Only fits some data shapes |
| Application merge | Domain rule (union a cart; take max) | You write it |
| Avoid conflicts | Route each record's writes to one home region | Less flexible |

### Split brain and failover

**Failover** promotes a follower when the leader fails. Danger: the old leader is not dead, just unreachable; now two nodes both believe they are leader (**split brain**) and accept diverging writes.

```
   network partition
   [ old leader ]   X   [ follower promoted to NEW leader ]
   clients in zone A         clients in zone B
   both accept writes  ->  divergent histories  -> data loss when one side is discarded
```

Defences: a quorum-based decision (a majority must agree who is leader, 6.3); **fencing** (STONITH, or tokens/epochs so the old leader's writes are rejected by storage and replicas); promote only the most up-to-date follower; automatic tooling (Patroni with a consensus store, managed cloud failover) rather than hand scripts; and a runbook for rejoining the old leader (it usually must be rewound or rebuilt, since it may hold commits the new leader never saw). With async replication, those unreplicated commits are lost: that is the RPO you accepted.

Worked scenario: leader dies with replication lag of 2 seconds. The most advanced follower is promoted; the last 2 seconds of acknowledged commits are gone. Orders placed in that window must be reconciled from application logs or payment-provider events. With quorum-sync commit those commits would have existed on a surviving standby.

**Self-check:** Why can an asynchronous standby lose acknowledged commits after a failover? *(The commit returned before the WAL reached it; the unreplicated tail is the replication lag.)*

## 6.2 Read replicas and read-your-writes

Replicas offload read traffic, but asynchronous replicas can be stale, producing confusing behaviour:

```
 user edits profile   -> write goes to LEADER   (OK)
 page reloads         -> read goes to REPLICA   (lag 300 ms) -> shows OLD profile  "my change vanished!"
```

This violates **read-your-writes** (read-after-write) consistency. Other session guarantees: **monotonic reads** (never see time go backwards: do not alternate between a fresh and a stale replica) and **consistent prefix** (see writes in order).

Fixes:

| Technique | Detail |
|---|---|
| Read from leader after a write | For a short window (a few seconds) or for the user's own data |
| Sticky replica per session | Gives monotonic reads |
| Track a position | The write returns an LSN (WAL position); read from a replica only once it has replayed that LSN, or wait for it |
| Synchronous replicas | Reads cannot be stale but writes slow down |
| Route by criticality | Reports and search to replicas, checkout and balances to leader |

Also remember: a replica applying a long query may cancel it on conflict (`hot_standby_feedback`, `max_standby_streaming_delay`), and replicas do not scale **writes**.

**Self-check:** A user saves a change and the next page shows the old value. Which guarantee failed? *(Read-your-writes.)*

## 6.3 Distributed consensus (Raft and Paxos, overview)

Replicas must **agree** on things: who is leader, the order of log entries, a configuration change. **Consensus** algorithms let a cluster agree despite crashes and message loss, as long as a **majority** (quorum) is alive and can talk.

**Raft** in a diagram (understandable by design; used by etcd, Consul, CockroachDB, TiKV, many others):

```
 Roles: Follower, Candidate, Leader.   Time is divided into numbered TERMS.

 1. Followers expect heartbeats from a leader.
 2. Timeout with no heartbeat -> become Candidate, term+1, ask for votes.
 3. A node grants one vote per term; majority of votes -> new Leader.
 4. Client write -> Leader appends to its log -> sends to followers
 5. When a MAJORITY has stored the entry -> it is COMMITTED -> applied -> client acked.

   client --> [Leader] --append--> [F1] ack
                 |    \--append--> [F2] ack     3 of 5 stored (leader + F1 + F2) => committed
                 |     \-append--> [F3] (down)   even though F3 and F4 are down
                 |      \-append--> [F4] (down)
```

Properties: at most one leader per term; committed entries are never lost; a new leader always has all committed entries (voters refuse candidates with a less complete log). A cluster of 2f+1 nodes tolerates f failures: 3 nodes tolerate 1, 5 tolerate 2. Even sizes add cost without adding tolerance (4 nodes still tolerate 1). A minority partition cannot elect a leader or commit, which prevents split brain at the price of availability there (a CP choice).

**Paxos** (Lamport) solves the same problem with proposers, acceptors and learners in two phases (prepare/promise, accept/accepted); Multi-Paxos chains it into a log. It is harder to understand and implement; Raft was designed as an alternative. Variants: Zab (ZooKeeper), Viewstamped Replication. Other agreement problems built on consensus: leader election, distributed locks, atomic broadcast, replicated state machines (a database log applied in order on every replica).

Rule: do not implement consensus yourself; use a proven library or service. Note that consensus-backed commits cost at least one round trip to a majority, so cross-region consensus has latency in tens to hundreds of milliseconds.

**Self-check:** Why does a 4-node Raft cluster tolerate no more failures than a 3-node one? *(A majority of 4 is 3, so still only one node may fail.)*

## 6.4 CAP and PACELC applied to databases

**CAP theorem:** when a network **Partition** occurs, a distributed system must choose between **Consistency** (linearizable: every read sees the latest write) and **Availability** (every non-failed node answers). Partitions are not optional in a real network, so the real choice is C or A *during a partition*. When there is no partition, you can have both; the common mistake is treating "CA" as a real option for a distributed system.

```
        no partition:  C and A both achievable
        partition:     CP: refuse/err on the minority side to stay correct
                       AP: keep answering on both sides, accept divergence, reconcile later
```

**PACELC** (Abadi) completes the picture: if **P**artition, choose **A** or **C**; **E**lse (normal operation) choose **L**atency or **C**onsistency. Even without failures, synchronous replication costs latency, so there is always a trade.

| System | During partition (PA/PC) | Else (EL/EC) | Notes (defaults; many are tunable) |
|---|---|---|---|
| PostgreSQL / MySQL single leader with async replicas | Leader side stays up; minority replicas stale | EL: async replication for low latency | With sync replication, leans PC/EC |
| MongoDB (replica set, default writes with majority concern in recent versions) | PC: no primary without a majority | EC if you read from primary with majority; EL if you read from secondaries | Tunable read/write concern |
| Cassandra | PA: any replica can accept writes | EL by default (consistency level ONE/QUORUM tunable) | Leaderless, quorum tunable |
| DynamoDB | PA by default | EL with eventually consistent reads; strongly consistent reads are an option (EC) | Global tables use LWW across regions |
| Google Spanner | PC | EC: pays latency (TrueTime commit-wait, Paxos across replicas) for external consistency | Needs special clock hardware |
| etcd / ZooKeeper | PC | EC | Raft/Zab |
| Redis (single primary with async replicas) | Can lose acknowledged writes on failover | EL | Replicas async |

Classification is approximate and configuration-dependent: read the vendor's current documentation before relying on any cell.

**Self-check:** What does a CP system do on the minority side of a partition? *(It refuses requests rather than risk inconsistent answers.)*

## 6.5 Consistency models and quorum maths

From strongest to weakest (more guarantees mean more coordination and latency):

| Model | Guarantee | Example |
|---|---|---|
| Linearizable (strong) | Operations appear in a single real-time order; a read returns the latest completed write | Single-node DB; consensus-backed reads (Spanner, etcd) |
| Sequential | A single order agreeing with each client's program order, not necessarily real time | Some replicated logs |
| Causal | Cause precedes effect everywhere (a reply is never seen before the post it answers) | Some document stores, CRDT systems |
| Session guarantees | Read-your-writes, monotonic reads, within one session | Cloud DB "session consistency" |
| Eventual | If writes stop, all replicas converge | Leaderless stores, DNS, caches |

**Quorum maths.** With N replicas, a write waits for W acknowledgements and a read queries R replicas.

```
  If  R + W > N   then every read set overlaps every write set in at least one replica,
                  so a read sees the latest acknowledged write (given a way to pick the newest version).

  N=3, W=2, R=2:   write set {A,B}   read set {B,C}   overlap = B   -> consistent
  N=3, W=1, R=1:   write set {A}     read set {C}     no overlap     -> may be stale (fast)
```

| N | W | R | Behaviour |
|---|---|---|---|
| 3 | 2 | 2 | Strong-ish; tolerates 1 replica down for both reads and writes (the classic setting) |
| 3 | 3 | 1 | Fast reads, writes stop if any replica is down |
| 3 | 1 | 3 | Fast writes, reads stop if any replica is down |
| 3 | 1 | 1 | Fastest, eventual consistency, no failure impact on availability |
| 5 | 3 | 3 | Tolerates 2 failures |

Caveats: R + W > N gives recency only if the "newest" version can be identified (timestamps or version vectors), and edge cases remain: sloppy quorums and hinted handoff (writes accepted by stand-in nodes), concurrent writes, failed partial writes. It is not the same as linearizability unless the system adds read repair and ordering guarantees.

Worked scenario: N=3, W=2, R=1 and replica C was down during a write, so C holds stale data. A read hitting only C returns stale data (R+W=3, not > N). Raising R to 2 guarantees overlap with {A,B}, or enabling **read repair** fixes C when it is found stale. **Anti-entropy** (Merkle-tree comparison) repairs replicas in the background.

**Self-check:** With N=5, W=2 and R=2, can a read miss the latest write? *(Yes: R+W = 4, not more than 5.)*

## 6.6 Sharding in depth

**Sharding** (horizontal partitioning across servers) splits data so that each node holds a subset. Use it when a single primary cannot hold the data or sustain the writes even after indexing, caching, read replicas, partitioning and bigger hardware. It is a last resort: it breaks joins, transactions and simplicity.

```
 application / router
     |  shard key -> which shard?
     +--> [Shard 1: customers A-H]   (its own primary + replicas)
     +--> [Shard 2: customers I-P]
     +--> [Shard 3: customers Q-Z]
```

### Strategies

| Strategy | How | Pros | Cons |
|---|---|---|---|
| Range | Key ranges per shard (ids 1-1M, 1M-2M; dates) | Range scans stay local; simple | Hot spot on the newest range; uneven sizes |
| Hash | `hash(key) mod N` picks the shard | Even spread | Range queries scatter; changing N moves almost everything |
| Directory / lookup | A mapping table says key (or tenant) -> shard | Total flexibility, move tenants individually | The directory is a critical dependency; extra hop (cache it) |
| Consistent hashing | Nodes and keys placed on a ring (6.7) | Adding/removing a node moves only a small fraction | More machinery; load can be uneven without virtual nodes |
| Geo | By region/country | Latency, data residency | Uneven, cross-region users |

```
 hash mod N, N=3 -> 4:   key 17:  17 mod 3 = 2   but   17 mod 4 = 1   => most keys change shard
```

### Choosing a shard key

A good shard key has **high cardinality**, spreads writes **evenly**, matches the **most common query predicate** (so a query hits one shard), and rarely changes.

| Candidate | Verdict |
|---|---|
| `customer_id` (tenant) in a B2B app | Good: most queries are per tenant; one tenant's data together |
| `created_at` | Bad: all new writes hit the newest shard (hot) |
| `country` | Poor: a few huge values, low cardinality |
| Auto-increment id with range sharding | Hot tail shard; hash it or use a composite |
| `user_id` for a social app | Good for the user's own data; the follow graph crosses shards |

### Hot shards and hot keys

Uneven load: a celebrity account, a tenant 100x bigger than the rest, or a time-ordered key. Mitigations: hash instead of range, add a random suffix (**key salting**: `user_42#0..9`, read all ten and merge), split the hot shard further, move big tenants to dedicated shards (directory), cache hot reads.

### Cross-shard queries and transactions

```
 SELECT ... WHERE customer_id = 7              -> one shard (router sends it directly)
 SELECT count(*) FROM orders WHERE status=...  -> scatter-gather: ask ALL shards, merge results
                                                  (latency = slowest shard; cost grows with N)
 JOIN between tables sharded on different keys -> expensive: co-locate related tables on the SAME key
 transfer money between accounts on 2 shards   -> distributed transaction (below)
```

Design rules: shard related tables on the same key (co-location, so joins stay local); replicate small reference tables to every shard; avoid global unique constraints and global secondary indexes where possible (a global unique email check needs a lookup service or a dedicated table sharded by email).

### Resharding

Growth means splitting shards. Approaches: pre-split into many **logical shards** (say 1,024) mapped onto few physical servers, then move logical shards between servers without rehashing keys; use consistent hashing or a directory; copy in the background with change capture (6.10), then switch routing with a short cut-over. Plan this on day one: resharding a live system is among the hardest operations in databases.

### Distributed transactions: 2PC vs saga

**Two-phase commit (2PC)** gives atomic commit across nodes with a coordinator:

```
 Phase 1 (prepare):  coordinator -> all participants: "can you commit?"
                     each writes PREPARED to its log, holds locks, replies YES/NO
 Phase 2 (commit):   all YES  -> coordinator logs COMMIT, tells all to commit
                     any NO   -> coordinator tells all to ABORT

   [Coord] --prepare--> [Shard A] YES
           --prepare--> [Shard B] YES   --commit--> A, B
   Problem: coordinator crashes after prepare -> participants are BLOCKED holding locks
```

A **saga** replaces one big transaction with a sequence of local transactions, each with a **compensating action** that undoes it if a later step fails:

```
 1. Reserve stock (shard A)       compensate: release stock
 2. Charge payment (service B)    compensate: refund
 3. Create shipment (service C)   compensate: cancel shipment
 failure at step 3 -> run compensations for 2 then 1 (in reverse)
```

| | 2PC | Saga |
|---|---|---|
| Atomicity | True all-or-nothing | Eventual: intermediate states are visible |
| Isolation | Holds locks across the protocol | None: other readers see partial progress (design for it with "pending" states) |
| Failure behaviour | Can block on coordinator failure | Never blocks, but compensations may fail and need retries |
| Latency/throughput | Slower, lock contention | Better |
| Availability | Lower (all participants needed) | Higher |
| Complexity | Protocol in the database/driver (XA, Spanner, Citus) | Business logic: write and test compensations, idempotent steps |
| Fits | Few participants, same trust domain, short transactions | Microservices, long-running business processes |

Prefer designs that avoid cross-shard transactions at all (choose the shard key so the common transaction touches one shard). Modern distributed SQL databases (Spanner, CockroachDB, YugabyteDB, TiDB) provide cross-shard ACID using consensus plus 2PC or similar, hiding but not removing the cost.

### How many shards? Choosing and changing the shard count

The most expensive sharding decision is a number: how many pieces to cut the data into. It is hard to change later, so understand it before you commit. Four terms first:

| Term | Meaning |
|---|---|
| **Logical shard** (also bucket, slot, virtual shard) | A fixed slice of the key space, numbered `0 .. L-1`. A key's logical shard never changes: `shard = hash(key) mod L` |
| **Physical shard / server** | A machine (with its own replicas) that stores one or more logical shards |
| **Shard map / directory** | The table `logical shard -> server`, consulted by the router. Changing it moves data without re-hashing keys |
| **Over-sharding** | Deliberately choosing many more logical shards than servers today, so you can add servers later by moving whole shards |

#### 1. Why not simply `hash(key) % servers`

With `servers = N`, adding one server changes the divisor, and about `N/(N+1)` of all keys land on a different server:

```
 key   % 4   % 5   moved?        4 servers -> 5 servers, 10 sample keys (1..10):
  1     1     1     no
  2     2     2     no           7 of the 10 keys moved (70%).
  3     3     3     no           Over a large key set the fraction is 80% (4/5):
  4     0     4     yes          nearly all data must be copied before the new server helps.
  5     1     0     yes
  6     2     1     yes
  7     3     2     yes
  8     0     3     yes
  9     1     4     yes
 10     2     0     yes
```

The fix is one level of indirection. Hash into a **fixed** number `L` of logical shards that never changes, and keep a small table that says which server holds which shard. Scaling out moves whole shards between servers and never re-hashes a key.

```
   key --hash mod 480--> logical shard 0..479 --shard map--> server

   12 servers x 40 shards each                       16 servers x 30 shards each
   +------+------+-----+------+                      +-----+-----+-----+-----+-----+-----+
   | S1   | S2   | ... | S12  |        move          | S1  | S2  | ... | S12 | S13 | ... | S16 |
   | 40   | 40   |     | 40   |   ===  120  ===>     | 30  | 30  |     | 30  | 30  |     | 30  |
   | shrd | shrd |     | shrd |   whole shards       | shrd| shrd|     | shrd| shrd|     | shrd|
   +------+------+-----+------+   (25% of the data)  +-----+-----+-----+-----+-----+-----+
```

Each old server gives away 10 of its 40 shards, so 120 of 480 shards (25%, the theoretical minimum: 4 of 16 servers are new) move, and the other 75% of the data never moves.

A runnable model in PostgreSQL (the `hashtextextended` function is an **internal, undocumented** helper whose output may change between major versions: fine for a demonstration, but a real router should use a hash fixed in your own application code, for example murmur3 or xxHash):

```sql
CREATE TABLE shard_map (shard_id integer PRIMARY KEY CHECK (shard_id BETWEEN 0 AND 479), server_id integer NOT NULL);
INSERT INTO shard_map SELECT s, s % 12 + 1 FROM generate_series(0, 479) s;           -- 12 servers, 40 shards each

CREATE FUNCTION shard_of(key text, shards integer DEFAULT 480) RETURNS integer LANGUAGE sql IMMUTABLE PARALLEL SAFE
AS $$ SELECT (abs(hashtextextended(key, 0) % shards))::integer $$;
SELECT shard_of('customer:7'), shard_of('customer:8'), shard_of('customer:7');         -- 202 | 360 | 202  (stable per key; values depend on the hash)

-- Distribution of 100,000 sample keys over the 480 logical shards: about 208 each
SELECT min(n), max(n), round(avg(n), 1) AS avg, round(stddev(n), 1) AS sd
FROM (SELECT shard_of('user:' || g) AS shard_id, count(*) AS n FROM generate_series(1, 100000) g GROUP BY 1) t;
--  min 162 | max 250 | avg 208.3 | sd 13.9

-- ... and over the servers through the map: about 8,350 keys per server
SELECT server_id, count(*) AS shards, sum(n) AS keys
FROM shard_map m JOIN (SELECT shard_of('user:' || g) AS shard_id, count(*) AS n FROM generate_series(1, 100000) g GROUP BY 1) k USING (shard_id)
GROUP BY server_id ORDER BY server_id;                        -- 40 shards and 8,3xx to 8,4xx keys on each of the 12 servers

-- Grow to 16 servers: every old server hands its shards 31..40 to the four new servers; only shard_map changes
CREATE TEMP TABLE shard_map_new AS
WITH ranked AS (SELECT shard_id, server_id, row_number() OVER (PARTITION BY server_id ORDER BY shard_id) AS rn FROM shard_map),
     moving AS (SELECT shard_id, row_number() OVER (ORDER BY server_id, shard_id) AS mv FROM ranked WHERE rn > 30)
SELECT r.shard_id, r.server_id AS old_server, coalesce(13 + (m.mv - 1) % 4, r.server_id)::integer AS new_server
FROM ranked r LEFT JOIN moving m USING (shard_id);
SELECT count(*) FILTER (WHERE new_server <> old_server) AS shards_moved, count(*) AS total FROM shard_map_new;     -- 120 | 480
SELECT new_server, count(*) AS shards FROM shard_map_new GROUP BY 1 ORDER BY 1;                                  -- 30 on every one of the 16 servers
```

The spread between shards (162 to 250 keys per shard for 100,000 keys) is the normal random variation of hashing; it shrinks as keys per shard grow.

#### 2. Sizing the count

Work from capacity, then add headroom:

```
 storage:     60 TB total / about 500 GB comfortable per shard  = 120 shards
 throughput:  240,000 writes/s / about 2,000 writes/s per shard = 120 shards
 need today:  max(120, 120) = 120      growth and skew headroom x 3 to 4  -->  360 to 480
 pick:        480   (divisible by many server counts, see the next table)
```

Hard constraints on top of the arithmetic:

| Constraint | Why it matters |
|---|---|
| Count must exceed the **largest** future server count | You can never have more servers than logical shards: 480 shards cap you at 480 servers (and 1 shard per server leaves no room to rebalance) |
| Shard size bounds recovery time | A 200 GB shard restores or rebuilds a replica in minutes to an hour; a 20 TB shard takes many hours to days (approximate; depends on hardware). Smaller shards also make moves cheaper and fail smaller |
| Per-shard overhead | Each shard costs connections, memory (caches, catalogs), file handles, monitoring and backup jobs. Thousands of shards per server get expensive |
| Fan-out | A query without the shard key must ask every shard (6.6 scatter-gather); the more shards, the more work and the worse the tail latency |
| Fencing / STONITH | Making sure a deposed leader can no longer write ("shoot the other node in the head"), by tokens/epochs or by cutting its power or storage access |

#### 3. Which numbers work

| Choice | Example | Properties |
|---|---|---|
| Power of two | 256, 512, 1024, 16,384 (Redis Cluster uses 16,384 hash slots) | `hash & (L-1)` is a bit mask, no division; halving and doubling are clean; only divides evenly among 2^k servers |
| Highly divisible | 360, 480, 720, 840 | Divides evenly by many server counts (3, 5, 6, 12, 16, ...) |
| Prime | 509, 997 | Valid, but never divides evenly among servers (always a remainder), and a split cannot be done cleanly |
| Very small | 8 or 16 | Caps the number of servers; coarse, lumpy balance |
| Very large | 100,000+ | Too much per-shard overhead and map size; fan-out hurts |

`480 = 2^5 x 3 x 5` has 24 divisors: 1, 2, 3, 4, 5, 6, 8, 10, 12, 15, 16, 20, 24, 30, 32, 40, 48, 60, 80, 96, 120, 160, 240, 480. Any server count from that list gets exactly equal shards (12 servers x 40, 16 x 30, 20 x 24, 24 x 20). A count that is not a divisor still works, only slightly unevenly:

```
 480 shards on 7 servers:   69 69 69 69 68 68 68      spread 1.5% (69 vs 68)
 8 shards on 3 servers:     3  3  2                   the busiest server holds 50% more than the lightest (3 vs 2): a 33% overload relative to the average of 2.67
```

(Using `shard % servers` to build the first map is a quick way to see it: `SELECT s % 7, count(*) FROM generate_series(0, 479) s GROUP BY 1`.) More logical shards per server smooth load because each shard is a small share. A **hot key** stays in one shard whatever the count: more shards do not help one celebrity row; salt the key (6.6) or split that tenant out.

#### 4. Why changing the count is hard, and how to do it anyway

Changing `L` changes `hash mod L` for most keys, so nearly every row would have to move (the same 80% effect as before, now between shards). That is why `L` is chosen once, generously. If you must change it:

```
 Split by doubling (L = 4 -> 8, a power of two):   key k : old shard = k mod 4,  new shard = k mod 8
   old shard i becomes new shards i and i+4:  rows with (k mod 8) = i stay as shard i, the rest go to i+4
   so every shard is split in two, and nothing moves between unrelated shards (checked: keys 100..105 -> shard_4 0..3,0,1 and shard_8 4..7,0,1, each one of i, i+4)
```

Online procedure, the same expand/contract recipe as case study C5 (5.12): (1) create the new layout (more shards, or new servers) empty; (2) start dual-writing new changes to old and new owner; (3) backfill history in batches, locking or re-verifying source rows so a concurrent delete cannot be undone; (4) verify counts and checksums per shard; (5) switch reads, then writes, by changing the shard map entry for one shard at a time; (6) stop dual-write and drop the old copy after a safety window. Moving a whole logical shard (the over-sharding design) is the same procedure on one shard at a time, which is what makes it routine rather than an emergency.

#### 5. Alternatives that avoid a fixed number

| Approach | How growth works | Moves on growth | Notes |
|---|---|---|---|
| Hash with fixed logical shards + shard map | Move whole shards | Only the moved shards (e.g. 25% for 12 -> 16) | Simple; the number is a permanent design limit |
| Consistent hashing with virtual nodes (6.7) | New node takes many small arcs from all nodes | About K/N of K keys (1/N of the data) | No map table; Cassandra, DynamoDB-style |
| Range or directory sharding with automatic split/merge | The system splits a range that grows or heats up, and moves it | Only the split range | HBase regions, MongoDB chunks, Spanner and CockroachDB ranges; needs a metadata service and balancer |

#### 6. Decision checklist and common mistakes

```
[ ] Did indexes, caching, read replicas and in-database partitioning (5.10, 5.16) fail to solve the problem?  If not: do not shard.
[ ] Is there a shard key that appears in most queries and spreads load (high cardinality, rarely changes)?
[ ] Is the logical shard count a highly divisible number well above the largest server count you expect?
[ ] Is shard size within what you can back up and restore in your RTO (6.14)?
[ ] Is the shard map strongly consistent (a small replicated database or consensus store) and cached by the routers?
[ ] Is there a tested procedure to move one shard online?
```

Most systems should not shard at all. If you must, a sensible starting point is **64 to 512 logical shards** (a highly divisible number such as 120, 240 or 480, or a power of two such as 256 or 512), a handful of servers, and a shard map you can edit. Common mistakes: a prime shard count; fewer logical shards than the servers you will want later; treating "shard" and "server" as the same thing; a shard map that is eventually consistent or never cached (two routers disagree about where a key lives, or every query pays an extra lookup); and a low-cardinality shard key such as `country` or `status`, which creates a few huge shards no count can balance.

Scenario: a multi-tenant product starts on 3 servers. Choosing 480 logical shards hashed on `tenant_id` lets it grow to 4, 5, 6, 8, 10, 12, 16, 20 or 24 servers by moving shards, with a shard map in a small replicated database.

Exercises: (1) 360 logical shards on 8 servers: how many shards does each server hold? (2) Why does `hash(key) % servers` with 4 -> 5 servers move about 80% of keys, but the shard-map design moves only the shards you choose? (3) A single tenant generates 30% of all traffic; will more shards help? Answers: (1) 45 each (360 = 8 x 45): 360 is divisible by 8. (2) The divisor changes for every key in the first case; in the second, the key to shard function never changes, only the table that maps a shard to a server does. (3) No: all of that tenant's keys hash to the same shard; give it a dedicated shard/server through the map or split its key space with a sub-key.

**Self-check:** Why is `created_at` a poor shard key? *(All new writes land on the newest shard: a hot spot.)*

## 6.7 Consistent hashing and virtual nodes

Problem: with `hash(key) mod N`, changing N remaps nearly every key. **Consistent hashing** maps both nodes and keys onto a circular hash space (a ring); each key belongs to the first node clockwise from it.

```
                     0 / 2^32
                       .---.
                  0 / 2^32
          N3 *   .-------.   * k1            clockwise order around the ring:
              .'           '.                   k1 -> N1 -> k2 -> N2 -> k3 -> N3 -> (back to k1)
        k3 * |               | * N1
             |     ring      |               a key belongs to the first node met going clockwise:
              '.           .'                   k1 --> N1      k2 --> N2      k3 --> N3
        N2 *    '.-------.'   * k2
```

Adding node N4 between N3 and N1 only takes over the keys between N3 and N4 from N1; roughly `1/N` of keys move, instead of almost all.

With only a few nodes, ring positions are uneven and one node may own a huge arc. **Virtual nodes** (vnodes) fix this: each physical server owns many (for example 100 to 256) small points on the ring.

```
 ring positions (letters = which physical node owns the point):
   A1  B1  C1  A2  C2  B2  A3  B3  C3 ...      (each node appears many times, scattered)

 Benefits:  load evens out (law of large numbers)
            a failed node's load spreads over ALL other nodes, not just its neighbour
            heterogeneous machines get more vnodes if they are bigger
 Replication: store each key on the next R distinct physical nodes clockwise (the "preference list")
```

Used in Dynamo-style systems (Cassandra, DynamoDB internals, Riak) and distributed caches. Alternatives with similar goals: rendezvous (highest random weight) hashing, and fixed hash slots (Redis Cluster uses 16,384 slots mapped to nodes, moved slot by slot).

Worked scenario: a 4-node cache is expanded to 5. With `mod N`, about 80% of keys land on a different node (a cache stampede on the database). With consistent hashing, about 20% move.

**Self-check:** Why give each physical node many virtual nodes? *(Even load, and a failed node's load spreads over all the others.)*

## 6.8 NoSQL families, comparison and polyglot persistence

| Family | Data model | Examples | Choose when | Avoid when |
|---|---|---|---|---|
| Key-value | key -> opaque value | Redis, DynamoDB, Memcached, etcd | Sessions, caches, counters, simple lookups by key at huge scale, leader locks | You need queries by value, joins |
| Document | key -> JSON-like document with nested data, indexable | MongoDB, Couchbase, Firestore | Aggregate-shaped data read/written as a unit (product, profile, CMS), evolving schema | Many-to-many relationships, multi-document transactions as the norm |
| Wide-column | rows with flexible columns grouped in families; partition key + clustering key; LSM storage | Cassandra, ScyllaDB, HBase, Bigtable | Massive write-heavy, time-ordered or per-key data, multi-region availability, known query patterns | Ad-hoc queries, joins, strong consistency needs |
| Graph | nodes and edges with properties | Neo4j, Amazon Neptune, JanusGraph | Relationship-heavy traversal (recommendations, fraud rings, network topology) | Simple tabular data, bulk analytics |
| Time-series | values keyed by time and series tags, with compression and rollups | TimescaleDB, InfluxDB, Prometheus, ClickHouse (also columnar) | Metrics, IoT, monitoring, financial ticks | General transactional data |
| Search | Inverted index, relevance scoring | Elasticsearch, OpenSearch, Solr | Full-text, faceting, log search | System of record |
| Relational | Tables, joins, constraints | PostgreSQL, MySQL, SQL Server | Default for structured data and transactions | Extreme horizontal write scale on its own |
| Distributed SQL | Relational API on a sharded, consensus-replicated store | Spanner, CockroachDB, YugabyteDB, TiDB | Relational model with horizontal scale and multi-region consistency | Small apps (needless complexity and cost) |

Comparison on key axes (typical, not absolute):

| | Relational | Document | Key-value | Wide-column | Graph |
|---|---|---|---|---|---|
| Joins / ad-hoc queries | Excellent | Limited | None | None | Traversals excellent |
| Multi-row transactions | Excellent | Improving | Limited | Limited | Varies |
| Horizontal write scale | Hard (sharding) | Good | Excellent | Excellent | Hard |
| Schema flexibility | Migrations needed | High | Total | Medium | Medium |
| Typical consistency | Strong | Tunable | Tunable | Tunable | Strong (single node) |

**Polyglot persistence:** use several stores, each for what it does best, with one **system of record**:

```
            writes                    +--> [Search index]   (derived, rebuildable)
 [App] -----------> [PostgreSQL] --CDC+--> [Cache]          (derived)
   ^               (source of truth)  +--> [Warehouse]      (derived, analytics)
   |                                  +--> [Queue/stream]   (integration)
   +-- reads: cache, search, or database as appropriate
```

Cost: more systems to operate, secure, back up and keep in sync. Rule: derived stores must be rebuildable from the source of truth; avoid dual writes (see 6.10).

**Self-check:** Which family fits "friends of friends" traversals? *(Graph.)*

## 6.9 Caching in front of a database

A cache holds frequently read results in fast memory (Redis, Memcached, in-process) to cut latency and database load.

| Pattern | Flow | Notes |
|---|---|---|
| Cache-aside (lazy) | App checks cache; on miss reads DB and fills cache | Most common; app owns logic |
| Read-through | Cache layer loads from DB itself | Simpler app |
| Write-through | Writes go to cache and DB together | Consistent cache, slower writes |
| Write-behind | Write to cache, flush to DB later | Fast, risk of loss |

```
 read:   app -> cache hit? -- yes --> return
                    | no
                    v
                 database -> store in cache with TTL -> return
 write:  app -> database (commit) -> DELETE cache key     (invalidate, don't update, avoids races)
```

Hard parts: **invalidation** (stale data; use TTLs plus explicit deletes), **cache stampede** (a hot key expires and thousands of requests hit the DB: lock/single-flight, jittered TTLs, serve stale while refreshing), **penetration** (requests for non-existent keys: cache negative results), and **hot keys**. Never treat a cache as the only copy. Cache what is read-heavy, expensive, and tolerant of slight staleness; measure the hit ratio.

**Self-check:** Why invalidate (delete) the cache key on write instead of updating it? *(Concurrent writers can leave a stale value behind; deletion lets the next read refill it.)*

## 6.10 Outbox pattern and change data capture

**Dual-write problem:** a service updates its database and then publishes an event to a message broker. If it crashes between the two, or the second fails, the systems disagree (the order exists but no event, or an event for a rolled-back order). There is no transaction spanning a database and a broker.

**Outbox pattern:** write the event into an `outbox` table **in the same transaction** as the business change; a separate relay publishes outbox rows to the broker and marks them sent.

```
 BEGIN;
   INSERT INTO orders (...) ...;
   INSERT INTO outbox (event_id, topic, payload) VALUES (gen_random_uuid(), 'order.created', '{...}');
 COMMIT;                                    -- atomic: both or neither

 relay (poll or CDC):  SELECT ... FROM outbox WHERE published_at IS NULL ORDER BY id
                       FOR UPDATE SKIP LOCKED LIMIT 100;  -> publish -> UPDATE ... SET published_at = now()
```

The relay gives **at-least-once** delivery (it may publish twice if it crashes after publishing but before marking), so consumers must be **idempotent** (4.9: record processed `event_id`).

**Change data capture (CDC)** reads the database's own change log (WAL via logical decoding; MySQL binlog) and turns every committed change into an event, with no polling and no application change. Tools: Debezium, native logical replication, cloud DMS. Uses: feed search indexes, caches and warehouses; the outbox relay; migrations (6.6 resharding, case study C5).

```
 [PostgreSQL] --WAL--> [logical decoding / Debezium] --events--> [Broker] --> search, cache, warehouse
```

**Self-check:** Why must outbox consumers be idempotent? *(Delivery is at-least-once: a relay crash after publish causes a repeat.)*

## 6.11 OLTP vs OLAP

| | OLTP (transactions) | OLAP (analytics) |
|---|---|---|
| Workload | Many small reads/writes of a few rows by key | Few huge scans, aggregates over many rows |
| Latency goal | Milliseconds | Seconds to minutes acceptable |
| Concurrency | Thousands of short transactions | Few heavy queries |
| Schema | Normalised | Denormalised: star or snowflake schema |
| Data | Current state | Historical, integrated from many sources |
| Storage | Row store | Column store |
| Examples | PostgreSQL, MySQL | BigQuery, Snowflake, Redshift, ClickHouse, DuckDB |

Running heavy reports on the OLTP primary harms users. Options: a read replica, then a **warehouse** loaded by ETL/ELT or CDC. **Star schema**:

```
                 dim_date          dim_customer
                     \                /
                      \              /
   dim_product ------- fact_sales ---- dim_store
                    (one row per sale line:
                     date_id, customer_id, product_id, store_id, quantity, amount)
```

Facts are narrow numeric measurements at a fixed grain; dimensions describe them. **HTAP** systems try to serve both from one engine; they involve compromises.

**Self-check:** Why keep heavy reports off the OLTP primary? *(Long scans compete with short transactions for I/O, cache and locks.)*

## 6.12 Row vs column storage

```
 Table:  id | country | amount          Row store (pages hold whole rows):
         1  | IN      | 10                [1,IN,10][2,US,25][3,IN,7][4,DE,12]
         2  | US      | 25
         3  | IN      | 7              Column store (one file per column):
         4  | DE      | 12                id:      [1,2,3,4]
                                          country: [IN,US,IN,DE]  -> compressible (dictionary/run-length)
                                          amount:  [10,25,7,12]
```

Query `SELECT sum(amount) FROM sales WHERE country = 'IN'`: the column store reads only the `country` and `amount` columns (a fraction of the bytes), compresses well because similar values sit together, and processes in vectorised batches. Fetching one whole row, or updating one row, is cheap in a row store and costly in a column store (touches many files). So: OLTP uses row stores, analytics uses column stores. Columnar formats on object storage (Parquet, ORC) power data lakes. PostgreSQL stays a row store unless extended (Citus columnar, TimescaleDB compression).

**Self-check:** Why does `sum(amount)` read fewer bytes in a column store? *(It reads only the needed columns, and they compress well.)*

## Part 6B: Operations (6.13 to 6.22)

## 6.13 High availability

**Availability** is the fraction of time the service works. Rough yearly downtime allowed: 99% about 3.65 days; 99.9% about 8.8 hours; 99.99% about 53 minutes; 99.999% about 5 minutes.

```
        +------------ virtual IP / DNS / proxy (single endpoint) ------------+
        |                                                                     |
   [ PRIMARY ] ==sync/quorum==> [ STANDBY (zone B) ]    [ STANDBY (zone C) ]
        ^                                |
   health checks + consensus store (etcd/Consul) decide who is primary
```

HA ingredients: redundancy across failure domains (different machines, racks, availability zones), automatic detection and failover, a stable endpoint for clients, connection retry logic in the application (connections drop during failover; make writes idempotent so retries are safe), and regular failover drills. HA protects against hardware failure, not against bad deletes or corruption (replicas faithfully replicate `DROP TABLE`): HA is not backup.

**Self-check:** Why is high availability not a backup? *(Replicas faithfully copy a `DROP TABLE` or a bad update.)*

## 6.14 Backups, PITR and recovery objectives

Backups protect against what replication cannot: human error, corruption, malicious deletion, a bad migration.

| Type | What | Pros | Cons |
|---|---|---|---|
| Logical (`pg_dump`, mysqldump) | SQL or data export | Portable across versions, per-table restore | Slow for big databases, no point-in-time by itself |
| Physical (`pg_basebackup`, snapshots) | Copy of data files | Fast restore of the whole cluster | Same major version and platform |
| Continuous WAL archiving | Ship every WAL segment to object storage | Enables PITR | Needs monitoring |

**Point-in-time recovery (PITR):** restore a base backup, then replay archived WAL up to a chosen moment, such as one second before someone ran `DELETE` without `WHERE`.

```
 timeline ---------------------------------------------------------------->
   base backup (Sun 02:00)        WAL segments archived continuously
        |==============================================================|
                                                    ^ 14:03:21 accidental DELETE
 restore base + replay WAL until 14:03:20  =>  database exactly as it was a second before
```

```

**Self-check:** What is your real RTO? *(The measured time of a full restore drill, not the figure on the slide.)*

# PostgreSQL sketch (config values)
archive_mode = on
archive_command = 'copy-segment-to-object-storage %p %f'
# recovery: restore_command = 'fetch-segment %f %p'; recovery_target_time = '2026-03-14 14:03:20+00'
# a complete, executed walk-through (pg_basebackup, recovery.signal, the pitfalls we met) is in 6.22
```

| Objective | Meaning | Drives |
|---|---|---|
| **RPO** (recovery point objective) | How much data you can afford to lose, measured in time | Backup/WAL frequency, sync replication |
| **RTO** (recovery time objective) | How long you can be down | Standbys, automation, restore speed, practice |

The 3-2-1 rule: 3 copies, 2 media types, 1 off-site (and ideally immutable or access-separated so ransomware or a compromised admin cannot delete it). **A backup you never restored is a hope, not a backup**: schedule regular test restores, time them (that is your real RTO), and verify the data (row counts, checksums, application smoke test).

## 6.15 Security

**Least privilege roles.** Give each application and person only what it needs.

```sql
CREATE ROLE app_rw LOGIN PASSWORD '...';             -- generate and store in a secret manager
CREATE ROLE app_ro LOGIN PASSWORD '...';
GRANT CONNECT ON DATABASE shop TO app_rw, app_ro;
GRANT USAGE ON SCHEMA public TO app_rw, app_ro;
GRANT SELECT, INSERT, UPDATE ON orders, order_items TO app_rw;   -- not DELETE, not DDL
GRANT SELECT ON ALL TABLES IN SCHEMA public TO app_ro;
REVOKE ALL ON SCHEMA public FROM PUBLIC;
-- Migrations run as a separate, more privileged role; the app never uses a superuser.
```

**SQL injection** happens when user input is concatenated into SQL.

```
 Vulnerable (pseudo-code):
   sql = "SELECT * FROM customers WHERE email = '" + input + "'"
   input = x' OR '1'='1          ->  SELECT * FROM customers WHERE email = 'x' OR '1'='1'   (all rows)
   input = x'; DROP TABLE customers; --                                                    (destruction)

 Safe: parameterised query (the value is sent separately and can never become SQL)
   db.query("SELECT * FROM customers WHERE email = $1", [input])
```

```sql
-- Server-side prepared statement form
PREPARE find_customer(text) AS SELECT * FROM customers WHERE email = $1;
EXECUTE find_customer('x'' OR ''1''=''1');     -- treated as a harmless literal string
```

Parameters cannot be used for identifiers (table or column names): whitelist those, or quote with `format('%I', ...)`. ORMs parameterise by default, but raw-SQL escape hatches reintroduce the risk. Also: validate input, limit database privileges so an injection does less harm, and do not expose raw database errors to users.

**Encryption.** In transit: TLS between app and database (`sslmode=verify-full`). At rest: disk/volume or managed-service encryption, encrypted backups; for very sensitive fields use application-level encryption (the database never sees plaintext) with keys in a KMS. `pgcrypto` can hash and encrypt, but keys in SQL statements appear in logs.

**Passwords** are never stored encrypted or plain; store a slow salted hash (Argon2id, bcrypt, scrypt) computed in the application.

**Row-level security** (5.13) restricts which rows a role may see or change. Other controls: network isolation (private subnets, no public database endpoint), auditing logins and DDL (`pgaudit`), rotating secrets, patching.

**Self-check:** Why can't a parameter replace a table name in a query? *(Parameters carry values, not identifiers; whitelist or `format('%I')` identifiers.)*

## 6.16 PII and erasure

**PII** (personally identifiable information: name, email, address, phone, IDs, sometimes IP addresses) is regulated in many places (for example GDPR gives a right to erasure; other laws differ: take legal advice). Design for it early:

| Practice | Detail |
|---|---|
| Data minimisation | Do not collect what you do not need |
| Classify columns | Mark PII columns; limit who can read them (column privileges, views, masking) |
| Isolate | Keep PII in separate tables or a separate store; reference it by opaque id elsewhere |
| Erasure | Hard-delete, or **anonymise** in place (replace with irreversible placeholders while keeping aggregates), including copies in replicas, caches, search indexes, analytics and logs |
| Backups | Cannot be edited: set a retention limit, and re-apply erasure requests after any restore |
| Crypto-shredding | Encrypt each person's data with their own key; erasure = delete the key (also makes erasure in immutable backups effective) |
| Audit trails and history tables | Store ids, not raw PII; or plan their purge |
| Soft delete | Does not meet erasure by itself (2.9) |

```sql
UPDATE customers
SET email = 'erased-' || customer_id || '@invalid.example', name = 'Erased', phone = NULL,
    deleted_at = now()
WHERE customer_id = 7;       -- orders remain for accounting, linked to an anonymised customer
```

**Self-check:** Why does soft delete not satisfy an erasure request? *(The data is still stored.)*

## 6.17 Monitoring

You cannot tune or protect what you cannot see.

**Query-level:** enable `pg_stat_statements` (aggregated statistics per normalised query: calls, total time, mean time, rows, buffer hits and reads).

```sql
CREATE EXTENSION pg_stat_statements;    -- also needs shared_preload_libraries
SELECT calls, round(total_exec_time::numeric, 1) AS total_ms, round(mean_exec_time::numeric, 2) AS mean_ms,
       rows, left(query, 80) AS query
FROM pg_stat_statements ORDER BY total_exec_time DESC LIMIT 10;   -- where is the time going?
```

**Slow query log:** `log_min_duration_statement = 500` logs statements over 500 ms; `auto_explain` can log plans of slow statements. Also `log_lock_waits = on`, `log_checkpoints = on`.

**Live activity:** `pg_stat_activity` (who is running what, state, wait events, transaction age), `pg_locks` (who blocks whom).

```sql
SELECT pid, now() - xact_start AS xact_age, state, wait_event_type, left(query, 60)
FROM pg_stat_activity WHERE state <> 'idle' ORDER BY xact_start;     -- find long transactions
```

Key metrics to graph and alert on:

| Area | Metrics |
|---|---|
| Latency/throughput | Query p50/p95/p99 latency, transactions per second, errors |
| Connections | Active vs max, pool saturation, idle-in-transaction count |
| Resources | CPU, memory, disk I/O latency and utilisation, disk space and growth rate |
| Cache | Buffer cache hit ratio (very roughly, a healthy OLTP workload is well above 99%) |
| Replication | Lag (bytes and seconds), replica state |
| Maintenance | Dead tuples, autovacuum activity, oldest transaction age, wraparound distance, table and index bloat |
| Locks | Lock waits, deadlocks, longest running query |
| Backups | Last successful backup, WAL archive lag, last restore test |

Alert on symptoms users feel (latency, errors) and on slow-burn risks (disk filling, replication lag, transaction age), not on every metric.

**Self-check:** Which view lists long-running and idle-in-transaction sessions? *(`pg_stat_activity`.)*

## 6.18 Capacity planning and back-of-envelope sizing

Estimate before building, then verify with measurements. Useful rough constants (orders of magnitude, hardware dependent):

| Fact | Rough figure |
|---|---|
| RAM access | around 100 nanoseconds |
| SSD random read | around 0.1 ms; sequential much faster |
| Network round trip in one data centre | around 0.5 ms; across continents 100 ms or more |
| Seconds in a day | 86,400 (use about 100,000 for quick maths) |
| One well-tuned PostgreSQL node | Often thousands to tens of thousands of simple transactions per second; depends heavily on hardware and queries |

**Worked example: bookstore at scale.**

```
 Assumptions: 2M orders/day, 3 lines per order, peak = 5x average.
 Writes:   2M orders/day / 86,400 s  = ~23 orders/s average   -> peak ~115 orders/s
           each order = 1 order row + 3 item rows + a few updates  -> ~1,000 row writes/s at peak: easy for one node.
 Storage:  order row ~150 bytes + 3 items x 60 bytes = ~330 bytes; with index and overhead x2-3  -> ~1 KB per order
           2M/day x 1 KB = ~2 GB/day -> ~730 GB/year   (plan for 2-3 years, plus WAL, backups x copies)
 Reads:    assume 50 reads per order -> 50 x 115 = ~5,700 reads/s at peak: replicas + cache.
 Memory:   working set = hot data + hot indexes; aim to fit it in RAM (buffer cache).
 Connections: 5,000 app threads -> use a pooler to ~50-100 server connections.
 Verdict:  a single primary with a couple of replicas is enough; sharding is not needed yet.
```

Method: estimate per-day volume, per-record size (with index and replication overhead), growth, peak factor, read/write ratio, working set, and headroom (target well below saturation, commonly planning around 50 to 70 percent peak utilisation). Then **load test** with realistic data volume, because plans and caches behave differently on small data. Monitor growth and re-forecast regularly.

**Self-check:** Why load test with production-sized data? *(Plans, caching and lock behaviour change with size.)*

## 6.19 Other essentials a learner should know

| Concept | Why it matters |
|---|---|
| **Clocks and time** | Machine clocks drift; comparing timestamps from different nodes (LWW) can pick the wrong write. Logical clocks (Lamport, vector) order events without trusting wall time; Spanner uses bounded-uncertainty clocks. Store UTC, never rely on `now()` agreeing across servers |
| **Idempotency and exactly-once** | Networks deliver at-most-once or at-least-once; "exactly once" effects come from at-least-once plus idempotent processing (4.9) |
| **Tombstones** | In LSM and leaderless stores a delete is a marker that must outlive replication; premature cleanup resurrects deleted data |
| **Backpressure and timeouts** | Every network call needs a timeout; a database overloaded by retries gets worse (retry storms): use exponential backoff with jitter |
| **Data types for money and time** | numeric for money, integer cents are fine too; `timestamptz` for instants |
| **Schema evolution contracts** | Expand/contract (5.12) applies to events and APIs as well as tables |
| **Data quality and referential integrity across stores** | Cross-store references cannot be enforced by FKs; reconcile with periodic checks |
| **Cost** | Storage, IOPS, cross-zone transfer and managed-service pricing often dominate; design retention and tiering deliberately |
| **Testing** | Test migrations on production-sized data, test restores, test failovers, load test, and use realistic data distributions (skew matters) |

**Self-check:** How do you get "exactly-once effects" from at-least-once delivery? *(Idempotent processing keyed by an event id.)*

## 6.20 Security hardening checklist

Section 6.15 explained the ideas; this is the checklist to run through before go-live and once a quarter. Each item is checkable.

```
 network     -> only the app subnet reaches port 5432; no public endpoint
 transport   -> TLS required, certificate verified
 identity    -> one role per service, no shared logins, no superuser in apps
 privileges  -> least privilege, nothing granted to PUBLIC by default
 data        -> RLS where tenants share tables, encryption, masked PII
 operations  -> logging, auditing, patching, secrets rotation, restore-tested backups
```

| Area | Check | How to verify |
|---|---|---|
| Network | `listen_addresses` limited; firewall or security group allows only app hosts; `pg_hba.conf` has no `trust` and no `0.0.0.0/0` | `SELECT * FROM pg_hba_file_rules;` |
| Authentication | `password_encryption = scram-sha-256`; no `md5` or `trust` rules; passwords from a secret manager | `SHOW password_encryption;` |
| Transport | `hostssl` rules with `scram-sha-256`; clients use `sslmode=verify-full` | `SELECT ssl, count(*) FROM pg_stat_ssl GROUP BY 1;` |
| Roles | Applications are not superusers, not `CREATEROLE`/`CREATEDB`, no `BYPASSRLS` | `SELECT rolname FROM pg_roles WHERE rolsuper OR rolbypassrls OR rolcreaterole;` |
| Separation | Migration role owns the objects; runtime roles only have DML | `\dp` / `has_table_privilege` |
| Schema `public` | PUBLIC cannot create objects (default since PG 15; check older clusters) | `REVOKE CREATE ON SCHEMA public FROM PUBLIC;` |
| SECURITY DEFINER | Functions pin `search_path` and are owned by a low-privilege role | `SELECT proname FROM pg_proc WHERE prosecdef;` then check `proconfig` |
| Row security | Tables shared by tenants have `ENABLE` and `FORCE ROW LEVEL SECURITY` and policies that fail closed (5.13) | `SELECT relname, relrowsecurity, relforcerowsecurity FROM pg_class WHERE relkind = 'r';` |
| Logging and audit | `log_connections`, `log_disconnections`, DDL logging (`log_statement = 'ddl'`), `pgaudit` for sensitive tables | `SHOW log_statement;` |
| Secrets | No passwords in source control, images, or `psql` history; rotation scheduled | Secret scanning in CI |
| Backups | Encrypted, off-site, access-separated, restore tested (6.14) | Last successful restore drill date |
| Patching | Running the latest minor release of your major version; supported major version | `SELECT version();` |
| Injection | All application queries parameterised; no dynamic identifiers unless quoted with `format('%I')` | Code search for string-built SQL |
| Extensions | Only needed extensions installed; untrusted languages (`plpython3u`) absent | `SELECT extname FROM pg_extension;` |

```sql
-- Quick audit queries (run as an administrator)
SELECT rolname, rolsuper, rolcreaterole, rolbypassrls FROM pg_roles WHERE rolsuper OR rolbypassrls OR rolcreaterole;
SELECT relname, relrowsecurity, relforcerowsecurity FROM pg_class WHERE relkind = 'r' AND relnamespace = 'public'::regnamespace;
SELECT grantee, table_name, privilege_type FROM information_schema.role_table_grants WHERE grantee = 'PUBLIC' AND table_schema = 'public';
```

Scenario: a new service needs read access to `orders` and `order_items`. Create `svc_report` with `LOGIN`, grant `CONNECT`, `USAGE` on the schema and `SELECT` on two tables, nothing else; store its password in the secret manager; require TLS in `pg_hba.conf`; check it cannot read `customers.email` (column-level grants if only some columns are allowed).

Exercises: (1) Why `FORCE ROW LEVEL SECURITY`? (2) Why pin `search_path` in a `SECURITY DEFINER` function? Answers: (1) Without it the table owner bypasses the policies. (2) A caller could create an object with the same name earlier in their own `search_path` and make the function run it with the owner's privileges.

**Self-check:** name three roles attributes that make an application account dangerous. *(SUPERUSER, BYPASSRLS, CREATEROLE.)*

## 6.21 Reading pg_stat_statements

`pg_stat_statements` records, per normalised query (constants replaced by `$1`, ...), how often it ran, how long it took in total, how many rows and blocks it touched. It is the first tool for "where is the time going?" because it ranks by **total** cost, which finds the cheap query run a million times as well as the one slow report.

Enable it (restart required), then create the extension in each database you inspect:

```
# postgresql.conf
shared_preload_libraries = 'pg_stat_statements'
```

```sql
CREATE EXTENSION pg_stat_statements;
SHOW shared_preload_libraries;                 -- pg_stat_statements
SELECT pg_stat_statements_reset();             -- start a clean measurement window
```

Run a workload (here the lab tables from 3.12), then read it:

```sql
SELECT calls, round(total_exec_time::numeric, 1) AS total_ms, round(mean_exec_time::numeric, 2) AS mean_ms,
       rows, left(regexp_replace(query, '\s+', ' ', 'g'), 60) AS query
FROM pg_stat_statements
WHERE dbid = (SELECT oid FROM pg_database WHERE datname = current_database()) AND query NOT LIKE '%pg_stat_statements%'
ORDER BY total_exec_time DESC LIMIT 5;
```

```
 calls | total_ms | mean_ms | rows | query
     2 |    172.8 |   86.41 |    2 | SELECT count(*) FROM lab_orders WHERE total > $1
     1 |    134.6 |  134.60 |   10 | SELECT c.country, count(*) FROM lab_orders o JOIN lab_custom
     1 |     91.5 |   91.50 |    5 | SELECT order_id, note FROM lab_orders ORDER BY total DESC LI
     1 |      5.6 |    5.59 |    0 | DO $$ BEGIN FOR i IN 1..300 LOOP PERFORM order_id FROM lab_o
     2 |      0.1 |    0.05 |    2 | SELECT count(*) FROM lab_orders WHERE order_id = $1
```

Reading it: the two calls with different constants (`total > 450` and `total > 100`) collapsed into one row with `$1`. The ranking is by `total_exec_time`; sort by `mean_exec_time` to find slow single queries, by `calls` to find chatty ones (N+1, 3.9), by `rows / calls` to find unbounded results. Further columns worth knowing:

```sql
SELECT left(query, 45) AS query, shared_blks_hit, shared_blks_read,
       round(100.0 * shared_blks_hit / nullif(shared_blks_hit + shared_blks_read, 0), 1) AS hit_pct
FROM pg_stat_statements WHERE query LIKE '%lab_orders%' AND query NOT LIKE '%pg_stat%' ORDER BY shared_blks_read DESC LIMIT 3;
-- SELECT c.country, count(*) FROM lab_orders o   |  2679 | 604 | 81.6    (the join read from disk: cold cache)
-- SELECT count(*) FROM lab_orders WHERE total >  | 11364 |   0 | 100.0

SELECT calls, round(mean_exec_time::numeric,2) AS mean_ms, round(stddev_exec_time::numeric,2) AS stddev_ms, round(max_exec_time::numeric,2) AS max_ms
FROM pg_stat_statements WHERE query LIKE 'SELECT count(*) FROM lab_orders WHERE total%';     -- 2 | 86.41 | 4.47 | 90.88
```

A high `stddev_exec_time` relative to the mean means variable plans or lock waits; `temp_blks_written` shows sorts and hashes spilling (3.12); `wal_bytes` and `wal_records` show write-heavy statements; `shared_blks_dirtied` shows who dirties the cache. Caveats: statements inside functions and `DO` blocks are counted only as the outer call unless `pg_stat_statements.track = 'all'`; the view keeps `pg_stat_statements.max` entries (5,000 by default) and evicts the least used; reset it after a deploy to compare before and after; queries text can contain table names, so restrict access to the view.

Workflow: take the top 5 by `total_exec_time`, run `EXPLAIN (ANALYZE, BUFFERS)` on each with realistic parameters (3.7, 3.12), fix the worst, `pg_stat_statements_reset()`, measure again.

Scenario: after a release the database CPU doubles. Sorting by `calls` shows a query whose count jumped from 2,000 to 900,000 per hour with mean 0.2 ms: an N+1 introduced by an eager-loading change, invisible to the slow query log because each call is fast.

Exercises: (1) Why rank by total time rather than mean time? (2) Why do `total > 450` and `total > 100` appear as one row? Answers: (1) A 0.2 ms query run 900,000 times costs more than a 2 s report run twice. (2) Constants are replaced by parameters, so queries differing only in constants share a `queryid`.

**Self-check:** which column shows a statement that spills sorts to disk? *(`temp_blks_written`.)*

## 6.22 Hands-on operations lab

Everything in 6.1 and 6.14 is theory until you have done it once. This lab builds each operation on one machine with several PostgreSQL servers on different ports. Commands marked **[ran]** were executed for this guide on PostgreSQL 18 (Windows, local, trust authentication, paths shortened); **[documented]** means the steps follow the PostgreSQL manual but were not executed here. Use your own directories; on Linux the commands are the same apart from paths and the `archive_command`/`restore_command` shell syntax. Never practise on a production server.

```
 primary :5432 (data A)
    |-- pg_dump ---------> dump file --pg_restore--> new database                (logical backup)
    |-- pg_basebackup ---> standby :5433 (streaming)   --promote--> new primary   (physical copy)
    |-- base backup + archived WAL --> restore + recovery_target_time             (PITR)
    `-- publication ------> subscription on another server                        (logical replication)
```

### Primary settings used for all steps

```
wal_level = logical          # logical replication needs it; replica is enough for the physical steps
max_wal_senders = 10
max_replication_slots = 10
archive_mode = on
archive_command = 'cp %p /archive/%f'      # sketch: copy each finished WAL segment; test that it works and monitor pg_stat_archiver
```

### 1. Logical backup and restore: pg_dump / pg_restore [ran]

```
pg_dump -h localhost -p 5432 -U postgres -Fc -f shop.dump shop        # custom format: compressed, selective, parallel restore
createdb -h localhost -p 5432 -U postgres shop_restore
pg_restore -h localhost -p 5432 -U postgres -d shop_restore -j 2 shop.dump
pg_restore -l shop.dump | head                                         # list the contents (table of contents)
```

Check: row counts of key tables match (here `orders` 4 rows and `lab_orders` 500,000 rows on both sides). `-t table` restores one table, `--schema-only` gives DDL only, `-Fd -j 4` dumps in parallel. A dump is a snapshot as of its start and does not include roles (use `pg_dumpall --globals-only`).

### 2. Physical copy and streaming replication: pg_basebackup [ran]

```
pg_basebackup -h localhost -p 5432 -U postgres -D /data/standby -R -X stream -C -S standby1 -c fast -P
#   -R  writes standby.signal and primary_conninfo into the copy      -C -S  creates the replication slot "standby1"
#   -X stream  streams the WAL needed during the copy                 -c fast  does not wait for the next scheduled checkpoint
pg_ctl -D /data/standby -o "-p 5433" start                             # a second server on another port
```

Verify (all observed):

```sql
-- on the standby (5433)
SELECT pg_is_in_recovery();                                            -- t
INSERT INTO customers (email, name) VALUES ('x@example.com', 'X');     -- ERROR:  cannot execute INSERT in a read-only transaction
-- on the primary (5432)
SELECT application_name, state, sync_state FROM pg_stat_replication;   -- walreceiver | streaming | async
SELECT slot_name, active FROM pg_replication_slots;                    -- standby1 | t
SELECT pg_wal_lsn_diff(pg_current_wal_lsn(), replay_lsn) AS lag_bytes FROM pg_stat_replication;   -- 0
```

A row inserted on the primary appeared on the standby within a second. **Failover:** `pg_ctl -D /data/standby promote`; afterwards `pg_is_in_recovery()` is `f` and the standby accepts writes (the old primary must now be rewound with `pg_rewind` or rebuilt, never simply restarted). Observed detail: the first identity value on the promoted standby jumped from 13 to 46, because PostgreSQL pre-logs 32 sequence values (sequences are not strictly gap free, and not replayed one by one). A replication slot keeps WAL for a standby that is away: drop slots you no longer use or the primary's disk fills. Warning from the run: the promoted standby inherited `archive_mode = on` and the same `archive_command`, so it archived its own timeline-2 files into the **shared** archive and later confused a point-in-time recovery; give each server its own archive location.

### 3. Point-in-time recovery [ran]

```
pg_basebackup -h localhost -p 5432 -U postgres -D /data/base -X stream -c fast       # 1. base backup (WAL archiving already on)
-- 2. work happens:  CREATE TABLE pitr_demo AS ...100 rows...;   <-- target time T = just after this
-- 3. the accident:  DELETE FROM pitr_demo WHERE id <= 90;       (only 10 rows left)
-- 4. make sure the WAL containing the accident is archived:  SELECT pg_switch_wal();   (run as its own statement)
```

Restore into a new directory and describe the target in `postgresql.auto.conf` (or `postgresql.conf`):

```
restore_command = 'cp /archive/%f %p'
recovery_target_time = '2026-11-27 10:01:54.699707+00'
recovery_target_action = 'promote'
```

```
touch /data/base/recovery.signal                    # tells the server to perform recovery
pg_ctl -D /data/base -o "-p 5434" start
```

Observed log line: `recovery stopping before commit of transaction 1256, time ...` (the DELETE) and the recovered database had **100** rows while the live primary had 10. Pitfalls met during the run: a `restore_command` that cannot find a segment makes recovery end early with `FATAL: recovery ended before configured recovery target was reached`; a commit sitting in a WAL segment that has not been archived yet is invisible to recovery (hence `pg_switch_wal()` as a separate statement); stale timeline history files in a shared archive stop recovery with `requested timeline 2 is not a child of this server's history`. Test the whole procedure regularly: it is your real RTO (6.14).

### 4. Logical replication: publication and subscription [ran]

```sql
-- publisher (needs wal_level = logical)
CREATE PUBLICATION pub_shop FOR TABLE customers, orders, order_items, books, categories;
-- subscriber (another server; create the same tables first, schema is not replicated)
--   pg_dump --schema-only -t customers -t orders ... shop | psql -h subscriber shop
CREATE SUBSCRIPTION sub_shop CONNECTION 'host=publisher port=5432 dbname=shop user=postgres' PUBLICATION pub_shop;
```

Observed: the subscriber first copied the existing rows (4 customers, 4 orders), `pg_subscription_rel` showed state `r` (ready) for 5 tables, and a new order inserted on the publisher appeared on the subscriber within seconds. The publisher showed a logical slot `sub_shop`. To remove it cleanly: `ALTER SUBSCRIPTION sub_shop DISABLE; ALTER SUBSCRIPTION sub_shop SET (slot_name = NONE); DROP SUBSCRIPTION sub_shop;` on the subscriber and `SELECT pg_drop_replication_slot('sub_shop')` on the publisher (otherwise the slot retains WAL). Limits: DDL, sequences and large objects are not replicated; each published table needs a replica identity (a primary key); conflicts stop the subscription until fixed; subscribers can have extra tables and different indexes, which is why logical replication suits upgrades, partial copies and feeds (6.10).

### Not run here [documented]

Synchronous replication (`synchronous_standby_names = 'ANY 1 (standby1, standby2)'`), automatic failover with Patroni, `pg_rewind` of an old primary, `pg_createsubscriber` (PG 17+, converts a physical standby into a logical subscriber), WAL archiving to object storage with `pgBackRest` or WAL-G, and cascading replication.

Exercises: (1) Why does `recovery_target_action = 'promote'` matter? (2) What happens to the primary's disk if a standby is down for days and its slot exists? (3) Why can't logical replication copy `CREATE TABLE`? Answers: (1) Without it the server pauses at the target (to let you inspect it) instead of opening for writes. (2) The slot forces retention of all WAL the standby has not confirmed, so the disk can fill (set `max_slot_wal_keep_size`). (3) It decodes row changes from the WAL, not schema changes; apply DDL on both sides yourself (expand/contract, 5.12).

**Self-check:** which two settings must be on before WAL-based point-in-time recovery is possible? *(Archiving of WAL segments, and a base backup to start from.)*

## Level 6 scenario: a regional outage

A primary in zone A fails at 14:00. Standby in zone B (quorum-sync) is promoted by the HA manager within about a minute; clients reconnect through the proxy and retry idempotent writes. The failed node rejoins as a standby after being rewound. Meanwhile, an analyst's long report on a replica is cancelled by replay conflict (set a reporting replica with tolerant settings). Postmortem questions: Was lag within the RPO? Did alerts fire before users noticed? When did we last test restore? Which writes were retried and were they idempotent?

## Level 6 exercises

1. With N=5, what W and R give the strongest "overlap" while tolerating 2 failures for both operations?
2. Why is `hash(key) mod N` a poor sharding scheme when N will change?
3. A saga's step 3 fails. What happens, and what must be true of every step?
4. Why can a 3-node and a 4-node Raft cluster tolerate the same number of failures?
5. A user updates their name and sees the old name after reload. Name the guarantee that is violated and two fixes.
6. Classify Cassandra and Spanner in PACELC terms in one line each.
7. Explain why `synchronous_commit = off` can lose data but not corrupt it.
8. Your outbox relay crashed after publishing but before marking rows. What does a consumer see and what must it do?

Answers: (1) W=3, R=3 (R+W=6>5); tolerates 2 down. (2) Almost all keys move when N changes; use consistent hashing, fixed slots or a directory. (3) Run compensations for steps 2 and 1 in reverse; steps and compensations must be idempotent and retryable. (4) Majority of 4 is 3, so still only 1 failure tolerated. (5) Read-your-writes; read from the leader after writing, or wait for the replica to reach the write's LSN. (6) Cassandra PA/EL (tunable); Spanner PC/EC. (7) The commit may return before the WAL flush, so a crash drops the latest commits, but the log stays internally consistent. (8) Duplicate events; the consumer dedupes by event id (idempotent processing).

---

# Case studies

## C1. E-commerce orders and inventory: preventing overselling

**Requirements:** many shoppers buy limited stock; never promise more than exists; carts must not hold stock forever; payment can fail.

```
 books(book_id, stock)            reservations(reservation_id, book_id, customer_id, quantity, expires_at, status)
 orders(order_id, status, total)  order_items(order_id, book_id, quantity, unit_price)
```

**Approach 1: decrement at checkout, atomically.**

Parameters: `$1` = book id, `$2` = quantity, `$3` = customer id. Take the stock first (the contended step), then create the order, so a failed attempt leaves nothing behind:

```sql
BEGIN;
UPDATE books SET stock = stock - $2 WHERE book_id = $1 AND stock >= $2;   -- 0 rows -> ROLLBACK, "not enough stock"
WITH o AS (INSERT INTO orders (customer_id, status) VALUES ($3, 'pending') RETURNING order_id)
INSERT INTO order_items (order_id, book_id, quantity, unit_price)
SELECT o.order_id, b.book_id, $2, b.price FROM o, books b WHERE b.book_id = $1;
COMMIT;
```

Executable form (same statements as server-side prepared statements, which is how drivers send `$n`):

```sql
BEGIN;
PREPARE take_stock(bigint, integer) AS UPDATE books SET stock = stock - $2 WHERE book_id = $1 AND stock >= $2;
PREPARE new_order(bigint, integer, bigint) AS
  WITH o AS (INSERT INTO orders (customer_id, status) VALUES ($3, 'pending') RETURNING order_id)
  INSERT INTO order_items (order_id, book_id, quantity, unit_price)
  SELECT o.order_id, b.book_id, $2, b.price FROM o, books b WHERE b.book_id = $1;
EXECUTE take_stock(2, 2);        -- UPDATE 1  (stock 3 -> 1)
EXECUTE new_order(2, 2, 7);      -- INSERT 0 1
EXECUTE take_stock(2, 5);        -- UPDATE 0  -> the application would ROLLBACK here ("not enough stock")
ROLLBACK;
DEALLOCATE ALL;
```

(`orders.total` stays 0 here; set it from the lines in the same transaction if your reports read it.) The conditional UPDATE takes a row lock, so two buyers serialise on that row: the second sees the updated stock. A `CHECK (stock >= 0)` is the safety net. Lock multiple books in id order to avoid deadlocks (4.6).

**Approach 2: reservations with expiry** (when payment takes minutes): take the units out of `books.stock` (here `stock` means "available, not reserved") and record a reservation; a job releases expired reservations; payment success marks it paid, failure releases it.

```sql
CREATE TABLE reservations (
    reservation_id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    book_id     bigint  NOT NULL REFERENCES books (book_id),
    customer_id bigint  NOT NULL REFERENCES customers (customer_id),
    quantity    integer NOT NULL CHECK (quantity > 0),
    expires_at  timestamptz NOT NULL,
    status      text    NOT NULL DEFAULT 'held' CHECK (status IN ('held','paid','released'))
);
-- Reserve 3 copies of book 1 for 15 minutes (no row inserted if stock is too low)
WITH dec AS (UPDATE books SET stock = stock - 3 WHERE book_id = 1 AND stock >= 3 RETURNING book_id)
INSERT INTO reservations (book_id, customer_id, quantity, expires_at)
SELECT book_id, 7, 3, now() + interval '15 minutes' FROM dec RETURNING reservation_id;
-- Scheduled job: release expired holds and give the stock back
WITH expired AS (UPDATE reservations SET status = 'released' WHERE status = 'held' AND expires_at < now() RETURNING book_id, quantity)
UPDATE books b SET stock = b.stock + e.q
FROM (SELECT book_id, sum(quantity) AS q FROM expired GROUP BY book_id) e WHERE b.book_id = e.book_id;
```

```
 stock 10 --reserve 3--> stock 7 (available), 3 held --pay OK--> held becomes sold
                                                      --timeout/fail--> stock 10 again
```

**Hot-row problem:** a flash sale puts thousands of writes on one stock row, serialising on its lock (throughput limited to the speed of one row). Options: split stock into N buckets (`stock_shard 0..9`, decrement a random bucket with stock left), queue purchase requests and process them sequentially per product, or use a fast atomic counter in a cache for admission control with the database as the record. Make the checkout endpoint idempotent with an idempotency key (4.9) so double-clicks do not buy twice. Record `unit_price` on the line (2.1). Emit an `order.created` event through an outbox (6.10) rather than calling other services inside the transaction.

## C2. Bank transfer ledger: double-entry

Never store only a mutable balance. Record every movement as immutable **ledger entries**; each transaction's entries sum to zero (debits equal credits); balances are derived (and cached).

```
 transfer 100 from Alice to Bob:
   journal entry T1:
     account Alice   debit  -100
     account Bob     credit +100          sum = 0  (invariant)
```

```sql
CREATE TABLE ledger_entries (
    entry_id   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    txn_id     uuid        NOT NULL,
    account_id bigint      NOT NULL REFERENCES accounts (account_id),
    amount     numeric(14,2) NOT NULL CHECK (amount <> 0),   -- signed: negative = debit
    created_at timestamptz NOT NULL DEFAULT now(),
    UNIQUE (txn_id, account_id)                              -- a retried request cannot duplicate an entry
);   -- append only: revoke UPDATE and DELETE from the application role

-- Invariant check (run in tests, and as a periodic audit job):
SELECT txn_id FROM ledger_entries GROUP BY txn_id HAVING sum(amount) <> 0;     -- must return no rows

-- Transfer in one transaction, idempotent via a unique txn_id:
BEGIN;
SELECT account_id FROM accounts WHERE account_id IN ($a, $b) ORDER BY account_id FOR UPDATE;
-- first the conditional balance update: it is the funds check
UPDATE accounts SET balance = balance - 100 WHERE account_id = $a AND balance >= 100;   -- cached balance; 0 rows -> ROLLBACK, insufficient funds
UPDATE accounts SET balance = balance + 100 WHERE account_id = $b;
INSERT INTO ledger_entries (txn_id, account_id, amount) VALUES ($t, $a, -100), ($t, $b, 100);   -- duplicate $t -> unique violation -> ROLLBACK (already processed)
COMMIT;
```

Corrections are made by new reversing entries, never by editing history, which gives an audit trail and makes reconciliation possible (compare your ledger with the bank's statement). The `UNIQUE (txn_id, account_id)` above makes a retried request fail instead of duplicating (the transaction rolls back, including the balance updates; the application then returns the original result). Currency: store amounts as `numeric` or integer minor units with a currency code; never convert silently. If accounts live on different shards, a transfer becomes a saga with a "pending" ledger state, or use a single ledger shard keyed per transaction group (6.6).

## C3. Social feed: fan-out on write vs read

**Goal:** show each user the latest posts from people they follow, quickly.

```
 fan-out on READ (pull):                       fan-out on WRITE (push):
 user opens feed ->                            user posts -> for each follower,
   SELECT posts WHERE author IN (follows)        insert (follower_id, post_id) into feed table
   ORDER BY time LIMIT 20                      user opens feed -> read their precomputed list
   (join + sort at read time)                  (one cheap indexed read)
```

| | Fan-out on read | Fan-out on write |
|---|---|---|
| Write cost | 1 insert | 1 + number of followers inserts |
| Read cost | High: merge many authors | Very low |
| Latency for readers | Slower | Fast |
| Celebrity with 50 million followers | Fine for writes | A single post causes 50 million inserts |
| Storage | Low | High (duplicated references) |
| Freshness | Always current | Slight delay (async fan-out) |

The usual answer is a **hybrid**: push for normal users; for celebrities do not fan out, and merge their recent posts into the follower's feed at read time.

```sql
CREATE TABLE feed_items (
    user_id bigint NOT NULL, post_id bigint NOT NULL, created_at timestamptz NOT NULL,
    PRIMARY KEY (user_id, created_at, post_id)
);
-- Keyset pagination (3.10) on a precomputed feed:
SELECT post_id, created_at FROM feed_items
WHERE user_id = $1 AND (created_at, post_id) < ($2, $3)
ORDER BY created_at DESC, post_id DESC LIMIT 20;
```

Shard `feed_items` by `user_id`; keep only the latest few hundred entries per user (trim); store post bodies once and fetch by id (batched, cached). Counters (likes) are hot: batch them or use approximate counters.

## C4. Ride sharing: geo lookups

**Goal:** find the nearest available drivers to a rider, thousands of location updates per second.

Options:

| Technique | Idea | Notes |
|---|---|---|
| PostGIS (`geography` + GiST index) | Real geospatial types, distance functions, nearest-neighbour index | Exact, flexible; good up to a large scale |
| Geohash | Encode lat/lon as a string where shared prefixes mean nearby (`u4pr...`) | Index with a plain B-tree prefix; edge problem: neighbours across cell borders need checking adjacent cells |
| S2 / H3 grids | Hierarchical cells covering the sphere (squares/hexagons) | Uniform cell sizes, neighbour lookups; used by large systems |
| In-memory geo index (Redis GEO) | Sorted set with geohash scores | Excellent for rapidly changing positions |

```sql
CREATE EXTENSION IF NOT EXISTS postgis;
CREATE TABLE drivers (
    driver_id bigint PRIMARY KEY,
    status    text NOT NULL,                       -- 'available', 'busy'
    location  geography(Point, 4326) NOT NULL,
    updated_at timestamptz NOT NULL
);
CREATE INDEX idx_drivers_loc ON drivers USING gist (location) WHERE status = 'available';

-- 5 nearest available drivers within 3 km of the rider:
SELECT driver_id, ST_Distance(location, ST_MakePoint($lon, $lat)::geography) AS metres
FROM drivers
WHERE status = 'available'
  AND ST_DWithin(location, ST_MakePoint($lon, $lat)::geography, 3000)
ORDER BY location <-> ST_MakePoint($lon, $lat)::geography      -- KNN using the GiST index
LIMIT 5;
```

```
 geohash grid (prefix = cell):          Search = rider's cell + 8 neighbours
 +------+------+------+                  then exact distance filter and sort
 | u4p1 | u4p3 | u4p9 |
 +------+------+------+
 | u4p0 |[u4p2]| u4p8 |   rider in u4p2 -> look in all 9 cells (borders!)
 +------+------+------+
 | u4p4 | u4p6 | u4pc |
 +------+------+------+
```

Design notes: location pings are write-heavy and short-lived, so keep the **live** position in an in-memory store (or an unlogged/partitioned table) and write sampled history to a time-partitioned table (5.15). Shard by city or region (geo sharding): a ride rarely crosses cities. Update frequency, not table size, is usually the bottleneck; avoid index churn by using an in-memory structure for hot positions.

## C5. Migrate a 500M-row table with no downtime

**Task:** a table `events` (500 million rows, about 200 GB) must change: the primary key type `integer` is nearing overflow (2.1 billion), and the table should be partitioned by month. The service must stay online. (Only 500 million rows are near a 2.1 billion limit because the ids have large gaps: deletes, rolled-back inserts and sequence values that were cached or lost on a crash all consume ids. If your ids are gap-free, you have about four times more headroom than this case assumes.)

```
 old: events (id integer ...)  --->  new: events_v2 (id bigint, created_at, ..., PRIMARY KEY (id, created_at))
                                                PARTITION BY RANGE (created_at)
```

Plan (expand / contract, 5.12):

```
 Step 0  Prepare       Measure size, write rate, indexes. Rehearse on a restored copy. Define rollback.
 Step 1  Create new    CREATE TABLE events_v2 ... PARTITION BY RANGE (created_at); create partitions
                       for history and the next months. Create indexes (on empty partitions: cheap).
 Step 2  Dual-write    Deploy app version that writes to old AND new tables (same transaction), or
                       add a trigger on old that copies inserts/updates/deletes to new.
                       (Or use logical replication / CDC from old to new.)
 Step 3  Backfill      Copy history in batches by id range, oldest first, small transactions:
                         INSERT INTO events_v2 SELECT ... FROM events
                         WHERE id >= $lo AND id < $hi ON CONFLICT DO NOTHING;
                       The batch must LOCK its source rows (see "Backfill without resurrecting
                       deleted rows" below). Throttle on replication lag and load; resumable job.
 Step 4  Verify        MANDATORY reconciliation: compare row counts and checksums per range
                       (e.g. md5(string_agg(...)) per batch), find rows missing, extra or different
                       in each table, sample queries, compare query plans on new. Fix and repeat
                       until clean; only then switch.
 Step 5  Switch reads  Feature flag: read from new for a small percentage, then all. Watch errors
                       and latency. Keep dual-write on so you can flip back.
 Step 6  Switch writes New table becomes the source of truth; old table is now the copy (still
                       written) for a safety window.
 Step 7  Contract      After the window: stop writing old, keep a final backup, rename/drop old
                       in a separate release. Drop the triggers. ANALYZE the new table.
```

Details that bite:

| Risk | Mitigation |
|---|---|
| Long locks | `lock_timeout` on every DDL; use `CONCURRENTLY`; never one huge transaction |
| Replica lag and WAL volume | Batch size tuned; pause when lag exceeds a threshold; watch disk |
| Sequence/identity continuity | Set the new identity above the old maximum before switching writes |
| Foreign keys to the old table | Add `NOT VALID` FKs to the new table, validate later; migrate referencing tables in order |
| Updates and deletes during backfill | Dual-write handles changes made after a row is copied. `ON CONFLICT DO NOTHING` alone does NOT make the backfill safe: a row read and then deleted can be re-inserted (a "zombie"), and a stale copy can mask nothing but also fix nothing. Lock the batch's source rows (below) and run the Step 4 reconciliation |
| Primary key on a partitioned table | It must include the partition key: `PRIMARY KEY (id, created_at)`. `id` alone is then not unique in the database's eyes (5.16); keep the uniqueness guarantee from the identity sequence and verify it in reconciliation |
| Bloat and autovacuum | Run `ANALYZE`; new table starts clean |
| Mistakes | Rehearse, script, record each step, keep the old table until confidence is high |

**Backfill without resurrecting deleted rows.** Test setup (a small version of the migration; the trigger is the dual-write of Step 2):

```sql
CREATE TABLE events_old (id integer PRIMARY KEY, created_at timestamptz NOT NULL, payload text);
INSERT INTO events_old SELECT g, timestamptz '2026-01-01' + g * interval '1 hour', 'v1' FROM generate_series(1, 1000) g;
CREATE TABLE events_v2 (id bigint NOT NULL, created_at timestamptz NOT NULL, payload text, PRIMARY KEY (id, created_at)) PARTITION BY RANGE (created_at);
CREATE TABLE events_v2_2026_01 PARTITION OF events_v2 FOR VALUES FROM ('2026-01-01') TO ('2026-02-01');
CREATE TABLE events_v2_2026_02 PARTITION OF events_v2 FOR VALUES FROM ('2026-02-01') TO ('2026-03-01');
CREATE TABLE events_v2_2026_03 PARTITION OF events_v2 FOR VALUES FROM ('2026-03-01') TO ('2026-04-01');

CREATE FUNCTION events_dual_write() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
  IF TG_OP = 'DELETE' THEN
    DELETE FROM events_v2 WHERE id = OLD.id AND created_at = OLD.created_at;
    RETURN OLD;
  END IF;
  IF TG_OP = 'UPDATE' AND NEW.created_at IS DISTINCT FROM OLD.created_at THEN
    DELETE FROM events_v2 WHERE id = OLD.id AND created_at = OLD.created_at;
  END IF;
  INSERT INTO events_v2 (id, created_at, payload) VALUES (NEW.id, NEW.created_at, NEW.payload)
  ON CONFLICT (id, created_at) DO UPDATE SET payload = EXCLUDED.payload;       -- upsert: the newest change wins
  RETURN NEW;
END $$;
CREATE TRIGGER trg_events_dual_write AFTER INSERT OR UPDATE OR DELETE ON events_old
FOR EACH ROW EXECUTE FUNCTION events_dual_write();
```

The unsafe pattern, where the application reads a batch, then writes it in a second statement: another session deletes row 500 in between. The dual-write trigger deletes it from the new table (where it does not exist yet), and then the backfill inserts its stale copy:

```
 backfill (app)                                   another session
 SELECT * FROM events_old WHERE id = 500  -> row
                                                  DELETE FROM events_old WHERE id = 500;   (trigger: nothing to delete in v2)
 INSERT INTO events_v2 VALUES (500, ...) ON CONFLICT DO NOTHING;   -> inserted
 result: in old = 0 rows, in new = 1 row   <- a deleted row came back
```

(Observed in a test run.) The same hole exists for a copy of a row version that an update has since replaced. The fix is to make the read and the write one statement that **locks the source rows** until the batch commits, so any concurrent delete or update must wait, then runs its trigger against a table that already contains the row:

```sql
WITH batch AS (
    SELECT id, created_at, payload FROM events_old
    WHERE id >= $1 AND id < $2
    ORDER BY id
    FOR SHARE                                   -- concurrent UPDATE/DELETE of these rows wait until we commit
)
INSERT INTO events_v2 (id, created_at, payload)
SELECT id, created_at, payload FROM batch
ON CONFLICT (id, created_at) DO NOTHING;        -- the dual-write already stored anything newer; never overwrite it
```

Tested: with one session holding such a batch open (999 rows copied), a concurrent `DELETE FROM events_old WHERE id = 600` showed as waiting; after the batch committed the delete ran, its trigger removed the row from `events_v2`, and old and new both held 998 rows with 0 mismatches. A row deleted *before* the batch started is not read (it is no longer visible), and under Read Committed `FOR SHARE` re-reads the newest version of a row that was updated meanwhile. Locking is cheap here because batches are small and short; keep them so.

Step 4 is then a safety net, not a formality; run it per range until all three counts are zero:

```sql
SELECT count(*) AS missing_in_new FROM events_old o WHERE NOT EXISTS (SELECT 1 FROM events_v2 n WHERE n.id = o.id AND n.created_at = o.created_at);
SELECT count(*) AS extra_in_new   FROM events_v2 n WHERE NOT EXISTS (SELECT 1 FROM events_old o WHERE n.id = o.id AND n.created_at = o.created_at);
SELECT count(*) AS different      FROM events_old o JOIN events_v2 n USING (id, created_at) WHERE o.payload IS DISTINCT FROM n.payload;
```

An alternative for in-place type change: add a `bigint` column, backfill in batches, then swap, though PostgreSQL changing a primary key still needs care (build a unique index concurrently, then attach it as the constraint). Time estimate: backfill throughput of tens of thousands of rows per second means hours, not minutes; plan windows and run at low traffic.

---

# Trade-off cheat sheet

| Decision | Option A | Option B | Choose A when | Choose B when |
|---|---|---|---|---|
| Normalise vs denormalise | Normalised | Denormalised copies | Writes and correctness dominate | A measured read bottleneck exists |
| Key type | bigint identity | UUIDv7 / UUID | Single database, compact keys | Ids generated by many writers; merging systems |
| Soft vs hard delete | Soft | Hard | Undo, audit, retention | Privacy erasure, simplicity |
| Index more vs less | More indexes | Fewer | Read-heavy, proven slow queries | Write-heavy, storage-bound |
| Pagination | Offset | Keyset | Small, bounded, page numbers | Feeds, deep pages, exports |
| Locking | Pessimistic | Optimistic | High contention, short work | Low contention, long think time |
| Isolation | Read Committed + atomic SQL | Serializable + retry | Hot spots handled explicitly | Complex multi-row invariants |
| Replication | Async | Synchronous / quorum | Latency, tolerate small loss | Zero data loss required |
| Consistency vs availability | CP | AP | Money, inventory, locks | Feeds, carts, telemetry |
| Scaling | Vertical + replicas + cache | Sharding | Almost always first | Single primary cannot hold data/writes |
| Shard strategy | Hash | Range / directory | Even load, key lookups | Range scans, tenant moves |
| Distributed transactions | 2PC / consensus SQL | Saga | Few participants, short, ACID needed | Microservices, long processes |
| Multi-tenancy | Shared schema + RLS | DB per tenant | Many small tenants | Few large, regulated tenants |
| JSONB vs columns | JSONB | Real columns | Sparse, evolving attributes | Filtered, joined, constrained data |
| Views | View | Materialized view | Always fresh needed | Expensive aggregate, tolerates staleness |
| Triggers | Trigger | Application / outbox | Invariant must never be bypassed | Business side effects |
| Row vs column store | Row | Column | OLTP | Analytics scans |
| Cache | Cache-aside | None | Read-heavy, tolerates staleness | Needs perfect freshness |
| Backups | Logical | Physical + WAL (PITR) | Small, portable, per-table restore | Large, low RPO |
| Search | Database full-text | Search engine | Modest corpus, simple ranking | Facets, fuzzy, huge scale |

---

# Common mistakes

1. Storing money in floating point, or timestamps without time zone semantics.
2. Missing index on a foreign key column (PostgreSQL does not create one).
3. `SELECT *` in application code, and sorting or filtering by functions that defeat indexes.
4. Read-modify-write in the application instead of an atomic `UPDATE` or a lock: lost updates.
5. Long transactions (open while calling APIs or waiting for users): bloat, locks, blocked migrations.
6. N+1 queries hidden behind an ORM; no query count checks in tests.
7. `OFFSET` pagination on large tables and `COUNT(*)` on every page.
8. Using `NOT IN` with a nullable subquery.
9. Soft delete with a plain UNIQUE constraint (cannot re-create) and forgetting the filter in some queries.
10. Locking rows in inconsistent orders: deadlocks.
11. Retrying non-idempotent operations (double charges, duplicate emails).
12. Running DDL without `lock_timeout`; adding an index without `CONCURRENTLY`; a table-rewriting `ALTER` on a large table.
13. Dual writes to a database and a broker without an outbox.
14. Treating replication as backup; never testing a restore.
15. Reading from asynchronous replicas right after writing.
16. Choosing a shard key from convenience (timestamp) and creating a hot shard; sharding too early.
17. Building SQL by string concatenation; application connecting as a superuser.
18. Over-indexing and never dropping unused indexes.
19. Storing everything in a JSONB column to avoid schema design.
20. Ignoring statistics: no `ANALYZE` after bulk loads, and trusting plans from tiny test data.
21. Treating a cache as the source of truth; no plan for stampedes.
22. Capacity unplanned: disks fill, connections exhausted, transaction-id wraparound warnings ignored.

---

# Practice exercises

Try each on paper or in a local PostgreSQL before reading the hint.

1. **Model it.** Design tables for a library with members, books, copies, authors and loans. Include keys, FKs, a rule that a copy has at most one open loan, and a rule that overdue fines never go negative. *Hint: partial unique index on `(copy_id) WHERE returned_at IS NULL`, `CHECK (fine >= 0)`, junction table `book_authors`.*
2. **Normalise it.** Given `shipments(shipment_id, driver_id, driver_name, driver_phone, vehicle_plate, vehicle_model, route_text)` where a driver has one vehicle, bring it to 3NF. *Hint: `drivers(driver_id, name, phone)`, `vehicles(plate, model, driver_id)`, `shipments(shipment_id, driver_id, route)`; `route_text` containing lists needs its own table.*
3. **Read a plan.** Create a table with 2 million rows, query it by an unindexed column with `EXPLAIN (ANALYZE, BUFFERS)`, add an index, and compare. Then query a low-selectivity column and observe the planner's choice. *Hint: `generate_series` to create data; compare Seq Scan vs Index/Bitmap scan; `ANALYZE` first.*
4. **Fix the N+1.** Write the loop version and the batched `= ANY($1)` version for "orders with their lines" and count queries and elapsed time. *Hint: the second needs 2 queries total.*
5. **Keyset pagination.** Implement a feed with `(created_at, id)` keyset paging and verify no duplicates or gaps while another session inserts rows. Compare with offset at page 10,000. *Hint: row-value comparison and a composite index.*
6. **Reproduce a lost update, then fix it.** Use two `psql` sessions at Read Committed to demonstrate the bank-balance race, then fix with an atomic `UPDATE`, `FOR UPDATE`, and a version column. *Hint: step the two sessions alternately.*
7. **Provoke and cure a deadlock.** Two sessions update rows (1,2) and (2,1). Read the server log, then fix by ordering. *Hint: `ORDER BY id FOR UPDATE` first.*
8. **Job queue.** Build a `jobs` table and run three worker loops using `FOR UPDATE SKIP LOCKED`; prove no job runs twice. *Hint: unique result log keyed by job id.*
9. **Zero-downtime change.** On a 5-million-row table, add a NOT NULL column with a backfill in batches, create an index concurrently, and add a foreign key using `NOT VALID` then `VALIDATE`. Measure lock waits from a concurrent writer. *Hint: `pg_stat_activity` and `lock_timeout`.*
10. **Quorum drill.** For N=5 list for each (W,R) pair whether reads see the latest write and how many node failures writes and reads tolerate. Then argue what you would choose for a shopping cart and for a unique-username check. *Hint: R+W>N; cart tolerates eventual consistency with merge, usernames need a consistent (CP) check or a single owning shard.*
11. **Design review.** Take case study C3 and compute storage for fan-out on write with 10 million users averaging 200 followers and 2 posts/day, keeping 500 items per feed. *Hint (approximate): items stored = 10M x 500 = 5 billion rows. Per row, a heap tuple is about 52 to 56 bytes (24-byte header + 24 bytes of data for two bigints and a timestamptz + a 4-byte line pointer) and the three-column primary key index entry about 32 to 40 bytes, so roughly 90 to 100 bytes per item, which is about 450 to 500 GB; writes = 10M x 2 x 200 = 4 billion feed inserts/day, so the hybrid is needed.*

---

# Glossary

| Term | Meaning |
|---|---|
| ACID | Atomicity, Consistency, Isolation, Durability: transaction guarantees |
| Anomaly | An unwanted result of concurrent execution (dirty read, lost update, write skew) |
| Atomic | Indivisible: all effects happen or none |
| Autovacuum | Background process that runs VACUUM and ANALYZE |
| B-tree | Balanced sorted tree, the default index structure |
| BASE | Basically Available, Soft state, Eventual consistency |
| Bitmap | Bit-vector index or plan node combining row sets |
| Bloat | Wasted space from dead row versions |
| BRIN | Block range index: min/max summaries per block range |
| Buffer cache | Memory area holding recently used pages |
| Candidate key | A minimal set of columns that uniquely identifies a row (defined where first used, in 2.5) |
| CAP | Consistency, Availability, Partition tolerance trade-off |
| CDC | Change data capture: stream of committed changes from the log |
| Checkpoint | Point at which dirty pages are flushed, bounding recovery |
| Composite index | Index over several columns, order matters |
| Consensus | Protocol for agreement among nodes (Raft, Paxos) |
| Consistent hashing | Hashing onto a ring so few keys move when nodes change |
| Covering index | Index containing all columns a query needs |
| CRDT | Data type that merges concurrent updates automatically |
| CTE | Common table expression (`WITH`) |
| Dead tuple | Old row version no longer visible to any transaction |
| Deadlock | Cycle of transactions each waiting on another |
| Denormalisation | Deliberate redundancy for read speed |
| Dimension / fact | Descriptive vs measured tables in a star schema |
| Eventual consistency | Replicas converge if updates stop |
| Expand/contract | Phased schema change compatible with old and new code |
| Fan-out | Spreading one event to many destinations |
| Foreign key | Column referencing another table's key |
| GIN / GiST | Inverted and generalised search tree index types |
| Hash slot | One of a fixed number of buckets (for example Redis Cluster's 16,384) that keys hash into; slots, not keys, are assigned to nodes (6.6, 6.7) |
| Heap | Unordered storage of table rows in pages |
| Hinted handoff | A stand-in node stores a write meant for a node that is down and hands it over when it returns (6.5) |
| HOT update | Heap-only tuple: an update that stays on the same page and creates no new index entries, possible only if no indexed column changed (4.14) |
| HTAP | Hybrid transactional/analytical processing: one engine serving both workloads (6.11) |
| Idempotent | Repeating has the same effect as once |
| Isolation level | How much concurrent transactions may see of each other |
| Junction table | Table implementing a many-to-many relationship |
| Keyset pagination | Paging by "after this key" instead of offset |
| Lag | Delay between leader commit and follower apply |
| Logical shard | A fixed slice of the key space (`hash(key) mod L`), mapped to a server through a shard map (6.6) |
| LSN | Log sequence number: a position in the WAL; used to measure lag and to wait for a replica to catch up (6.2) |
| Leader / follower | Writable node and its copies |
| LSM tree | Log-structured merge tree: memtable plus sorted immutable files |
| Materialized view | Stored result of a query, refreshed on demand |
| MVCC | Multi-version concurrency control |
| N+1 | One query plus one per row: chatty access pattern |
| Normalisation | Organising tables to remove redundancy |
| NULL | Missing/unknown value |
| OLAP / OLTP | Analytical vs transactional workloads |
| Outbox | Table written in the same transaction as the change, to publish events reliably |
| PACELC | CAP extended with latency vs consistency when no partition |
| Partition (table) | Physical piece of a logical table |
| Partition (network) | Nodes unable to communicate |
| PITR | Point-in-time recovery using base backup and WAL |
| Planner | Component choosing the execution plan |
| Primary key | Unique, non-null row identifier |
| Read repair | Fixing a stale replica when a read notices it disagrees with the others (6.5) |
| Quorum | Majority (or R/W counts) required for an operation |
| Raft / Paxos | Consensus algorithms |
| RLS | Row-level security |
| RPO / RTO | Recovery point objective (acceptable data loss, measured in time) / recovery time objective (acceptable downtime); defined in 6.14 and used from 6.1 |
| Saga | Sequence of local transactions with compensations |
| Sargable | "Search-ARGument-able": a predicate shaped so an index can be used (the column stands alone on one side) (5.11) |
| Selectivity | Fraction of rows a predicate keeps |
| Serializable | Outcome equals some serial order of transactions |
| Shard | One horizontal slice of data on its own server(s) |
| Shard map / directory | Table mapping each logical shard to the server that holds it; edited to rebalance (6.6) |
| Over-sharding | Choosing many more logical shards than servers so scaling moves whole shards without rehashing keys (6.6) |
| Physical shard / server | A machine (with replicas) that stores one or more logical shards (6.6) |
| Snapshot | Consistent view of data as of a moment |
| Split brain | Two nodes both acting as leader |
| Surrogate key | Generated, meaningless identifier |
| TOAST | Out-of-line storage of large values |
| Tombstone | Delete marker in LSM/leaderless stores |
| Two-phase commit | Atomic commit protocol across nodes |
| UUIDv7 | Time-ordered UUID |
| VACUUM | Reclaims dead row versions |
| Virtual node | One of many ring positions of a physical node |
| WAL | Write-ahead log |
| Window function | Calculation across related rows without collapsing them |
| Write skew | Anomaly where concurrent transactions each preserve a rule alone but jointly violate it |

---

# Recommended study path

| Stage | Study | Practice |
|---|---|---|
| 1. Weeks 1-2 | SQL basics, joins, aggregates; the PostgreSQL tutorial | Solve SQL puzzles; model a library and a bookstore (exercises 1-2) |
| 2. Weeks 3-4 | Indexes, EXPLAIN, statistics | Generate millions of rows; tune queries (exercises 3-5) |
| 3. Weeks 5-6 | Transactions, MVCC, locks, isolation | Reproduce races with two sessions (exercises 6-8) |
| 4. Weeks 7-8 | Advanced SQL, JSONB, FTS, partitioning, migrations | Do a zero-downtime change on a large table (exercise 9) |
| 5. Weeks 9-10 | Level 6A: replication, read replicas, consensus, CAP, consistency and quorums, then sharding, consistent hashing, NoSQL, caching, outbox | Work through the exercises; sketch a quorum table; do the sharding demo in 6.6 |
| 6. Weeks 11-12 | Level 6B: high availability, backups and PITR, security, monitoring, capacity, `pg_stat_statements` | Run the operations lab (6.22): build a standby, fail over, restore to a point in time, set up logical replication |
| 7. After | Case studies and trade-offs | Use the case studies; read how real systems explain their design |

Resources:

- **Designing Data-Intensive Applications** by Martin Kleppmann: the best single book on replication, partitioning, transactions, consistency and consensus.
- **The PostgreSQL documentation** (postgresql.org/docs): especially Concurrency Control, Performance Tips, Indexes, High Availability, Backup and Restore, and Routine Vacuuming.
- **Use the Index, Luke** (Markus Winand): indexing for SQL developers across engines.
- **Database Internals** by Alex Petrov: storage engines and distributed systems.
- **SQL Performance Explained** (Winand) and **The Art of PostgreSQL** (Dimitri Fontaine) for practical SQL.
- **Readings in Database Systems** ("Red Book") and papers: Dynamo, Bigtable, Spanner, Raft ("In Search of an Understandable Consensus Algorithm").
- **Jepsen** analyses (jepsen.io): how real databases behave under failures.
- Courses: CMU Database Systems (Andy Pavlo) lectures are free online.

Practice ideas: build a small shop with orders and stock and break it with concurrent load; write a job queue on `SKIP LOCKED`; set up streaming replication and kill the primary; schedule a backup and do a timed restore; implement keyset pagination and an outbox relay; load a public dataset (taxi trips, GitHub events) and tune analytic queries with partitioning and a materialized view.

The habit that matters most: form a hypothesis, look at the plan or the metrics, change one thing, measure again.
