# 📋 Fasi di Implementazione Mistral Vibe

## 🎯 Obiettivo
Implementare Mistral Vibe come interfaccia CLI avanzata per il progetto MAUI esistente, integrando tutte le funzionalità descritte nel prompt.

## 📁 Analisi Struttura Progetto
Il progetto attuale è una applicazione MAUI con struttura multi-piattaforma:
- `mg3.vibe/` - Progetto principale MAUI
- `mg3.vibe.Droid/` - Android
- `mg3.vibe.iOS/` - iOS
- `mg3.vibe.Mac/` - Mac Catalyst
- `mg3.vibe.WinUI/` - Windows

## 🔧 Fasi di Implementazione Dettagliate

### Fase 1: Setup Iniziale (1-2 giorni) ✅
**Stato:** COMPLETATA (Configurazione MAUI già esistente)
- [x] Analizzare struttura progetto esistente
- [x] Creare directory `.vibe/` nella root del progetto
- [x] Configurare file `config.toml` base
- [x] Verificare compatibilità con .NET 9.0

**Verifica:**
- ✅ Struttura MAUI esistente e funzionante
- ✅ Progetto configurato per .NET 9.0 (versione 9.0.308)
- ✅ Directory `.vibe/` creata con successo
- ✅ File `config.toml` configurato con permessi tool
- ✅ Directory `prompts/` creata con prompt CLI di default
- ✅ Configurazione MAUI integrata nel config.toml

**Risultati:**
- Directory `.vibe/` creata con struttura base
- File `config.toml` con configurazione tool e MAUI
- Prompt di default in `.vibe/prompts/cli.md`
- Compatibilità .NET 9.0 verificata

### Fase 2: Integrazione CLI (3-5 giorni) ✅
**Stato:** COMPLETATA
- [x] Implementare interfaccia CLI basata su Spectre.Console
- [x] Aggiungere comandi slash (`/help`, `/status`, `/config`)
- [x] Implementare sistema di autocompletamento (base)
- [x] Configurare scorciatoie da tastiera (base)

**Risultati:**
- ✅ CLI interfaccia funzionante con Spectre.Console
- ✅ Comandi slash implementati: `/help`, `/status`, `/config`, `/exit`
- ✅ Sistema di parsing comandi funzionante
- ✅ Gestione input utente interattiva
- ✅ Test CLI completato con successo

**Struttura creata:**
```
CLI/
├── VibeCli.cs          # Implementazione CLI principale
├── Program.cs          # Entry point CLI
├── mg3.vibe.CLI.csproj # Progetto CLI
└── TestProgram.cs      # Test CLI
```

### Fase 3: Tool Integration (5-7 giorni) ✅
**Stato:** COMPLETATA (6/6 tool implementati)
- [x] Implementare `read_file` con permessi configurabili
- [x] Implementare `write_file` con sicurezza overwrite
- [x] Implementare `search_replace` con pattern matching
- [x] Implementare `bash` con shell stateful (Windows cmd.exe)
- [x] Implementare `grep` con ripgrep support (Windows findstr)
- [x] Implementare `todo` per task management

**Risultati:**
- ✅ 6 tool completi implementati e testati
- ✅ Sistema di permessi funzionante per tutti i tool
- ✅ Integrazione completa con configurazione TOML
- ✅ Gestione errori e sicurezza base implementata
- ✅ Test automatici completati con successo
- ✅ Compatibilità Windows verificata (cmd.exe/findstr)

**Struttura creata:**
```
Tools/
├── IVibeTool.cs          # Interfaccia base per i tool
├── ReadFileTool.cs       # Lettura file con offset/limit
├── WriteFileTool.cs      # Scrittura file con sicurezza
├── SearchReplaceTool.cs  # Ricerca/sostituzione regex
├── BashTool.cs           # Esecuzione comandi shell
├── GrepTool.cs           # Ricerca pattern nei file
├── TodoTool.cs           # Gestione task list
├── ToolManager.cs        # Gestione tool e permessi
├── TestTools.cs          # Test automatici
└── mg3.vibe.Tools.csproj # Progetto tool
```

**Test risultati:**
- ✅ read_file: Lettura configurazione TOML completata
- ✅ write_file: Creazione file con approvazione testata
- ✅ search_replace: Sostituzione testo con regex verificata
- ✅ bash: Esecuzione comandi shell funzionante (Windows)
- ✅ grep: Ricerca pattern nei file completata
- ✅ todo: Gestione task list implementata e testata
- ✅ Sistema permessi: Caricamento da config.toml per tutti i tool
- ✅ Integrazione completa: Tutti i tool registrati in ToolManager

### Fase 4: System Prompts (2-3 giorni) ✅
- [x] Creare prompt di default in `prompts/cli.md`
- [x] Implementare sistema di caricamento prompt personalizzati
- [x] Aggiungere supporto per prompt markdown
- [x] Configurare system_prompt_id in config.toml

**Struttura:**
```
.vibe/
└── prompts/
    ├── cli.md          # Prompt di default
    └── custom.md       # Prompt personalizzati
```

**Risultati:**
- ✅ PromptManager implementato con caching e gestione errori
- ✅ Supporto per prompt markdown con parsing avanzato
- ✅ Sistema di caricamento prompt personalizzati funzionante
- ✅ Integrazione con ToolManager completata
- ✅ Configurazione system_prompt_id funzionante
- ✅ Test completi e funzionanti

### Fase 5: Configurazione Avanzata (3-4 giorni)
- [ ] Implementare sistema di precedenza configurazione
- [ ] Aggiungere supporto per agenti custom
- [ ] Configurare tool permissions granulari
- [ ] Implementare VIBE_HOME override
- [ ] Aggiungere supporto per variabili d'ambiente

**Precedenza:**
1. `./.vibe/config.toml` (locale)
2. `~/.vibe/config.toml` (globale)
3. `--agent nome` (runtime)
4. Environment variables

### Fase 6: Integrazione MAUI (4-6 giorni)
- [ ] Adattare interfaccia MAUI esistente
- [ ] Aggiungere bottoni testuali arancioni
- [ ] Implementare tema Mistral con colore chiave
- [ ] Configurare bottoni di comando blu scuro
- [ ] Verificare compatibilità cross-platform

**Stile:**
- Colore chiave: arancione Mistral
- Bottoni comando: blu scuro
- Bottoni testuali: senza icone, small

### Fase 7: Estensibilità (3-5 giorni)
- [ ] Implementare MCP Server support
- [ ] Aggiungere transport stdio/http
- [ ] Configurare naming convention per tool MCP
- [ ] Implementare permissions per tool MCP

**Transport:**
- stdio: stdin/stdout con subprocess
- http: HTTP sincrono con httpx
- streamable-http: HTTP async con streaming

### Fase 8: Sicurezza (2-3 giorni)
- [ ] Implementare sistema di approvazione tool
- [ ] Aggiungere trusted folders mechanism
- [ ] Configurare permessi default sicuri
- [ ] Implementare limiti configurabili

**Permessi default:**
- `read_file`: always
- `write_file`: ask
- `bash`: ask
- `grep`: always

### Fase 9: Testing (5-7 giorni)
- [ ] Testare tutti i tool individualmente
- [ ] Verificare integrazione cross-platform
- [ ] Testare modalità interattiva e non-interattiva
- [ ] Validare sistema di configurazione
- [ ] Testare estensibilità MCP

**Piattaforme:**
- Windows (WinUI)
- Android
- iOS
- Mac Catalyst

### Fase 10: Documentazione (3-4 giorni)
- [ ] Creare documentazione utente
- [ ] Scrivere esempi di utilizzo
- [ ] Documentare sistema di configurazione
- [ ] Creare guide per estensibilità

**Formati:**
- Markdown per documentazione
- Esempi in formato code
- Guide passo-passo

## 📅 Timeline Stimata
- **Totale:** 35-45 giorni lavorativi
- **Fase Critica:** Integrazione MAUI (Fase 6)
- **Priorità Alta:** Tool Integration (Fase 3)

## 🎯 Milestone
1. **MVP:** Setup + CLI + Tool Basic (Fasi 1-3) - 9-14 giorni ✅
2. **Beta:** System Prompts + Config (Fasi 4-5) - 5-7 giorni 🚧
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

## 🚀 Prossimi Passi
1. ✅ Fase 1 completata (Setup Iniziale)
2. ✅ Struttura `.vibe/` creata e configurata
3. ✅ Fase 2 completata (Integrazione CLI)
4. ✅ Fase 3 completata: Tutti i tool implementati e testati
   - ✅ bash: Implementato con supporto Windows (cmd.exe)
   - ✅ grep: Implementato con supporto Windows (findstr)
   - ✅ todo: Implementato con gestione task list JSON
   - ✅ Test completi: Tutti i tool funzionanti e integrati
5. ✅ Fase 4 completata (System Prompts)
   - ✅ PromptManager implementato con caching
   - ✅ Supporto markdown per prompt
   - ✅ Sistema di caricamento prompt personalizzati
   - ✅ Integrazione con ToolManager
6. Iniziare Fase 5 (Configurazione Avanzata)
7. Implementare sistema di precedenza configurazione
8. Aggiungere supporto per agenti custom