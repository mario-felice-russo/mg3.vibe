
## 🎯 TOOL INTEGRATI (Strumenti Built-in)

### 1. **read_file**
- Legge il contenuto dei file
- Configurabile con permessi (`always`, `ask`, `never`)

### 2. **write_file**
- Crea nuovi file
- Sovrascrive file esistenti (richiede prima `read_file`)
- Parametro `overwrite=True` per file esistenti
- Best practice: preferire `search_replace` per modifiche parziali

### 3. **search_replace**
- Modifica mirata di file esistenti tramite pattern search/replace
- Preserva il contenuto non modificato
- Ideale per editing sicuro senza perdita di dati

### 4. **bash**
- Esegue comandi shell in un terminale **stateful** (mantiene lo stato tra chiamate)
- Permette automazione completa di task shell
- Configurabile con permessi specifici

### 5. **grep**
- Ricerca ricorsiva nel codice
- Supporto nativo per **ripgrep** (se disponibile)
- Ricerca pattern in intere directory
- Esempio: trovare tutti i `TODO` nel progetto

### 6. **todo / todo_list**
- Gestione di una lista di attività per tracciare il lavoro dell'agente
- Aiuta l'agente a organizzare task complessi in step

---

## 💬 MODALITÀ OPERATIVE

### **Modalità Interattiva** (default)
- Chat conversazionale nel terminale
- Rich UI basata su Textual
- Input multi-linea: `Ctrl+J` o `Shift+Enter`
- Approvazione manuale degli strumenti (safety-first)

### **Modalità Programmatica/Non-Interattiva**
- `vibe --prompt "tuo comando"`
- Piping: `echo "comando" | vibe`
- Auto-approval automatico
- Ideale per scripting e CI/CD

---

## 🎨 INTERFACCIA UTENTE AVANZATA

### **Comandi Slash** (per meta-azioni)
- `/h`, `/help` - Mostra aiuto
- `/stats`, `/status` - Statistiche agente
- `/cfg`, `/config`, `/model`, `/theme` - Modifica configurazioni
- `/r`, `/reload` - Ricarica configurazione da disco
- `/clear`, `/reset` - Cancella cronologia conversazione
- `/log`, `/logpath` - Mostra path del log corrente
- `/compact`, `/summarize` - Compatta cronologia riassumendo
- `/exit`, `/q`, `/quit` - Esci dall'applicazione

### **Scorciatoie da Tastiera**
- `Enter` - Invia messaggio
- `Ctrl+J` / `Shift+Enter` - Inserisci nuova riga
- `Escape` - Interrompi agente o chiudi dialoghi
- `Ctrl+C` - Esci (o cancella input se presente)
- `Ctrl+O` - Toggle visualizzazione output tool
- `Ctrl+T` - Toggle visualizzazione todo list
- `Shift+Tab` - **Toggle modalità auto-approve**

### **Autocompletamento Intelligente**
- **`@path/to/file`** - Autocomplete per percorsi file
- **`/comando`** - Autocomplete per comandi slash
- **`!comando`** - Esecuzione diretta shell (bypass agente)

### **Temi Personalizzabili**
- Selezione tema al primo avvio
- Modificabile via `/theme` in sessione
- Persistenza della scelta

### **Cronologia Persistente**
- Conserva i comandi tra sessioni
- Navigazione con frecce

---

## ⚙️ CONFIGURAZIONE AVANZATA

### **File di Configurazione**
Gerarchia di precedenza:
1. `./.vibe/config.toml` (progetto locale)
2. `~/.vibe/config.toml` (globale utente)
3. Agent-specific config (via `--agent`)

### **Struttura Directory ~/.vibe/**
```
~/.vibe/
├── config.toml          # Configurazione principale
├── .env                 # API keys
├── prompts/             # System prompts personalizzati
│   └── my_prompt.md
├── agents/              # Configurazioni agenti custom
│   └── redteam.toml
├── history/             # Cronologia comandi
└── logs/                # Session logs
```

### **Configurazione Modelli**
```toml
active_model = "devstral-2"  # o "devstral-small-2"
system_prompt_id = "cli"     # Riferimento a prompts/cli.md
```

**Modelli supportati:**
- Devstral 2 (123B, default, gratuito)
- Devstral Small 2 (24B)
- Modelli custom via provider personalizzati

### **Tool Permissions** (Controllo Granulare)
```toml
[tools.bash]
permission = "always"  # "always" | "ask" | "never"

[tools.write_file]
permission = "ask"

[tools.read_file]
permission = "always"
```

### **Abilitazione/Disabilitazione Tools**
```toml
# Nomi esatti
disabled_tools = ["write_file", "bash"]

# Pattern glob
enabled_tools = ["serena_*"]

# Regex (con prefisso re:)
enabled_tools = ["re:^serena_.*$"]

# Regex euristica (pattern riconosciuti)
disabled_tools = ["mcp_*", "grep"]
```

### **System Prompts Personalizzati**
- File in `~/.vibe/prompts/nome.md`
- Riferimento via `system_prompt_id = "nome"`
- Sostituisce il prompt di default `prompts/cli.md`

### **Custom Agents**
File in `~/.vibe/agents/nome.toml`:
```toml
active_model = "devstral-2"
system_prompt_id = "redteam"
disabled_tools = ["search_replace", "write_file"]

[tools.bash]
permission = "always"
```

Uso: `vibe --agent redteam`

### **Integrazione con sistema operativo**
- Copia e incolla dalla clipboard per sistema windows
- Supporto multilinea automatico per incolla e per scrittura del prompt
- salvataggio automatico del prompt in una cartella .\.prompts con nome yyyyMMdd_title_prompt.md con cambio nome file e titolo al /clear
- scrittura e lettura del prompt da file markdown
- visualizzazione di tutti i prompt passati in una barra verticale a sinistra dal nome directory

### Integrazione MAUI
- bottoni testuali senza icone small/piccoli
- interfaccia in stile Mistral con colore chiave arancione
- bottoni tutti arancioni, quelli di comando e di default blu scuro

----

## 🔌 ESTENSIBILITÀ

### **MCP (Model Context Protocol) Servers**
Estendi le capacità di Vibe con server MCP esterni.

**Transport supportati:**
1. **stdio** - Comunicazione via stdin/stdout con subprocess
2. **http** - HTTP sincrono con httpx
3. **streamable-http** - HTTP async con streaming

**Configurazione in config.toml:**
```toml
[[mcp_servers]]
name = "fetch"
transport = "stdio"
command = "python"
args = ["path/to/server.py"]

[[mcp_servers]]
name = "my_http_server"
transport = "http"
url = "http://localhost:8000"
api_key_env = "MY_API_KEY"
api_key_format = "Bearer {}"
api_key_header = "Authorization"
```

**Naming dei tool MCP:**
- Server `fetch` con tool `get_url` → diventa `fetch_get_url`
- Usa underscore, non punti: `serena_list`, non `serena.list`

**Permissions per tool MCP:**
```toml
[tools.fetch_get_url]
permission = "always"
```

---

## 🚀 FLAG CLI

```bash
vibe [FLAGS] [PROMPT]
```

**Flag principali:**
- `--prompt "testo"` - Esegue in modalità non-interattiva
- `--auto-approve` - Approva tutti i tool automaticamente
- `--agent nome` - Usa configurazione agente custom
- Nessun flag - Modalità interattiva (default)

---

## 🔒 SICUREZZA & CONTROLLO

### **Approvazione Tool**
- **Default:** chiede conferma prima di ogni tool
- Preview completa di modifiche/comandi
- Visualizza output dopo esecuzione
- Toggle con `Shift+Tab` in sessione

### **Limiti Configurabili** (menzionati, da configurare)
- Numero massimo di step per sessione
- Costo massimo per sessione
- Prevenzione operazioni rischiose

---

## 🌍 CONTESTO PROGETTO (Project-Aware)

**Scansione automatica:**
- Struttura file/directory (fino a 2 livelli)
- Stato Git (branch, modifiche, status)
- `.gitignore` e `node_modules` ignorati
- Contesto fornito all'agente senza prompt espliciti

---

## 📝 GESTIONE API KEYS

**Precedenza (ordine):**
1. Variabili d'ambiente (`MISTRAL_API_KEY`)
2. File `~/.vibe/.env` (caricato all'avvio)
3. Setup interattivo al primo avvio

**Supporto provider multipli:**
Configurabile in `config.toml` per usare altri provider (Ollama, OpenAI, etc.)

---

## 📦 INSTALLAZIONE

**Metodo 1 - uv (raccomandato):**
```bash
uv tool install mistral-vibe
```

**Metodo 2 - pip:**
```bash
pip install mistral-vibe
```

**Metodo 3 - Zed Extension:**
- Download automatico binari platform-specific
- Solo `vibe-acp`, non `vibe` CLI

**Metodo 4 - Binari Standalone (GitHub Releases):**
- Solo `vibe-acp`
- Include tutte le dipendenze (PyInstaller)

---

## 📊 LOGGING & DEBUG

- Log sessioni in `~/.vibe/logs/`
- Visualizza path con `/log` o `/logpath`
- Utile per debugging e tracciamento

---

Ecco la lista completa e dettagliata di **tutte le cartelle** utilizzate da Mistral Vibe:

---

## 📂 TOTALE CARTELLE: **3 Posizioni Principali**

---

## 1️⃣ **HOME DIRECTORY UTENTE** (Principale)

### **Posizione:** `~/.vibe/`

Di default, Vibe salva la sua configurazione in ~/.vibe/. Questa è la cartella principale per tutte le configurazioni globali dell'utente.

**Struttura completa:**

```
~/.vibe/
├── config.toml          # Configurazione principale globale
├── .env                 # API keys (MISTRAL_API_KEY, API_SERVER_KEY)
├── agents/              # Configurazioni agenti custom
│   ├── redteam.toml
│   └── minimal.toml
├── prompts/             # System prompts personalizzati
│   ├── core.md          # Prompt di default
│   ├── redteam.md
│   └── minimal.md
├── tools/               # Custom tool implementations (opzionale)
├── logs/                # Log delle sessioni
└── history/             # Cronologia comandi (persistente tra sessioni)
```

**Nota:** Puoi sovrascrivere questa posizione impostando la variabile d'ambiente VIBE_HOME.

**Esempio override:**
```bash
export VIBE_HOME=/mnt/storage/my-vibe-config
```
Questo sposta **tutte** le directory da `~/.vibe/` alla nuova posizione.

---

## 2️⃣ **PROJECT DIRECTORY** (Locale, per progetto)

### **Posizione:** `./.vibe/` (nella root del progetto)

Ogni progetto può avere la sua configurazione locale che **sovrascrive** le impostazioni globali per quel progetto specifico.

**Struttura:**
```
/path/to/your/project/
└── .vibe/
    └── config.toml      # Configurazione specifica del progetto
```

**Precedenza configurazione:**
1. `./.vibe/config.toml` (progetto locale) → **MASSIMA priorità**
2. `~/.vibe/config.toml` (globale utente) → Fallback
3. Agent-specific config via `--agent` → Override runtime

**Trusted Folders (Sicurezza):**
La cartella `.vibe/` locale richiede approvazione utente al primo utilizzo (introdotto in v1.2.0) per prevenire esecuzione di configurazioni non fidate.

---

## 3️⃣ **CONFIG DIRECTORY ALTERNATIVA** (Linux/macOS standard)

### **Posizione:** `~/.config/vibe/`

Menzionata nella documentazione come possibile location alternativa per seguire lo standard XDG su Linux/macOS, ma **non è la default** né la più comunemente usata.

---

## 🗂️ RIEPILOGO SOTTOCARTELLE

### **~/.vibe/agents/** 
- Configurazioni di agenti custom (file `.toml`)
- Esempio: `redteam.toml`, `minimal.toml`, `docs.toml`
- Uso: `vibe --agent redteam`

### **~/.vibe/prompts/**
- System prompts personalizzati in markdown (`.md`)
- Il prompt di default è `prompts/cli.md` dalla directory di installazione
- Prompt custom: `~/.vibe/prompts/my_prompt.md`
- Riferimento via `system_prompt_id = "my_prompt"` in config

### **~/.vibe/logs/**
- Log di tutte le sessioni di Vibe
- Visualizzabili con `/log` o `/logpath` durante una sessione
- Utili per debugging e analisi post-mortem

### **~/.vibe/history/**
- Cronologia comandi persistente tra sessioni
- Permette navigazione con frecce su/giù
- Mantiene storico di tutti i prompt precedenti

### **~/.vibe/tools/** (opzionale)
- Directory per custom tool implementations
- Non obbligatoria, menzionata nella struttura

---

## 🔑 FILE SPECIALI (non cartelle, ma importanti)

### **~/.vibe/config.toml**
Configurazione principale in formato TOML

### **~/.vibe/.env**
Caricato automaticamente all'avvio di Vibe per API keys:
```
MISTRAL_API_KEY=your_key_here
API_SERVER_KEY=another_key
OPENROUTER_API_KEY=...
```

---

## 🌍 VARIABILI D'AMBIENTE

L'applicazione utilizzerà le cartella della versione cli originale per configurare e scrivere i dati in output, a seconda dei case, a partire dalla cartella home dell'utente, o nella cartella locale del progetto.

### **VIBE_HOME**
- **Default:** `~/.vibe/`
- **Uso:** Cambia tutte le posizioni delle directory
- **Esempio:**
  ```bash
  export VIBE_HOME=/custom/path
  # Ora tutto va in /custom/path/config.toml, /custom/path/logs/, etc.
  ```

### **MISTRAL_API_KEY**
- Precedenza: ENV var > `~/.vibe/.env` > Setup interattivo

---

## 📋 SISTEMA DI PRECEDENZA

**Ordine di caricamento configurazione (dal più basso al più alto):**

1. Configurazione di default embedded nel codice
2. `~/.vibe/config.toml` (globale utente)
3. `./.vibe/config.toml` (progetto locale)
4. `--agent nome` (runtime, carica `~/.vibe/agents/nome.toml`)
5. Environment variables (sempre priorità massima)

---

## 💡 BEST PRACTICES

### **Organizzazione consigliata:**

**Per settings personali globali:**
- Usa `~/.vibe/config.toml`
- Crea agenti custom in `~/.vibe/agents/`
- System prompts reusabili in `~/.vibe/prompts/`

**Per progetti specifici:**
- Crea `./.vibe/config.toml` nella root del progetto
- Override solo le impostazioni necessarie
- Commita `.vibe/config.toml` nel repo se vuoi condividerla col team

**Per sicurezza:**
- MAI committare `~/.vibe/.env` (contiene API keys)
- Usa `.gitignore` per escludere `.vibe/.env`
- Usa permessi `ask` per tool pericolosi come `bash` e `write_file`

---

## 📊 SOMMARIO RAPIDO

| Cartella | Posizione | Scopo | Override VIBE_HOME? |
|----------|-----------|-------|---------------------|
| **~/.vibe/** | Home utente | Config globale, logs, history | ✅ Sì |
| **~/.vibe/agents/** | Home utente | Agenti custom | ✅ Sì |
| **~/.vibe/prompts/** | Home utente | System prompts | ✅ Sì |
| **~/.vibe/logs/** | Home utente | Session logs | ✅ Sì |
| **~/.vibe/history/** | Home utente | Cronologia comandi | ✅ Sì |
| **~/.vibe/tools/** | Home utente | Tool custom (opzionale) | ✅ Sì |
| **./.vibe/** | Root progetto | Config locale progetto | ❌ No |
| **~/.config/vibe/** | Config XDG | Alternativa (raro) | ❌ No |

---

In sintesi: Mistral Vibe usa **principalmente 2 posizioni** (`~/.vibe/` per globale e `./.vibe/` per locale), con **6 sottocartelle** standard nella home directory.
