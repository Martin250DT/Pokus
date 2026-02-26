# ChatHealthcareWinForms

WinForms aplikácia na .NET Framework 4.7 pre komunikáciu s OpenAI chat endpointom v healthcare režime.

## Funkcie
- vstupná otázka cez parameter príkazového riadku,
- chat okno s históriou komunikácie,
- export celej komunikácie do `.rtf` súboru,
- konfigurovateľný endpoint/model cez `App.config`.

## Spustenie
1. Otvorte `Pokus.sln` vo Visual Studiu.
2. Nastavte API kľúč v aplikácii do poľa **OpenAI API kľúč**.
3. Voliteľne spustite s prvou otázkou ako argument:
   - napr. `ChatHealthcareWinForms.exe "Aké sú varovné príznaky sepsy?"`

## Konfigurácia
V `ChatHealthcareWinForms/App.config`:
- `OpenAIBaseUrl` (predvolene `https://api.openai.com`),
- `OpenAIChatPath` (predvolene `/v1/chat/completions`),
- `OpenAIModel` (predvolene `gpt-4o-mini`),
- `OpenAIHealthcareProfile` (predvolene `healthcare`).

> Poznámka: "OpenAI for healthcare" býva v praxi riešené organizačnými/produktovými nastaveniami. V tejto ukážke sa healthcare režim posiela ako metadata parameter.
