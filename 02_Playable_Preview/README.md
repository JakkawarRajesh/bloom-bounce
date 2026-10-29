# Playable preview

Open `index.html` in Chrome. Choose a garden, tap a labeled bud, and try to bring every creature home. Hint, undo and retry are available.

| File | Purpose |
|---|---|
| `index.html` | Standalone browser export |
| `bloom-bounce-play.html` | Editable source fragment used by the conversation visualization |
| `verify-inline-play.cjs` | Automated checks of the four boards and movement rules |
| `verification-result.json` | Result captured when this project was packaged |

From this folder, run:

```powershell
node .\verify-inline-play.cjs
```

The check needs Node.js and no installed npm packages. It verifies winning routes, state immutability, creature-order independence, harmless distant taps and representative failure states. It does not prove mobile readiness or player enjoyment.

After editing the source, regenerate the standalone export using the installed visualization exporter on this machine:

```powershell
& 'D:\youTube_for_hostorical_political\.venv\Scripts\python.exe' 'C:\Users\jakka\.codex\plugins\cache\openai-bundled\visualize\1.0.49\skills\visualize\scripts\render.py' '.\bloom-bounce-play.html' '.\index.html'
```

The exporter path is specific to the currently installed plugin version. The exported game remains separate from this helper. Browser storage may be unavailable in private browsing or restricted file contexts; production saving is still an open checklist item.
