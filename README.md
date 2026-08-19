# 🕌 Rattil — Quran Learning Web Platform

A full-stack **ASP.NET Core MVC (.NET 8)** web application for learning Quran recitation — lessons, Tajweed, quizzes, gamification, real-time messaging, and an admin content-management area — backed by **SQL Server**.

> 📝 This repository is a write-up / showcase of the platform and its design.

## ✨ What Rattil does

| Role | What they can do |
|---|---|
| **Guest** | Browse the lesson catalogue |
| **Student** | Take lessons & quizzes, earn badges, chat, receive notifications |
| **Teacher** | Create lessons, quizzes and media (with an approval workflow) |
| **Admin** | Manage users and approve content from a dedicated admin area |

## 🔑 Key features
- **Real-time 1-to-1 chat** — a two-pane messaging UI with live **AJAX polling**, send / read / delete, and grouped **unread-count** queries.
- **Notifications** — a bell with an unread badge and "new message" alerts across every role.
- **Lessons, quizzes & gamification** — lesson delivery, quizzes and a badge/gamification system.
- **Admin content management** — a content-approval workflow (teacher submits → *Pending* → admin approves → live) and user management.
- **Trilingual UI** — English, Arabic and Malay via a localisation service, including full **right-to-left (RTL)** layout for Arabic.

## 🏗️ Architecture

```
Browser → Controller (C#) → Service → Repository (SQL) → SQL Server → Razor view → Browser
```

Clean, layered design: **Controllers** (ASP.NET Core MVC) → **Services** → **Repositories** (the only place that runs SQL) → **SQL Server**, with **Razor** views and **JavaScript (AJAX)** for live features.

**Framework:** ASP.NET Core MVC on **.NET 8** · **Database:** **SQL Server** (run in Docker).

## 🧰 Tech
`C#` · `ASP.NET Core MVC (.NET 8)` · `SQL Server` · `Razor` · `JavaScript (AJAX)` · `HTML` · `CSS`
