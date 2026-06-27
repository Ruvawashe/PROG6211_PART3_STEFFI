# PROG6221 POE — Part 3: Cybersecurity Awareness Chatbot
**Student:** Steffi Tanganyika | **Student No:** ST10496771

## Overview
Part 3 extends the Part 2 WinForms chatbot with four new features:
1. **Task Assistant with MySQL** (Task 1)
2. **Cybersecurity Mini-Game / Quiz** (Task 2)
3. **NLP Simulation** (Task 3)
4. **Activity Log** (Task 4)

---

## Setup

### Step 1: MySQL Setup
1. Install MySQL Server (port 3306, set a root password).
2. Open `DatabaseManager.cs` and replace `yourpassword` with your MySQL root password in both connection strings.
3. Run the app — it auto-creates the `CyberChatbotDB` database and `Tasks` table.

### Step 2: Install NuGet Package
In Visual Studio: Tools → NuGet Package Manager → search `MySql.Data` → Install.

Or via terminal:
```
dotnet add package MySql.Data
```

### Step 3: Run
Press **F5** in Visual Studio 2022.

---

## Features

### Task 1 — Task Assistant + MySQL
- Click **📋 Task Manager** in the sidebar or type phrases like:
  - *"add task"*, *"remind me to..."*, *"set a reminder"*, *"show my tasks"*
- **➕ Add Task** — opens a dialog to enter Title, Description, and optional Reminder.
- **✅ Complete** — marks selected task as done (updates DB).
- **🗑 Delete** — removes selected task from DB.
- **🔄 Refresh** — reloads tasks from MySQL.

### Task 2 — Cybersecurity Quiz (Mini-Game)
- Click **🎮 Start Quiz** or type *"start quiz"*, *"take quiz"*, *"test my knowledge"*.
- 10 randomly selected questions from a bank of 13 (mix of multiple-choice and True/False).
- Answer buttons appear at the bottom — click to select.
- Immediate feedback after each answer with an explanation.
- Final score with motivational feedback.

### Task 3 — NLP Simulation
- The chatbot recognises varied phrasings using keyword detection.
- Examples:
  - *"Can you remind me to update my password?"* → triggers Task Manager
  - *"I'd like to take the quiz"* → starts quiz
  - *"What have you done for me?"* → shows activity log
  - *"Show me recent actions"* → shows activity log
- Uses `string.Contains()` across synonym arrays for flexible matching.
- Falls back to Part 2 ChatbotEngine for cybersecurity topic responses.

### Task 4 — Activity Log
- Every significant action is timestamped and logged automatically:
  - Task added / completed / deleted
  - Quiz started, each answer, quiz completed
  - NLP topic interactions
  - Session start/end
- **View log:** type *"show activity log"*, *"what have you done for me?"*, or click **📋 Activity Log** in the sidebar.
- Displays last 10 actions by default; type *"show full history"* for all entries.

---

## Files
| File | Purpose |
|------|---------|
| `ChatForm.cs` | Main GUI — all controls and event logic |
| `ChatbotEngine.cs` | Part 2 engine — keyword responses, sentiment, memory |
| `QuizManager.cs` | Quiz game — 13 questions, scoring, feedback |
| `DatabaseManager.cs` | MySQL CRUD — add/get/complete/delete tasks |
| `CyberTask.cs` | Task model class |
| `ActivityLog.cs` | In-memory activity log with timestamped entries |
| `AddTaskDialog.cs` | Modal form for adding a new task |
| `Program.cs` | Entry point |
