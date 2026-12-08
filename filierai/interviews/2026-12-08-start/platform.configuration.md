---
node: platform.configuration
outcome: decided
answer: "environment-variables"
reason: null
author: maintainer
area: backend
method: none
delegated_to: null
decision: null
adr: null
date: 2026-12-08
---

Recommendation: Environment variables over `appsettings.json`: one connection string and `Database:MigrateOnStartup`, no secrets today. ASP.NET Core default; a real secret needs a new decision. The suite has no method for this node yet.

Comment: confirmed.
