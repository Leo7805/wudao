# 无道 (wudao) — AI Translation Assistant

A desktop translation tool with offline dictionary support and online AI enhancement.

---

## 🚀 Overview

wudao is a personal translation assistant designed for fast, minimal workflow:

- Instant translation from selected text
- Offline dictionary lookup (fast & reliable)
- Online AI-powered translation and explanation (via OpenAI)
- Local caching using SQLite to reduce repeated API calls

The system follows a **client-first architecture** with optional backend enhancement.

---

## 🧱 Architecture

### ClientDesktop (Electron)

Responsible for:

- UI (popup window, settings, history)
- Clipboard and shortcut handling
- Text classification (word / phrase / sentence)
- Local SQLite storage (history + cache)
- Offline dictionary lookup
- Routing logic (offline vs online)

---

### ServerApi (.NET 10 Minimal API)

Responsible for:

- `/api/translate`
- OpenAI integration
- Prompt handling
- Returning structured translation results

> The backend is **stateless** and does not store data.

---

## 🔁 Data Flow

### Online
