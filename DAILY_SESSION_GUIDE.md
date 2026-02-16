# Daily Session Guide - Cursor Workflow

> **Goal**: Never lose context. Every session picks up exactly where the last one left off.

---

## The Daily Rhythm

```
MORNING (Start of Day)          MID-SESSION (Active Work)         EVENING (End of Day)
┌─────────────────────┐    ┌─────────────────────────┐    ┌──────────────────────┐
│ 1. Restore Context  │    │ 4. Build & Test Loop    │    │ 7. Update Logs       │
│ 2. Pick Module      │ →  │ 5. One Module at a Time │ →  │ 8. Commit Changes    │
│ 3. Plan Before Code │    │ 6. Mid-Session Check    │    │ 9. Prepare Tomorrow  │
└─────────────────────┘    └─────────────────────────┘    └──────────────────────┘
```

---

## MORNING SESSION (Context Restore - 15 min)

### Step 1: Restore Context
Open a NEW Cursor chat and paste this as your first message:

```
Read these files to understand the current project state:
@MIGRATION_LOG.md
@MODULE_MIGRATION_CHECKLIST.md
@.cursor/rules/project-context.mdc

Then tell me:
1. What was last worked on?
2. What's pending/next?
3. Any known issues?
```

> **Why**: The `.cursor/rules/project-context.mdc` file auto-loads in every chat (it's an always-apply rule), but explicitly referencing the logs ensures Cursor reads the latest state.

### Step 2: Pick Today's Module
Choose ONE module from `MODULE_MIGRATION_CHECKLIST.md`:
- Continue an in-progress module, OR
- Start the next prioritized module

### Step 3: Plan Before Code
Tell Cursor:
```
I'm working on [MODULE NAME] today. 
Read the checklist in MODULE_MIGRATION_CHECKLIST.md for this module.
What step am I on? Let's plan the approach before coding.
```

---

## MID-SESSION (Active Development)

### Step 4: Build & Test Loop
After every significant change:
1. **Backend**: `dotnet build` (check 0 errors)
2. **Frontend**: Watch terminal for "Application bundle generation complete"
3. **Browser**: Refresh and test the specific feature

### Step 5: One Module at a Time
- Do NOT jump between modules
- Finish current step before starting next
- If blocked, note it in the checklist and move to next step

### Step 6: Mid-Session Context Check (Every 2-3 Hours)
If your Cursor chat gets long (50+ messages), start a fresh chat:

```
I'm continuing work on the Hemodialysis Scheduler.
Read these for context:
@MIGRATION_LOG.md
@MODULE_MIGRATION_CHECKLIST.md

I was working on [MODULE NAME], specifically [STEP X].
Here's what I just completed: [brief summary]
Here's what I need to do next: [next task]
```

> **Why**: Long chats degrade Cursor's performance. Fresh chats with good context files work better.

---

## EVENING SESSION (Context Save - 10 min)

### Step 7: Update the Logs
Tell Cursor at the end of your session:

```
Update MIGRATION_LOG.md with today's session:
- What was done (with file names)
- Decisions made
- Known issues found  
- What's pending for next session

Also update MODULE_MIGRATION_CHECKLIST.md:
- Mark completed steps [x]
- Note any blocked steps [!]
- Add any new steps discovered
```

### Step 8: Commit Changes
```
git add -A
git commit -m "feat: [module name] - [what was done]"
```

### Step 9: Prepare Tomorrow's Context
Write a brief note at the top of MIGRATION_LOG.md:

```markdown
## NEXT SESSION PICKUP
- Continue: [module name], Step [X]
- Start with: [specific file or task]
- Watch out for: [any gotcha]
```

---

## Context Preservation Strategies

### Strategy 1: The @ Reference Method
Always reference project files using `@` in Cursor:
- `@MIGRATION_LOG.md` - What's been done
- `@MODULE_MIGRATION_CHECKLIST.md` - What's in progress  
- `@Backend/Controllers/PatientsController.cs` - Specific file context

### Strategy 2: The Summary Prompt
When starting a new chat mid-project:
```
I'm working on the Hemodialysis Scheduler project.
Here's a summary of the current state:
- Branch: syncfusion-integration
- Current module: [name]
- Last change: [what]
- Next step: [what]
- Backend running on: localhost:5000
- Frontend running on: localhost:4200
Please read @MIGRATION_LOG.md for full context.
```

### Strategy 3: The Cursor Rules Auto-Load
The `.cursor/rules/project-context.mdc` file automatically loads in every chat.
It contains:
- Tech stack details
- File locations
- Known gotchas (timezone, SQLite vs SQL Server, etc.)
- Testing checklist

**Keep this file updated** when major architectural decisions change.

### Strategy 4: Git Commit Messages as Context
Use descriptive commit messages that future-you can scan:
```
feat(bed-assignment): add ward bed map with occupied/available display
fix(timezone): send dates as YYYY-MM-DD to prevent UTC shift
fix(discharge): use SCOPE_IDENTITY() instead of last_insert_rowid()
```

---

## Quick Commands Reference

### Start Backend
```powershell
cd Backend
dotnet run
```

### Start Frontend  
```powershell
cd Frontend/hd-scheduler-app
npm start
```

### Kill Locked Port
```powershell
netstat -ano | Select-String ":5000"
taskkill /PID <pid> /F
```

### Database Query (via sqlcmd)
```powershell
sqlcmd -S your-server.database.windows.net -U admin -P password -d HdSchedulerDB -I -Q "YOUR QUERY"
```

### Check What Changed
```powershell
git status
git diff --stat
```

---

## When Things Go Wrong

| Problem | Quick Fix |
|---------|-----------|
| Lost context in long chat | Start new chat, reference @MIGRATION_LOG.md |
| Cursor gives wrong advice | It forgot the tech stack. Say "Read @.cursor/rules/project-context.mdc first" |
| Backend won't start | Check port 5000, kill old process |
| Frontend won't compile | Check terminal for NG errors, read the error line |
| Database column missing | Run ALTER TABLE manually via sqlcmd |
| Date off by 1 day | Timezone bug - use YYYY-MM-DD format |
| File locked during build | Kill the running backend process |

---

## Weekly Review (Friday)
1. Read through MIGRATION_LOG.md entries for the week
2. Update MODULE_MIGRATION_CHECKLIST.md backlog priorities
3. Archive completed modules
4. Update `.cursor/rules/project-context.mdc` if architecture changed
5. Push all changes to remote
