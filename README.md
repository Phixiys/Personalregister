# Personalregister

Ett enkelt personalregister i form av en konsolapplikation, byggt i C#/.NET för ett mindre företag i restaurangbranschen.

Applikationen låter användaren registrera anställda med namn och månadslön och skriva ut registret som en tabell i konsolen.

## Krav

Kunden ställde två krav:

1. Registret ska kunna ta emot och lagra anställda med namn och lön via inmatning i konsolen. Persistent lagring krävs inte.
2. Programmet ska kunna skriva ut registret i konsolen.

Båda kraven är uppfyllda. Datan lagras i minnet och försvinner när programmet avslutas.

## Funktioner

- Lägga till anställda med namn och månadslön
- Visa registret som en tabell med antal anställda och total lönesumma
- Validering av inmatning:
  - Namnet får inte vara tomt
  - Lönen måste vara ett giltigt belopp och får inte vara negativ
- Lönen kan skrivas med decimalkomma eller decimalpunkt, med eller utan mellanslag som tusentalsavgränsare (`28500`, `28500,50`, `28500.50`, `28 500`)
- Programmet kraschar inte vid felaktig inmatning, utan visar ett felmeddelande och frågar igen

## Förutsättningar

- [.NET SDK](https://dotnet.microsoft.com/download) 10.0 eller senare

Kontrollera installerad version:

```bash
dotnet --version
```

## Kom igång

Klona eller ladda ner projektet och gå till solution-mappen.

Kör applikationen:

```bash
dotnet run --project Personalregister
```

## Användning

När programmet startar visas en meny:

```
=== Personalregister ===
1. Lägg till anställd
2. Visa register
0. Avsluta
Välj:
```

### Lägga till en anställd

Välj `1` och ange namn och månadslön:

```
--- Lägg till anställd ---
Namn: Petra
Månadslön (kr): 45000
Petra har lagts till i registret.
```

### Visa registret

Välj `2`:

```
--- Personalregister ---

Namn                         Lön
-----------------------------------
Petra                  32 000,00 kr
Erik                   28 500,50 kr
Lisa                   30 000,75 kr
-----------------------------------
Antal anställda: 3
Total lönesumma:       90 501,25 kr
```

Beloppens format (decimaltecken och tusentalsavgränsare) följer datorns språkinställning.

### Avsluta

Välj `0`. Programmet avslutas också om indata tar slut (Ctrl+D på macOS/Linux, Ctrl+Z följt av Enter på Windows).

## Projektstruktur

````
.
├── Personalregister.sln
├── Personalregister/                 Konsolapplikationen
│   ├── Program.cs                    Meny, inmatning och utskrift
│   ├── Employee.cs                   En anställd (namn och lön)
│   └── EmployeeRegistry.cs           Håller alla anställda i minnet
```                                                                                                                                      |

Lön lagras som `decimal` för att undvika avrundningsfel vid beräkningar med pengar.

Validering sker i två lager:

- **I `Program`**: användarvänlig validering som visar felmeddelande och frågar igen.
- **I `Employee`**: en säkerhetsspärr som kastar undantag om ogiltig data ändå skulle skickas in.
````
