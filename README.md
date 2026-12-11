# Realm of Pages

Aplicație de urmărire a lecturii cu Blazor, ASP.NET Core Web API, EF Core și PostgreSQL.

## Funcționalități

| Rol | Funcționalități |
| --- | --- |
| Cititor | Jurnal cu progres în pagini și data finalizării, niveluri, streak, insigne, istoric XP, deblocarea genurilor, recenzii, clasament lunar, concursuri, premii, prieteni și grupuri de lectură |
| Moderator | Coada de recenzii, aprobare și respingere motivată, provocări cu XP, concursuri cu recenzii și premii, evidența tichetelor și voucherelor utilizate |
| Administrator | Roluri și blocarea conturilor, catalogul de cărți, arborele genurilor, coeficienții de complexitate și regulile de inactivitate |

La finalizarea unei cărți se aplică multiplicatorul de complexitate la XP-ul de bază. Catalogul poate stabili direct valoarea de bază. Dacă este lăsată necompletată, aplicația o estimează proporțional cu lungimea cărții, la 100 XP pentru 560 de pagini. Recenzia aprobată acordă 50 XP. Clasamentul însumează XP-ul înregistrat în luna curentă.

După 14 zile fără progres, bonusurile de XP ale provocărilor se amână până la reluarea lecturii în două zile consecutive. Administratorul poate modifica ambele praguri. XP-ul total și recompensele pentru cărți și recenzii se păstrează. Insigna „Pasăre de noapte” se acordă pentru progres salvat între 22:00 și 05:00, iar „Jaguarul” pentru o carte de minimum 150 de pagini terminată în cel mult trei zile calendaristice de lectură, calculate de la primul progres înregistrat. Orele și datele sunt evaluate în fusul Europe/Bucharest.

Pentru un concurs, moderatorul definește perioada de trimitere, genul opțional, numărul de recenzii validate și premiul. Cititorul selectează concursul când trimite recenzia. O recenzie trimisă în termen poate fi aprobată și după închiderea concursului. La atingerea pragului, cititorul primește automat premiul și o notificare în aplicație.

## Pornire locală

Ai nevoie de SDK-ul .NET 10 sau mai nou, runtime-ul ASP.NET Core 10 și un server PostgreSQL pornit. Creează în PostgreSQL o bază de date goală dedicată aplicației, de exemplu `realm_of_pages_demo`. Contul de conectare trebuie să poată crea tabele în baza respectivă. Aplicația creează schema și catalogul inițial la prima pornire.

Dacă PostgreSQL este instalat local pe Windows, poți crea baza și din PowerShell. Comanda cere parola contului PostgreSQL în terminal.

```powershell
& 'C:/Program Files/PostgreSQL/19/bin/createdb.exe' -h 127.0.0.1 -p 5432 -U postgres -W realm_of_pages_demo
```

Pentru instalarea manuală a schemei, rulează `realm-of-pages-schema.sql` o singură dată în baza goală. În pgAdmin, deschide fișierul în Query Tool pe baza nouă. Din rădăcina repo-ului poți folosi și `psql`.

```powershell
psql -h 127.0.0.1 -p 5432 -U postgres -W -d realm_of_pages_demo -v ON_ERROR_STOP=1 -f realm-of-pages-schema.sql
```

Fișierul conține structura bazei. Aplicația adaugă catalogul la prima pornire. Pentru conturile de prezentare, folosește pașii din secțiunea „Pregătirea demonstrației”.

Din rădăcina repo-ului, configurează conexiunea în User Secrets. Înlocuiește valorile pentru utilizator și parolă cu cele locale. Dacă PostgreSQL folosește alt port, ajustează și portul.

```powershell
dotnet user-secrets set --project realm-of-pages "ConnectionStrings:Realm" "Host=127.0.0.1;Port=5432;Database=realm_of_pages_demo;Username=UTILIZATOR;Password=PAROLA"
```

Pentru rularea obișnuită, configurează înainte de prima pornire parola contului inițial `administrator`. Cititorii își pot crea cont din aplicație, iar administratorul poate schimba rolul conturilor create.

```powershell
dotnet user-secrets set --project realm-of-pages "Setup:AdminPassword" "ALEGE_O_PAROLĂ"
dotnet run --project realm-of-pages --launch-profile http
```

Deschide [Realm of Pages](http://localhost:5107). Profilul HTTP este destinat rulării locale.

## Pregătirea demonstrației

Folosește o bază dedicată demonstrației. Comanda explicită de resetare recreează cele trei conturi demo, șterge datele asociate acelor conturi și readuce coeficientul „Ridicată” la ×1,5. Data de demonstrație trebuie să fie miercuri, joi sau vineri, ca cele două cărți terminate anterior să fie în aceeași săptămână calendaristică. Variabilele rămân active în fereastra PowerShell curentă.

Oprește mai întâi aplicația dacă rulează, apoi execută:

```powershell
$env:Demo__Enabled = 'true'
$env:Demo__Date = '2026-11-26'
dotnet run --project realm-of-pages --launch-profile http -- --reset-demo
dotnet run --project realm-of-pages --launch-profile http
```

| Cont demo | Parolă | Rol |
| --- | --- | --- |
| `cititor` | `Cititor.Demo1!` | Cititor |
| `moderator` | `Moderator.Demo1!` | Moderator |
| `administrator` | `Admin.Demo1!` | Administrator |

### Scenariu de prezentare

1. Intră ca `cititor`. Panoul arată **Nivel 5 · Ucenic al Paginilor**, **800/1000 XP** și **7 zile**.
2. Deschide Jurnalul, caută **Crimă și pedeapsă** și salvează **560** în câmpul pentru totalul paginilor citite. Cartea este terminată, apar **+150 XP** și insigna săptămânală, iar progresul devine **950/1000 XP** și **8 zile**.
3. Scrie o recenzie de minimum 80 de caractere și trimite-o. Profilul afișează **În așteptare… +50 XP bonus la validare**.
4. Intră ca `moderator` și aprobă recenzia. Cardul dispare din coadă și contorul scade.
5. Revino ca `cititor`. Panoul afișează notificarea de aprobare, animația **Level Up! Nivel 6** și **0/1200 XP**. Recenzia validată este vizibilă și în Comunitate.
6. Intră ca `administrator` pentru a arăta editarea rolurilor, blocarea și deblocarea conturilor, configurarea arborelui de genuri și a coeficienților de complexitate.
7. Opțional, demonstrează provocarea activă. După scenariul principal, adaugă și termină **Mândrie și prejudecată**. A patra carte din săptămână deblochează bonusul de **75 XP** pe lângă XP-ul propriu al cărții.

Pentru o repetiție identică, folosește o bază dedicată fără provocări suplimentare active în săptămâna de demo.

### Verificarea funcțiilor suplimentare

1. Cu moderatorul, publică un concurs activ pentru o recenzie validată, cu premiu „Tichet eveniment”. Cu un cititor, termină o carte eligibilă și selectează concursul când trimiți recenzia. După aprobare, verifică tichetul în **Concursuri** și marchează-l apoi ca utilizat din panoul moderatorului.
2. Creează al doilea cont de cititor. Apreciază o recenzie validată, trimite o cerere de prietenie și accept-o din celălalt cont. Creează un grup, alătură-te cu al doilea cont și publică un mesaj în discuție.
3. Verifică **Clasament** după acordarea XP și deschide **Profil** pentru tranzacțiile proprii. În panoul de administrare, modifică un coeficient și verifică efectul la finalizarea unei cărți noi.
