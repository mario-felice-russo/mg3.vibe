# 📋 Piano di Esecuzione Mistral Vibe

## 🎯 Obiettivo
Implementare Mistral Vibe come interfaccia CLI avanzata per il progetto MAUI esistente, integrando tutte le funzionalità descritte nel prompt.

## 📁 Analisi Struttura Progetto
Il progetto attuale è una applicazione MAUI con struttura multi-piattaforma:
- `mg3.vibe/` - Progetto principale MAUI
- `mg3.vibe.Droid/` - Android
- `mg3.vibe.iOS/` - iOS
- `mg3.vibe.Mac/` - Mac Catalyst
- `mg3.vibe.WinUI/` - Windows

## 🔧 Fasi di Implementazione

### Fase 1: Setup Iniziale (1-2 giorni)
- [x] Analizzare struttura progetto esistente
- [x] Creare directory `.vibe/` nella root del progetto
- [x] Configurare file `config.toml` base
- [x] Verificare compatibilità con .NET 9.0

### Fase 2: Integrazione CLI (3-5 giorni)
- [x] Implementare interfaccia CLI basata su Textual
- [x] Aggiungere comandi slash (`/help`, `/status`, `/config`)
- [x] Implementare sistema di autocompletamento
- [x] Configurare scorciatoie da tastiera

### Fase 3: Tool Integration (5-7 giorni)
- [ ] Implementare `read_file` con permessi configurabili
- [ ] Implementare `write_file` con sicurezza overwrite
- [ ] Implementare `search_replace` con pattern matching
- [ ] Implementare `bash` con shell stateful
- [ ] Implementare `grep` con ripgrep support
- [ ] Implementare `todo` per task management

### Fase 4: System Prompts (2-3 giorni)
- [ ] Creare prompt di default in `prompts/cli.md`
- [ ] Implementare sistema di caricamento prompt personalizzati
- [ ] Aggiungere supporto per prompt markdown
- [ ] Configurare system_prompt_id in config.toml

### Fase 5: Configurazione Avanzata (3-4 giorni)
- [ ] Implementare sistema di precedenza configurazione
- [ ] Aggiungere supporto per agenti custom
- [ ] Configurare tool permissions granulari
- [ ] Implementare VIBE_HOME override
- [ ] Aggiungere supporto per variabili d'ambiente

### Fase 6: Integrazione MAUI (4-6 giorni)
- [ ] Adattare interfaccia MAUI esistente
- [ ] Aggiungere bottoni testuali arancioni
- [ ] Implementare tema Mistral con colore chiave
- [ ] Configurare bottoni di comando blu scuro
- [ ] Verificare compatibilità cross-platform

### Fase 7: Estensibilità (3-5 giorni)
- [ ] Implementare MCP Server support
- [ ] Aggiungere transport stdio/http
- [ ] Configurare naming convention per tool MCP
- [ ] Implementare permissions per tool MCP

### Fase 8: Sicurezza (2-3 giorni)
- [ ] Implementare sistema di approvazione tool
- [ ] Aggiungere trusted folders mechanism
- [ ] Configurare permessi default sicuri
- [ ] Implementare limiti configurabili

### Fase 9: Testing (5-7 giorni)
- [ ] Testare tutti i tool individualmente
- [ ] Verificare integrazione cross-platform
- [ ] Testare modalità interattiva e non-interattiva
- [ ] Validare sistema di configurazione
- [ ] Testare estensibilità MCP

### Fase 10: Documentazione (3-4 giorni)
- [ ] Creare documentazione utente
- [ ] Scrivere esempi di utilizzo
- [ ] Documentare sistema di configurazione
- [ ] Creare guide per estensibilità

## 📅 Timeline Stimata
- **Totale:** 35-45 giorni lavorativi
- **Fase Critica:** Integrazione MAUI (Fase 6)
- **Priorità Alta:** Tool Integration (Fase 3)

## 🎯 Milestone
1. **MVP:** Setup + CLI + Tool Basic (Fasi 1-3) - 9-14 giorni
2. **Beta:** System Prompts + Config (Fasi 4-5) - 5-7 giorni
3. **Release Candidate:** Integrazione MAUI (Fase 6) - 4-6 giorni
4. **Stabile:** Estensibilità + Sicurezza (Fasi 7-8) - 5-8 giorni
5. **Completa:** Testing + Documentazione (Fasi 9-10) - 8-11 giorni

## 🔒 Considerazioni di Sicurezza
- Implementare approvazione manuale per tool pericolosi
- Configurare permessi default a "ask" per write_file e bash
- Aggiungere trusted folders mechanism per .vibe/
- Implementare limiti di costo e step per sessione

## 📊 Metriche di Successo
- Tutti i tool funzionanti e testati
- Integrazione MAUI completa e funzionale
- Sistema di configurazione flessibile e sicuro
- Documentazione completa e esempi funzionanti
- Cross-platform compatibility verificata

## 🚀 Integrazione con Windows
1. Espandere il progetto MAUI attuale aggiungendo le feature specificate
2. Utilizzare i file di configurazione tipici di mistral-vibe, ricevandoli dalla directory .vibe nella home dell'utente (seguiranno specifiche relative ai percorsi utilizzati da mistral-vibe)
3. Supportare il copia ed incolla di testo, di immagini e di file da clipboard windows (nel caso corrente)
4. Salvare i prompt utente in un unico file denominato [yyyyMMdd]_[Title]_[serial-number].prompt e saranno in formato markdown, che cambierà al \clear incrementando il serial-number nel caso di data identica e titolo non definito. Alla definizione del titolo rinominare il file opportunamente.
5. I prompt verranno salvati nella cartella locale nello specifico percorso .\.vibe\prompt 
6. Segue la lista completa e dettagliata di **tutte le cartelle** utilizzate da Mistral Vibe, che utilizzeremo in lettura per compatibilità con mistral-vibe.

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
