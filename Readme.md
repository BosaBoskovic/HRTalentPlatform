# HRTalentPlatform

REST API napravljen u C# .NET 8 kao test zadatak za poziciju .NET praktikanta.

Aplikacija omogućava dodavanje kandidata, upravljanje njihovim vještinama i pretragu — osnovne CRUD operacije kroz REST endpointe.

## Tehnologije

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core 8
- PostgreSQL
- xUnit + EF Core InMemory za testove

## Pokretanje

Potrebno je imati instaliran .NET 8 SDK i PostgreSQL.

U `appsettings.json` unesi svoje podatke za konekciju:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=HRTalentPlatform;Username=your_user;Password=your_password"
}
```

Zatim:

```bash
dotnet ef database update
dotnet run --project HRTalentPlatform
```

Swagger je dostupan na `https://localhost:{port}/swagger`.

Baza se automatski popuni seed podacima pri prvom pokretanju, tako da odmah ima nešto za testirati.

### Testovi

```bash
dotnet test
```

38 testova, svi prolaze.

## Endpointi

**Kandidati**
- `GET /api/candidates` — svi kandidati
- `GET /api/candidates/{id}` — jedan kandidat
- `GET /api/candidates/search?name=&skillIds=` — pretraga po imenu i/ili vještinama
- `POST /api/candidates` — dodavanje kandidata
- `PUT /api/candidates/{id}` — izmjena kandidata
- `DELETE /api/candidates/{id}` — brisanje kandidata
- `POST /api/candidates/{candidateId}/skills/{skillId}` — dodavanje vještine kandidatu
- `DELETE /api/candidates/{candidateId}/skills/{skillId}` — uklanjanje vještine

**Vještine**
- `GET /api/skills` — sve vještine
- `GET /api/skills/{id}` — jedna vještina
- `POST /api/skills` — dodavanje vještine
- `DELETE /api/skills/{id}` — brisanje vještine

## Šta mi je bilo najzanimljivije

Najzanimljiviji dio za mene bila je many-to-many veza između kandidata i vještina, i sve odluke koje iz toga prate.

Na prvi pogled djeluje jednostavno — join tabela sa dva strana ključa. Ali ima tu sitnica koje treba promisliti.

Prva je **case sensitivity**. Odlučila sam da `"C# Programming"` i `"c# programming"` budu ista stvar, jer bi u praksi to sigurno pravilo probleme. Zbog toga se sve sprema lowercase, i u servisnom sloju i na nivou baze kroz EF Core `HasConversion`. Unique index na imenu vještine i emailu kandidata onda radi kako treba bez obzira kako korisnik ukuca.

Druga je što sam htjela da greška pri dodavanju duplikata bude čitljiva poruka, a ne sirova baza greška. Composite primary key na `(CandidateId, SkillId)` bi i sam spriječio duplikate, ali sam dodala provjeru u servisnom sloju koja baca `InvalidOperationException` sa normalnom porukom.

Treća je pretraga po više vještina istovremeno. Implementirala sam AND logiku — kandidat mora imati sve tražene vještine, ne samo jednu. To sam riješila ulančavanjem `.Where()` u petlji, što je jednostavno ali radi tačno ono što treba.