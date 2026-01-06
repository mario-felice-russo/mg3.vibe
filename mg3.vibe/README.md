# mg3.vibe - Progetto MAUI

## Descrizione
Questo progetto è un'applicazione multi-piattaforma sviluppata utilizzando .NET MAUI (Multi-platform App UI). L'applicazione è configurata per supportare multiple piattaforme, tra cui Android, iOS, Mac e Windows.

## Struttura del Progetto

### Progetto Principale
- **mg3.vibe**: Il progetto principale che contiene la logica dell'applicazione e le risorse condivise.
  - **App.xaml**: Definisce l'applicazione e le risorse globali.
  - **App.xaml.cs**: Contiene la logica dell'applicazione.
  - **AppShell.xaml**: Definisce la shell dell'applicazione.
  - **AppShell.xaml.cs**: Contiene la logica della shell dell'applicazione.
  - **MainPage.xaml**: Definisce la pagina principale dell'applicazione.
  - **MainPage.xaml.cs**: Contiene la logica della pagina principale.
  - **MauiProgramExtensions.cs**: Contiene le estensioni per la configurazione dell'applicazione MAUI.
  - **Resources**: Cartella che contiene le risorse dell'applicazione.
    - **Fonts**: Contiene i font utilizzati nell'applicazione.
    - **Images**: Contiene le immagini utilizzate nell'applicazione.
    - **Raw**: Contiene le risorse raw utilizzate nell'applicazione.
    - **Styles**: Contiene gli stili dell'applicazione.
      - **Colors.xaml**: Definisce i colori utilizzati nell'applicazione.
      - **Styles.xaml**: Definisce gli stili utilizzati nell'applicazione.

### Progetti Specifici per Piattaforma
- **mg3.vibe.Droid**: Progetto specifico per Android.
  - **MainActivity.cs**: Definisce l'attività principale per Android.
  - **MainApplication.cs**: Definisce l'applicazione principale per Android.
  - **MauiProgram.cs**: Configura l'applicazione MAUI per Android.
  - **AndroidManifest.xml**: Definisce il manifesto dell'applicazione Android.

- **mg3.vibe.iOS**: Progetto specifico per iOS.
  - **AppDelegate.cs**: Definisce il delegato dell'applicazione per iOS.
  - **Main.cs**: Definisce il punto di ingresso dell'applicazione per iOS.
  - **MauiProgram.cs**: Configura l'applicazione MAUI per iOS.

- **mg3.vibe.Mac**: Progetto specifico per Mac.
  - **AppDelegate.cs**: Definisce il delegato dell'applicazione per Mac.
  - **Main.cs**: Definisce il punto di ingresso dell'applicazione per Mac.
  - **MauiProgram.cs**: Configura l'applicazione MAUI per Mac.

- **mg3.vibe.WinUI**: Progetto specifico per Windows.
  - **App.xaml**: Definisce l'applicazione per Windows.
  - **App.xaml.cs**: Contiene la logica dell'applicazione per Windows.
  - **MauiProgram.cs**: Configura l'applicazione MAUI per Windows.

## Funzionalità Attuali
- **Pagina Principale**: La pagina principale dell'applicazione contiene un pulsante che conta il numero di volte in cui viene cliccato.
- **Stili**: L'applicazione utilizza stili predefiniti per i controlli comuni come pulsanti, etichette, caselle di testo, ecc.
- **Risorse**: L'applicazione utilizza risorse come font, immagini e colori per migliorare l'aspetto visivo.

## Funzionalità da Estendere
1. **Navigazione**: Aggiungere la navigazione tra diverse pagine dell'applicazione.
2. **Servizi**: Aggiungere servizi per la gestione dei dati e delle operazioni comuni.
3. **Localizzazione**: Aggiungere il supporto per la localizzazione dell'applicazione.
4. **Temi**: Aggiungere il supporto per i temi chiari e scuri.
5. **Notifiche**: Aggiungere il supporto per le notifiche push.
6. **Autenticazione**: Aggiungere il supporto per l'autenticazione degli utenti.
7. **Database**: Aggiungere il supporto per la memorizzazione dei dati locali.
8. **API**: Aggiungere il supporto per la chiamata alle API esterne.
9. **Animazioni**: Aggiungere animazioni per migliorare l'esperienza utente.
10. **Test**: Aggiungere test unitari e di integrazione.

## Come Eseguire il Progetto
1. Assicurarsi di avere installato .NET SDK 9.0 o superiore.
2. Assicurarsi di avere installato il workload di MAUI.
3. Aprire la soluzione in Visual Studio o in un altro ambiente di sviluppo.
4. Selezionare la piattaforma di destinazione (Android, iOS, Mac o Windows).
5. Eseguire il progetto.

## Come Compilare il Progetto
1. Aprire un terminale nella cartella del progetto.
2. Eseguire il comando `dotnet build mg3.vibe.sln` per compilare l'intera soluzione.
3. Eseguire il comando `dotnet build mg3.vibe\mg3.vibe.csproj` per compilare solo il progetto principale.

## Come Eseguire il Progetto
1. Aprire un terminale nella cartella del progetto.
2. Eseguire il comando `dotnet run --project mg3.vibe.WinUI\mg3.vibe.WinUI.csproj` per eseguire il progetto su Windows.
3. Eseguire il comando `dotnet run --project mg3.vibe.Droid\mg3.vibe.Droid.csproj` per eseguire il progetto su Android.
4. Eseguire il comando `dotnet run --project mg3.vibe.iOS\mg3.vibe.iOS.csproj` per eseguire il progetto su iOS.
5. Eseguire il comando `dotnet run --project mg3.vibe.Mac\mg3.vibe.Mac.csproj` per eseguire il progetto su Mac.

## Dipendenze
- .NET SDK 9.0 o superiore
- Workload di MAUI
- Pacchetti NuGet:
  - Microsoft.Maui.Controls
  - Microsoft.Extensions.Logging.Debug

## Note
- Assicurarsi di avere configurato correttamente l'ambiente di sviluppo per ogni piattaforma.
- Assicurarsi di avere installato gli strumenti necessari per lo sviluppo su ogni piattaforma.
- Assicurarsi di avere configurato correttamente i dispositivi o gli emulator per lo sviluppo su ogni piattaforma.
