# JWT autentimise katsetamine

Käivita projekt Development-profiiliga: `dotnet run --project KooliProjekt.WebAPI --launch-profile http`. Kohalik SQL Server LocalDB peab olema kättesaadav. Arenduskäivitamisel rakendatakse migratsioonid ja lisatakse näidiskontod, kui neid veel ei ole.

Swagger: http://localhost:5086/swagger . Käivita `POST /api/Authentication/authenticate` ja sisesta `userName` ning `password`.

- Administraator: `admin` / `Admin-demo-2026!`
- Tavakasutaja: `kasutaja` / `Kasutaja-demo-2026!`

Vastuse `value` on JWT. Saada see kaitstud päringule päisega `Authorization: Bearer TOKEN`. Postmani kogu `KooliProjekt.postman_collection.json` sisaldab mõlema konto jaoks sisselogimis-, lugemis- ja salvestamispäringuid; kogu käivitamine lisab andmebaasi testkliendid.

Kasutajate salvestamise käsk on rakendusesiseseks kasutuseks ning seda ei ole HTTP kaudu avaldatud. See salvestab ka IsAdmin väärtuse ja räsib uue parooli. JWT võti ja demoparoolid on ainult arenduseks: päriskeskkonnas tuleb võti anda turvalisest konfiguratsioonist ning demokontosid mitte kasutada.
