Open it with **Statistics** on a connection, the Server menu or toolbar, or the Start Window.

![Server Statistics: cards with the server's counters above the table of commands](images/server-statistics.png)

The numbers are what the server has counted since it started, or since its counters were last reset. They do not update by themselves: click **Refresh** to read them again. To watch values change live, use the [monitor](monitoring.md#live-monitor).

## Cards

| Card | Shows |
|---|---|
| Commands processed | All commands run, and how many per second right now. |
| Keyspace hit ratio | The share of key lookups that found a key, with the hits and misses. |
| Connections received | All connections accepted, with how many were rejected and how many clients are connected now. |
| Expired keys | Keys removed because their TTL ran out, and the server's estimate of keys that have expired but are still in memory. |
| Evicted keys | Keys removed to stay under the memory limit, and the `maxmemory-policy` that decides which. |
| Network | Data received and sent. |
| Pub/Sub | Channels with subscribers, and pattern subscriptions. |
| Keys | Keys in all databases, and how many have a TTL. |
| Error replies | Errors the server has answered with, and how many of them were unexpected (Redis 6.2+). |
| Last fork | How long the latest save or rewrite paused the server. |

## Commands

Under the cards is every command the server has run, busiest first. Click a header to sort by it.

| Column | Shows |
|---|---|
| Calls, % of calls | How often the command ran, and its share of all calls. |
| Total time (ms) | The time the server has spent on it altogether. |
| Per call (µs) | The average time of one call. |
| p50, p99, p99.9 (µs) | Latency percentiles: 99% of the calls were at least as fast as p99 (Redis 7+). |
| Rejected, Failed | Calls refused before they ran, and calls that ended in an error (Redis 6.2+). |

Columns the server does not report are hidden. The line at the bottom counts the commands used, and what Remkeep Studio's own connection has sent.

## What to look for

- **What keeps the server busy**: sort by **Total time (ms)**. A cheap command called very often can cost more than a slow one called rarely.
- **Slow commands**: sort by **Per call (µs)**, or by **p99** to find commands that are usually fast but sometimes slow. The [slow log](monitoring.md#slow-log) shows the exact calls.
- **A low hit ratio** on a cache means that many lookups find nothing: keys may expire too early, or be evicted.
- **Evicted keys** that keep growing mean the memory limit is reached. The [Memory Analyzer](memory-analyzer.md) shows what fills it.

## Starting from zero

To measure only what happens from now on, reset the counters in the [console](console.md), then click **Refresh**:

```
CONFIG RESETSTAT
```

This resets the counters for everyone who uses the server, so check that no monitoring relies on them. It is refused on [read-only](security.md#read-only-connections) connections.

## Redis Cluster

On a [Redis Cluster](connections.md#redis-cluster), **All nodes** adds up the primaries' counters. Pick a node to see only that one.
