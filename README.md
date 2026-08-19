# 🕌 Rattil — Quran Learning Web Platform

A full-stack **ASP.NET Core MVC (.NET 8)** web application for learning Quran recitation — lessons, Tajweed, quizzes, gamification, real-time messaging and an admin content-management area, backed by **SQL Server**.

> 📝 **About this repo:** Rattil was built by a university team. This repository is a **write-up / showcase** of the system and of **my own contribution** to it (see **[What I built](#-what-i-built)**). The full source — including other members' modules — is kept private.

---

## ✨ What Rattil does

| Role | What they can do |
|---|---|
| **Guest** | Browse the lesson catalogue |
| **Student** | Take lessons & quizzes, earn badges, chat, receive notifications |
| **Teacher** | Create lessons, quizzes and media (with an approval workflow) |
| **Admin** | Manage users and approve content from a dedicated admin area |

---

## 🏗️ Architecture

Rattil follows a clean, layered design — every request flows through the same path:

```
Browser  →  Controller (C#)  →  Service  →  Repository (SQL)  →  SQL Server
                                                                       │
Browser  ←  Razor view (HTML)  ←──────────  Controller  ←─────────────┘
```

| Layer | Role | Tech |
|---|---|---|
| **Controllers** | receive web requests | C# (ASP.NET Core MVC) |
| **Services** | reusable logic (auth, notifications, localisation…) | C# |
| **Repositories** | the only place that runs SQL | C# + SQL Server |
| **Views** | render the pages | Razor (`.cshtml`) |
| **Front-end** | live / interactive bits | JavaScript (AJAX), CSS |

**Framework:** ASP.NET Core MVC on **.NET 8** · **Database:** **SQL Server** (run in Docker).

---

## 🙋 What I built

I owned the **communication & internationalisation** slice, end to end (database → repository → controller → Razor view → JavaScript → CSS):

- **Real-time 1-to-1 chat** — a two-pane messaging UI with live **AJAX polling**, send / read / delete, and grouped **unread-count** SQL queries.
- **Notifications** — a bell with an **unread badge** and "new message" alerts across every user role.
- **Feedback module** — a public feedback form (guest or member) with an admin review screen.
- **Daily content** — the daily Hadith / Dua card and its admin management.
- **Trilingual UI** — English, Arabic and Malay via a localisation service, including full **right-to-left (RTL)** layout for Arabic, plus the shared application shell / navigation.

---

## 🧰 Tech

`C#` · `ASP.NET Core MVC (.NET 8)` · `SQL Server` · `Razor` · `JavaScript (AJAX)` · `HTML` · `CSS`

---

## ▶️ Running it (overview)

Rattil runs on **.NET 8** with a **SQL Server** database (Docker):

```bash
# 1. start SQL Server in Docker
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<your-password>" \
  -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest

# 2. apply the schema + seed data, then run the app
dotnet run
```

> Credentials are supplied via configuration at runtime — no secrets are committed to this repository.

---

## 👥 Credits

Built as a four-member university team project at **Asia Pacific University (APU)**. The features listed under **[What I built](#-what-i-built)** are my own contribution.
