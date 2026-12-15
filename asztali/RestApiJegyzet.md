# ASP. NET Core REST API, Konzol és WPF kliens - Saját jegyzet

Ebben a jegyzetben összefoglaltam magamnak az ASP. NET Core Web API készítés, a memóriabeli CSV adatkezelés, a konzolos `HttpClient` hívások és a WPF grafikus felület legfontosabb részeit. Azért írtam le ilyen részletesen a buktatókat is, mert korábban több olyan apró beállításon elúsztam (például a CSV másolásán, a Singleton életcikluson vagy a JSON kis- és nagybetű érzékenységén), amiket elsőre nehéz észrevenni hibakeresés közben.

Minden részben egy általános adatmodellt (`DataItem`) használok példaként, amelyben van azonosító, név, szöveges érték, évszám és kategória. Ha más mezőkkel dolgozom, csak az osztály tulajdonságait, a CSV oszlopindexeket és az útvonalakat kell átírnom. A lenti ábrán felrajzoltam magamnak, hogyan kapcsolódik össze a három projekt egy Solution-ön belül, és miért fontos az indítási sorrend.

---

## Projektek létrehozása és Visual Studio beállítások

Mindig egyetlen Solution-be érdemes tenni a Web API projektet, a konzol alkalmazást és a WPF alkalmazást is. Nekem nagyon bevált, ha felveszek melléjük egy negyedik `Class Library` projektet is (pl. `Projekt_Shared`), mert így a modell osztályokat és a HTTP kommunikációs osztályt elég egyszer megírni, utána pedig a többi projektnél csak fel kell venni rá a hivatkozást (`Dependencies -> Add Project Reference`).

| Projekt sablon Visual Studio-ban | Példa név | Mire figyeljek létrehozáskor | Feladata |
| :--- | :--- | :--- | :--- |
| ASP. NET Core Web API | `Projekt_API` | A **Use controllers** pipa legyen bekapcsolva | CSV betöltés, adattároló, végpontok |
| Console App | `Projekt_Console` | Ugyanaz a .NET verzió (pl. `.NET 10.0`) | Lekérdezések, bekérések, kiírások |
| WPF Application | `Projekt_WPF` | `.NET 10.0-windows` | Grafikus ablak, listák, űrlapok |
| Class Library (ha csinálok) | `Projekt_Shared` | Ugyanaz a .NET verzió | Közös modell, DTO, `ApiService` |

Mielőtt bármit kódolok, ezt a pár beállítást mindig rögtön meg szoktam csinálni a Visual Studio-ban, hogy később ne dobjon felesleges hibákat:

- A kapott `.csv` fájlt beteszem az API projektbe, rákattintok a Solution Explorerben, és a Properties résznél a **Copy to Output Directory** értéket **Copy if newer** (vagy Copy always) állásba teszem, különben futáskor nem fogja megtalálni a fájlt.
- A `Properties/launchSettings.json` fájlban megnézem a `http` profilhoz tartozó `applicationUrl` címet (például `http://localhost:5079`), és ezt a portot írom majd be a kliensekbe is.
- A sablon által generált `WeatherForecast.cs` és `WeatherForecastController.cs` fájlokat ki szoktam törölni, hogy ne legyenek útban.
- A Solution-re jobb klikk -> **Configure Startup Projects -> Multiple startup projects** alatt beállítom, hogy az API és az aktuális kliens együtt induljon (vagy az API-t elindítom külön `Ctrl+F5`-tel a háttérben, mielőtt a klienst futtatom).

Ha nem kattintgatva állítom be a CSV másolását, hanem közvetlenül az API `.csproj` fájljában, akkor ez az XML részlet kell a `<Project>` tagon belülre:

```xml
<ItemGroup>
  <None Update="adatok.csv">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

---

## Adatmodell és bemeneti DTO osztály

Először mindig megnézem a CSV fájl első sorát (a fejlécet) és a mezők típusait. Különösen arra kell figyelnem, hogy ha egy összeg vagy számérték **szövegként** van előírva (például `"50000"` vagy `"15 000 Ft"`), akkor a modellben `string` típusú tulajdonságnak kell lennie, nem `int`-nek. Viszont ha később maximumot vagy minimumot kell számolni belőle, szövegként összehasonlítva hibás eredményt adna, mert ABC sorrendben `"50000"` nagyobb lenne, mint `"1000000"`.

Emiatt szoktam felvenni a modellbe egy segéd-tulajdonságot (`NumericValue`), ami kiszedi a szövegből a számjegyeket és `int`-té alakítja őket.

A modellnél ezekre szoktam figyelni:
- Minden `string` mezőnek adok `= string.Empty;` kezdőértéket, hogy ne legyenek nullable figyelmeztetések.
- A `string.Concat(Value.Where(char.IsDigit))` azért jó, mert egyszerre eltünteti a szóközöket, a pontokat és a mértékegységet (pl. `Ft`) is.
- A `[JsonIgnore]` attribútum (`using System.Text.Json.Serialization;`) kötelező a `NumericValue` fölé, mert különben ez a segédmező is belekerülne a JSON válaszba, pedig csak számoláshoz kell.
- Ha közös `Shared` projektet használok, ebbe teszem a fájlt; ha nem, akkor az API-ba és a kliensekbe is bemásolom ugyanazokkal a mezőnevekkel.

```csharp
public class DataItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Category { get; set; } = string.Empty;
    [JsonIgnore]
    public int NumericValue => int.TryParse(string.Concat(Value.Where(char.IsDigit)), out int n) ? n : 0;
}
```

Új rekord felvételénél (`POST`) az azonosítót a szerver generálja automatikusan, módosításnál (`PUT`) pedig az URL útvonalában megy át az `id`. Régebben ugyanazt a teljes modellt használtam bemenetnek is, de az csak kavarodást okozott, mert a JSON törzsben ott maradt egy felesleges `id` mező, amit úgyis felül kellett írni.

Sokkal átláthatóbb, ha készítek egy külön bemeneti osztályt (`DataItemInput`), amiben egyáltalán nincs `Id` tulajdonság, csak a többi adatmező.

Miért praktikus ez a külön DTO osztály:
- A `POST` és `PUT` végpontok `[FromBody]` paramétereként tisztán látszik, pontosan milyen adatokat kell beküldeni.
- Ugyanezt az osztályt használom a WPF kliensben is, amikor a `TextBox`-ok tartalmát összerakom küldéshez.
- Mivel nincs benne `Id`, véletlenül sem tudok kliens oldalról rossz azonosítót beküldeni új elem létrehozásánál.
- Ha mégis az eredeti osztályt használnám egy egyszerűbb esetben, akkor a szerveren mindenképp felül kell írni az érkező `Id` értéket a generált vagy útvonalbeli számmal.

```csharp
public class DataItemInput
{
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Category { get; set; } = string.Empty;
}
```

---

## CSV beolvasás és adattároló (`IDataStore`)

Órán úgy csináltuk az API demóban is, hogy az adattárolást kiszerveztük egy interfész mögé (`IDataStore`), így a kontroller nem közvetlenül a fájllal vagy a listával foglalkozik, hanem megkapja a tárolót konstruktoron keresztül (Dependency Injection). Ez nekem is sokkal átláthatóbbá tette a kódot, mert egy helyen vannak a memóriabeli műveletek.

Az interfészbe ezt az öt metódust szoktam felvenni:
- `GetAll()` visszaadja az összes tárolt elemet, erre épülnek majd a kontrollerben a szűrések és a kategóriák.
- `GetById(int id)` megkeres egy rekordot, és ha nincs meg, akkor `null`-t ad vissza.
- `Add(DataItemInput input)` kiszámolja a következő szabad azonosítót, elmenti az új elemet, és visszaadja a kész `DataItem` objektumot (már az új `Id`-val együtt).
- `Update(int id, DataItemInput input)` `bool` értékkel jelzi, hogy létezett-e az elem és sikerült-e frissíteni.
- `Delete(int id)` szintén `bool`-t ad vissza, így a kontroller tudja, hogy `404`-et vagy sikeres választ küldjön.

```csharp
public interface IDataStore
{
    IEnumerable<DataItem> GetAll();
    DataItem? GetById(int id);
    DataItem Add(DataItemInput input);
    bool Update(int id, DataItemInput input);
    bool Delete(int id);
}
```

A megvalósító osztályban (`CsvDataStore`) `Dictionary<int, DataItem>` tárolót használok, mert a kulcs maga az `Id`, így nem kell ciklusokkal keresgélni módosításnál vagy törlésnél. A CSV beolvasás a konstruktorban fut le, amikor az API elindul.

A CSV olvasásnál korábban ezekkel szívtam meg, ezért külön felírtam magamnak:
- Az elérési utat mindig `Path.Combine(AppContext.BaseDirectory, "adatok.csv")` módon rakom össze, mert sima relatív útvonalnál néha máshol keresi a fájlt.
- Mindig adom az `Encoding.UTF8` paramétert (`using System.Text;`), különben elromlanak a magyar ékezetek (`ő`, `ű`).
- A `.Skip(1)` átugorja a fejléc sort, a `.Where(s => !string.IsNullOrWhiteSpace(s))` pedig kiszűri az üres sorokat a fájl végén.
- Ellenőrizzem a fájlban, hogy `;` vagy `,` az elválasztó, és hogy tényleg `0, 1, 2, 3, 4` sorrendben jönnek-e az oszlopok.
- Minden szöveges mezőre rárakom a `.Trim()`-et, hogy ne maradjanak felesleges szóközök a széleken.

```csharp
public class CsvDataStore : IDataStore
{
    private readonly Dictionary<int, DataItem> _items = new();
    public CsvDataStore()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "adatok.csv");
        foreach (string[] p in File.ReadLines(path, Encoding.UTF8).Skip(1).Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Split(';')))
            _items[int.Parse(p[0])] = new() { Id = int.Parse(p[0]), Name = p[1].Trim(), Value = p[2].Trim(), Year = int.Parse(p[3]), Category = p[4].Trim() };
    }
```

Ugyanebben az osztályban jönnek az olvasó metódusok (`GetAll`, `GetById`) és az új elem felvétele (`Add`). Az órai demóban egyszer belefutottam abba a hibába, hogy fordítva írtam az `if (!ContainsKey)` feltételt hozzáadásnál, és emiatt egyáltalán nem vett fel semmit. Mivel itt mi magunk generáljuk az új kulcsot a jelenlegi maximum + 1 alapján, az biztosan új lesz.

Arra is érdemes figyelni, hogy mi történik, ha teljesen üres a szótár:
- Üres kollekción a `.Max()` kivételt dobna, ezért kell a `_items.Count == 0 ? 1 : _items.Keys.Max() + 1` ellenőrzés.
- Az `Add` létrehozza a teljes `DataItem` objektumot az új `Id`-val és a `DataItemInput` mezőivel, beteszi a `_items` szótárba, majd vissza is adja.
- A `GetAll` közvetlenül az `_items.Values` értékeit adja vissza.
- A `GetById` a `TryGetValue` metódust használja, mert a sima `_items[id]` `KeyNotFoundException` hibát dobna nem létező kulcsnál.
- Ha egyszer több szálról is írná valaki egyszerre, ugyanez `ConcurrentDictionary`-vel is működik, de helyi fejlesztésnél a sima `Dictionary` bőven elég.

```csharp
    public IEnumerable<DataItem> GetAll() => _items.Values;
    public DataItem? GetById(int id) => _items.TryGetValue(id, out var item) ? item : null;
    public DataItem Add(DataItemInput input)
    {
        int newId = _items.Count == 0 ? 1 : _items.Keys.Max() + 1;
        DataItem item = new() { Id = newId, Name = input.Name, Value = input.Value, Year = input.Year, Category = input.Category };
        _items[newId] = item;
        return item;
    }
```

A tároló osztály végét a módosítás (`Update`) és a törlés (`Delete`) zárja le. Mindkét metódusnál nagyon fontos, hogy ne dobjunk kivételt, ha rossz azonosítót kapunk, csak adjunk vissza `false`-t, amit majd a kontroller lekezel `404`-gyel.

Itt erre a néhány apróságra szoktam figyelni:
- Módosításnál az elején kötelező az `if (!_items.ContainsKey(id)) return false;` sor, mert nélküle a `_items[id] = ...` simán beszúrna egy új elemet olyan ID-val is, ami nem is létezett.
- A frissített objektumba mindig a paraméterként kapott `id` kerül, így az azonosító biztosan nem változik meg.
- A `Delete` azért csak egy sor, mert a `Dictionary.Remove(id)` magától `true`-t ad vissza, ha törölt valamit, és `false`-t, ha nem volt olyan kulcs.
- Ne felejtsem el a blokk végén az osztályt lezáró `}` zárójelet.
- A memóriában végzett módosítások csak akkor maradnak meg a következő kérésig, ha a `Program.cs`-ben Singletonként regisztrálom az osztályt.

```csharp
    public bool Update(int id, DataItemInput input)
    {
        if (!_items.ContainsKey(id)) return false;
        _items[id] = new() { Id = id, Name = input.Name, Value = input.Value, Year = input.Year, Category = input.Category };
        return true;
    }
    public bool Delete(int id) => _items.Remove(id);
}
```

---

## `Program.cs` beállítása és a Singleton regisztráció

A `Program.cs` fájlban kell beregisztrálni az adattárolót a Dependency Injection rendszerbe. Ezt egyszer már elfelejtettem, és akkor `InvalidOperationException` jött indításkor, máskor meg `AddScoped`-ot írtam `AddSingleton` helyett, és akkor minden `POST` után eltűnt az újonnan felvett adat, mert a következő `GET` kérésnél újra beolvasta az eredeti CSV-t!

Tehát a `Program.cs`-nél ezeket mindig leellenőrzöm:
- Kötelezően `builder.Services.AddSingleton<IDataStore, CsvDataStore>();` kerüljön bele, hogy egyetlen közös példány éljen végig a szerver futása alatt.
- A `builder.Services.AddControllers();` és a `app.MapControllers();` sorok nélkül nem jelennek meg a kontroller végpontjai.
- A sablonban benne szokott lenni az `app.UseHttpsRedirection();` sor, de helyi `http://localhost:PORT` tesztelésnél ez sokszor SSL tanúsítványhibát okoz a konzolból vagy WPF-ből, ezért fejlesztés közben kikommentezem vagy kihagyom.
- Az `AddOpenApi()` és `MapOpenApi()` maradhat, mert fejlesztői módban elérhetővé teszi a `/openapi/v1.json` leírást.
- Ha a projekt sablonban külön `Program` osztály és `Main` metódus van, akkor ezek a sorok a `Main` belsejébe kerülnek.

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IDataStore, CsvDataStore>();
var app = builder.Build();
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.UseAuthorization();
app.MapControllers();
app.Run();
```

---

## Controller és a REST végpontok

A kontrollerek a `Controllers` mappába kerülnek, és a `ControllerBase` osztályból öröklődnek. A lenti ábrán összefoglaltam magamnak a négy fő HTTP metódus (`GET`, `POST`, `PUT`, `DELETE`) működését, hogy mit hol adunk át és milyen státuszkódokat illik visszaadni.

Az útvonalaknál van egy fontos dolog, amin régen sokat kerestem a hibát: ha az osztály fölött az alapértelmezett `[Route("api/[controller]")]` marad, akkor minden végpont a kontroller nevével fog kezdődni (pl. `/api/items/...`), így egy `/api/categories` vagy `/api/itemsById/{id}` végpont rossz címre kerülne és `404`-et adna! Ezért ha többféle útvonal előtag van egy kontrollerben, akkor **`[Route("api")]`** kerüljön az osztály tetejére, a metódusokon pedig pontosan megadom a `/api/` utáni részt.

| HTTP metódus | Útvonal (`[Route("api")]` mellett) | Mit csinál | Sikeres kód | Hiba kód |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `items` | Összes elem lekérése | `200 OK` | - |
| `GET` | `itemsById/{id}` | Egy elem lekérése ID alapján | `200 OK` | `404 Not Found` |
| `GET` | `itemsByYear/{year}` | Adott évhez tartozó elemek | `200 OK` | `200 OK` (`[]`) |
| `GET` | `categories` | Egyedi kategóriák A-Z sorrendben | `200 OK` | - |
| `GET` | `itemsByCategory/{category}` | Adott kategóriájú elemek | `200 OK` | `200 OK` (`[]`) |
| `POST` | `items` | Új elem létrehozása (auto ID) | `201 Created` / `200` | `400 Bad Request` |
| `PUT` | `items/{id}` | Meglévő elem frissítése | `200 OK` | `400` / `404` |
| `DELETE` | `items/{id}` | Elem törlése ID alapján | `204 No Content` / `200` | `404 Not Found` |

Az osztály fejlécében az elsődleges konstruktorral (`ItemsController(IDataStore store)`) egy sorban be tudom injektálni az adattárolót. Mellé felveszek egy magyar kultúrájú `StringComparer` mezőt is, mert alapértelmezett rendezésnél a magyar ékezetes szavak (pl. `"építészet"`, `"űrkutatás"`, `"őstörténet"`) rossz helyre csúsznak a lista végére.

Itt csak erre a három dologra figyelek az osztály tetején:
- Az `[ApiController]` attribútum bekapcsolja az automatikus JSON bemenet-kezelést és validációs válaszokat.
- A `[Route("api")]` adja a közös `/api/` előtagot minden alatta lévő végpontnak.
- A `CultureInfo("hu-HU")` alapú `HuComparer` kis- és nagybetű függetlenül, pontos magyar ábécérend szerint hasonlít össze.

```csharp
using System.Globalization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api")]
public class ItemsController(IDataStore store) : ControllerBase
{
    private static readonly StringComparer HuComparer =
        StringComparer.Create(new CultureInfo("hu-HU"), ignoreCase: true);
```

Az első két lekérdező végpont az összes elem visszaadása és az azonosító szerinti keresés. Az `ActionResult<T>` visszatérési típus azért jó, mert ugyanabból a metódusból vissza tudok adni adatot (`Ok(...)`) és hibakódot (`NotFound(...)`) is.

Pár apróság, amire figyeljek ennél a kettőnél:
- A `{id:int}` útvonal-megszorítás megakadályozza, hogy nem numerikus paraméter jusson be a metódusba.
- Ha a `store.GetById(id)` eredménye `null`, akkor `NotFound(...)` (`404`) választ adok vissza egy rövid hibaüzenettel.
- A `GetById` metódusnevet később a `POST` végpontban `nameof(GetById)` formában fel tudom használni a `CreatedAtAction` válasznál.
- Az útvonalneveket (`"items"`, `"itemsById/{id:int}"`) mindig pontosan ahhoz kell igazítani, amit az adott programban használni akarok.
- A `GetAll()` közvetlenül visszaadja az adattároló összes elemét `200 OK` válasszal.

```csharp
    [HttpGet("items")]
    public ActionResult<IEnumerable<DataItem>> GetAll() => Ok(store.GetAll());

    [HttpGet("itemsById/{id:int}")]
    public ActionResult<DataItem> GetById(int id)
    {
        DataItem? item = store.GetById(id);
        return item is null ? NotFound($"Nincs ilyen azonosító: {id}") : Ok(item);
    }
```

A szűrésekhez (évszámra és kategóriára) sima LINQ `.Where(...)` kifejezéseket használok a `store.GetAll()` gyűjteményen. Mindkettőnél listát (`ToList()`) adok vissza `Ok(...)` válasszal, mert így nulla találat esetén is tiszta üres tömb (`[]`) érkezik a klienshez.

Amire itt érdemes figyelni:
- Évszámnál a `{year:int}` biztosítja, hogy egész szám érkezzen az útvonalból.
- Kategóriánál mindenképp `StringComparison.OrdinalIgnoreCase` összehasonlítást használok, hogy a kis- és nagybetű eltérés ne okozzon üres eredményt.
- A magyar ékezetes kategórianeveket az ASP.NET Core magától dekódolja az URL-ből, ha kliens oldalról rendesen URL-kódolva küldjük el.
- Ha valamelyik szűrésnél eleve név szerint rendezve szeretném visszakapni az elemeket, a `.Where(...)` után csak hozzá kell fűzni az `.OrderBy(x => x.Name, HuComparer)` hívást.
- Ha valahol kifejezetten `404` kellene üres találatnál, akkor `if (list.Count == 0) return NotFound();` sorral könnyen módosítható.

```csharp
    [HttpGet("itemsByYear/{year:int}")]
    public ActionResult<IEnumerable<DataItem>> GetByYear(int year) =>
        Ok(store.GetAll().Where(x => x.Year == year).ToList());

    [HttpGet("itemsByCategory/{category}")]
    public ActionResult<IEnumerable<DataItem>> GetByCategory(string category) =>
        Ok(store.GetAll()
            .Where(x => string.Equals(x.Category, category, StringComparison.OrdinalIgnoreCase))
            .ToList());
```

Az egyedi kategóriák lekéréséhez (`GET /api/categories`) egymás után fűzöm a `.Select`, `.Distinct` és `.OrderBy` LINQ metódusokat. Azért jó, hogy a `HuComparer`-t a `Distinct`-nek és az `OrderBy`-nak is átadom, mert így egyrészt nem duplázódnak a kis/nagybetűs eltérések, másrészt magyar ábécérendben lesz a lista.

Még egy szuper dolog ennél a végpontnál:
- Mivel minden híváskor frissen az aktuális `store.GetAll()` adatokból számolja ki a kategóriákat, ha `POST`-tal felveszek egy teljesen új kategóriába tartozó elemet, az azonnal meg fog jelenni a `/api/categories` listában is.
- A visszatérési típus sima szöveglista (`IEnumerable<string>`), nem teljes objektumlista.
- A `.ToList()` biztosítja, hogy a lekérdezés még a válasz összeállításakor lefusson.
- Ezt a végpontot fogja használni a konzolos kategória kiírás és a WPF bal oldali listája is.
- Ha véletlenül lenne üres kategória egy hibás adatban, egy `.Where(c => !string.IsNullOrWhiteSpace(c))` szűréssel ki lehet szedni.

```csharp
    [HttpGet("categories")]
    public ActionResult<IEnumerable<string>> GetCategories()
    {
        var categories = store.GetAll()
            .Select(x => x.Category)
            .Distinct(HuComparer)
            .OrderBy(c => c, HuComparer)
            .ToList();
        return Ok(categories);
    }
```

A `POST` végpont veszi fel az új rekordot a kérés törzséből (`[FromBody] DataItemInput input`). Mentés előtt mindig rakok bele egy gyors ellenőrzést, hogy ne kerülhessenek be üres nevek, üres kategóriák vagy `0` / negatív évszámok.

A `POST` működéséről ezt jegyeztem fel magamnak:
- Hibás bemenetnél `BadRequest(...)` (`400`) választ küldök vissza, így egyértelmű, miért nem mentette el a szerver.
- A `store.Add(input)` intézi az automatikus ID generálást és a tárolást, majd visszaadja a kész `DataItem` objektumot.
- A `CreatedAtAction(nameof(GetById), new { id = created.Id }, created)` `201 Created` kóddal és az új objektummal válaszol (benne a friss azonosítóval).
- A kliens oldali `HttpClient` az `IsSuccessStatusCode` tulajdonságnál a `200`-at és a `201`-et is sikeresnek veszi.
- Ha a `Value` mezőben mértékegységes szöveg érkezik (pl. `"15 000 Ft"`), az változatlan szövegként marad meg, a számításoknál pedig a `NumericValue` kezeli.

```csharp
    [HttpPost("items")]
    public ActionResult<DataItem> Create([FromBody] DataItemInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Category) || input.Year <= 0)
            return BadRequest("Minden kötelező mezőt helyesen meg kell adni.");
        DataItem created = store.Add(input);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
```

Meglévő elem módosításához a `PUT /api/items/{id}` végpont kell. Az azonosító az URL-ből jön, az új mezőértékek pedig a JSON törzsből (`DataItemInput`).

Ennél a végpontnál erre figyelek:
- Ugyanúgy ellenőrzöm a kötelező mezőket `BadRequest`-tel, mint a `POST`-nál.
- A `store.Update(id, input)` `false`-t ad vissza, ha nincs ilyen azonosító, olyankor `NotFound(...)` (`404`) megy vissza.
- Sikeres módosítás után visszaadom a frissített objektumot `Ok(store.GetById(id))` formában, így tesztelésnél rögtön látom, mi mentődött el.
- A `PUT` a teljes rekordot frissíti, szóval küldéskor minden mezőt meg kell adni a JSON törzsben, nem csak azt az egyet, amit átírtam.
- Az eredeti `id` nem változhat meg, azt a tároló rögzíti az útvonal alapján.

```csharp
    [HttpPut("items/{id:int}")]
    public ActionResult<DataItem> Update(int id, [FromBody] DataItemInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Category) || input.Year <= 0)
            return BadRequest("Érvénytelen adatok.");
        if (!store.Update(id, input)) return NotFound($"Nem található azonosító: {id}");
        return Ok(store.GetById(id));
    }
```

A törlés (`DELETE /api/items/{id}`) a legegyszerűbb módosító végpont, mert nem kér JSON törzset, csak az útvonalban lévő azonosítót.

Pár emlékeztető a törléshez:
- Ha `store.Delete(id)` értéke `false`, akkor nem létezett az elem (vagy már törölve lett), tehát `NotFound(...)` (`404`) választ adok.
- Ha sikerült a törlés, a `NoContent()` (`204`) a szabványos válasz, de az `Ok()` (`200`) is működik a klienssel.
- Törlés után egy `GET /api/itemsById/{id}` hívással gyorsan vissza tudom ellenőrizni, hogy tényleg `404`-et ad-e.
- Ez a metódus zárja le az `ItemsController` osztályt az utolsó `}` zárójellel.
- Teszteléskor általában felveszek egy próbaelemet `POST`-tal, aztán azt a friss ID-t törlöm le `DELETE`-tel.

```csharp
    [HttpDelete("items/{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!store.Delete(id)) return NotFound($"Nem található azonosító: {id}");
        return NoContent();
    }
}
```

---

## Végpontok tesztelése `.http` fájllal

Mielőtt a kliensekkel foglalkozom, mindig kipróbálom a végpontokat az API projektben eleve létrehozott `.http` fájlban (Visual Studio-ban közvetlenül ott a **Send request** gomb a kérések fölött, nem is kell külön Postman-t nyitni). Több kérést is bele lehet írni egymás alá, csak `###` sorral kell elválasztani őket.

A `.http` fájlnál ezeket szoktam megnézni teszteléskor:
- A fájl tetején egy `@host = http://localhost:5079` változóba teszem a címet, hogy ne kelljen mindenhova kiírni.
- `PUT` és `POST` kérésnél a `Content-Type: application/json` fejléc és a JSON törzs között kötelező egy **üres sor**, különben nem küldi el a body-t!
- Kipróbálok egy `GET`-et, utána egy `PUT` módosítást egy létező ID-ra, majd egy `POST`-ot új elem felvételére (ellenőrizve, hogy tényleg generálódott-e új ID).
- Ha utána egy `GET /api/categories` vagy `GET /api/itemsById/{id}` hívásnál is látszik a változás, akkor biztosan jól működik a Singleton adattároló.
- Megnézem azt is, hogy nem létező ID-ra tényleg `404`-et ad-e vissza.

```http
@host = http://localhost:5079
PUT {{host}}/api/items/12
Content-Type: application/json

{ "name": "frissített tétel", "value": "50000", "year": 2020, "category": "műszaki" }
###
POST {{host}}/api/items
Content-Type: application/json

{ "name": "új tétel", "value": "15 000 Ft", "year": 2024, "category": "építészet" }
```

---

## Közös `ApiService` osztály (`HttpClient`)

Hogy ne kelljen a konzolban és a WPF-ben is kétszer megírni az összes `HttpClient` kérést, csinálok egy közös `ApiService` osztályt. A `.NET` beépített `System.Net.Http.Json` csomagjával (`ReadFromJsonAsync`, `PostAsJsonAsync`, `PutAsJsonAsync`) nagyon rövid és tiszta marad az egész, nem kell hozzá külső NuGet csomag.

Két dolog van a konstruktorban, amit soha nem szabad kifelejtenem, mert mindkettővel sokat szenvedtem már:
- A `BaseAddress` végén **mindig legyen záró `/` jel** (pl. `"http://localhost:5079/api/"`), a metódusokban pedig ne kezdjem perjellel az útvonalat (`"items"`). Ha lemarad a záró perjel a `BaseAddress`-ről, a `HttpClient` levágja az `/api` részt a kérésből!
- A `JsonSerializerOptions { PropertyNameCaseInsensitive = true }` beállítás **kötelező**, mert az API kisbetűvel küldi a JSON mezőneveket (`"name"`, `"year"`), a C# osztályban viszont nagybetűsek (`Name`, `Year`). Enélkül simán lefut hiba nélkül, csak minden szöveg üres marad és minden szám `0` lesz!
- A `_http` példányt egyszer hozom létre az osztályban, nem minden kérésnél újat.
- A portszám mindig egyezzen meg a `launchSettings.json` `http` portjával.

```csharp
using System.Net.Http.Json;
using System.Text.Json;

public class ApiService
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };
    public ApiService(string baseUrl = "http://localhost:5079/api/") =>
        _http = new HttpClient { BaseAddress = new Uri(baseUrl) };
```

Az első két metódus az összes elem (`GetAllAsync`) és az egy elem ID alapján történő lekérése (`GetByIdAsync`). Szándékosan `_http.GetAsync(...)` hívást használok a rövidebb `GetFromJsonAsync` helyett.

Ennek az oka nagyon egyszerű:
- Ha a felhasználó olyan ID-t ír be, ami nem létezik, a szerver `404`-et ad. A `GetFromJsonAsync` ilyenkor kivételt dobna, míg a `GetAsync` + `IsSuccessStatusCode` ellenőrzéssel tisztán `null`-t adok vissza.
- Listát visszaadó metódusnál hiba vagy `null` esetén üres listát (`[]`) adok vissza, így a kliensben nem dob `NullReferenceException`-t a `foreach` vagy a LINQ.
- Minden `ReadFromJsonAsync` hívásba át kell adni a `JsonOpts` beállítást a kis- és nagybetű kezeléshez.
- Mindkét metódus `async Task<...>` típusú, így `await`-tel hívható a konzolból és a WPF ablakból is.
- Ezeket közvetlenül az `ApiService` konstruktora alá írom be.

```csharp
    public async Task<List<DataItem>> GetAllAsync()
    {
        var res = await _http.GetAsync("items");
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<List<DataItem>>(JsonOpts) ?? [] : [];
    }
    public async Task<DataItem?> GetByIdAsync(int id)
    {
        var res = await _http.GetAsync($"itemsById/{id}");
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<DataItem>(JsonOpts) : null;
    }
```

Ugyanezzel a mintával jön az évszámra szűrés (`GetByYearAsync`) és a kategórialista lekérése (`GetCategoriesAsync`). Itt is igaz, hogy nem sikeres válasznál üres listával térnek vissza.

Amire itt figyelek:
- Az `"itemsByYear/{year}"` és a `"categories"` pontosan úgy legyen írva, mint a kontrollerben.
- A `GetCategoriesAsync` visszatérési típusa `List<string>`, mert csak szövegek jönnek vissza a szerverről.
- A szerver már eleve magyar ábécérendben adja vissza a kategóriákat, de ha kell, kliens oldalon is rendezhetők.
- Ha egyáltalán nem fut az API szerver, a `GetAsync` `HttpRequestException`-t dob, ezt majd a konzolban és a WPF-ben `try/catch`-csel fogom meg.
- Bármilyen más paraméteres `GET` végpont ugyanígy 4 sorból hozzáadható ehhez az osztályhoz.

```csharp
    public async Task<List<DataItem>> GetByYearAsync(int year)
    {
        var res = await _http.GetAsync($"itemsByYear/{year}");
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<List<DataItem>>(JsonOpts) ?? [] : [];
    }
    public async Task<List<string>> GetCategoriesAsync()
    {
        var res = await _http.GetAsync("categories");
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<List<string>>(JsonOpts) ?? [] : [];
    }
```

Következő két metódus a kategória alapú szűrés (`GetByCategoryAsync`) és az új elem felvétele (`CreateAsync`). A kategória szűrésnél van egy trükk, amit mindig bele kell írnom: a `Uri.EscapeDataString(category)`.

Miért kell ez és hogyan működik mellette a `POST` hívás:
- A magyar kategórianevekben gyakoriak az ékezetes betűk és a szóközök (pl. `"építészet"`, `"űrkutatás"`, `"őstörténet"`). Az `Uri.EscapeDataString` szabályosan elkódolja ezeket az URL-be, így nem akad el a kérés.
- A `PostAsJsonAsync("items", input)` automatikusan JSON-ná szerializálja a `DataItemInput` objektumot és beállítja az `application/json` fejlécet.
- Sikeres válasz után kiolvasom a válaszból a teljes `DataItem` objektumot, amiben már benne van a szerver által generált új `Id` is.
- Ha a szerver `400 Bad Request`-et adott vissza (hibás adatok miatt), akkor `null`-lal tér vissza a metódus.
- A `CreateAsync` így kényelmesen használható WPF-ből is, mert rögtön ki tudom írni az új azonosítót `MessageBox`-ban.

```csharp
    public async Task<List<DataItem>> GetByCategoryAsync(string category)
    {
        var res = await _http.GetAsync($"itemsByCategory/{Uri.EscapeDataString(category)}");
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<List<DataItem>>(JsonOpts) ?? [] : [];
    }
    public async Task<DataItem?> CreateAsync(DataItemInput input)
    {
        var res = await _http.PostAsJsonAsync("items", input);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<DataItem>(JsonOpts) : null;
    }
```

Az `ApiService` utolsó két metódusa a frissítés (`PUT`) és a törlés (`DELETE`). Mindkettő rövid, kifejezés-törzsű metódusként elfér két-két sorban, és egyszerű `bool` értékkel jelzi a sikert.

Pár apróság a végére:
- A `PutAsJsonAsync($"items/{id}", input)` az útvonalban küldi az `id`-t, a törzsben pedig JSON-ként az új adatokat.
- A `DeleteAsync($"items/{id}")` csak a megadott azonosítóra küld `DELETE` kérést.
- Az `.IsSuccessStatusCode` `200`-ra és `204`-re is `true`-t ad, `400`-ra és `404`-re pedig `false`-t.
- Az utolsó `}` bezárja az `ApiService` osztályt.
- Ezzel a teljes kliens kommunikáció kész, a konzol és a WPF is csak ezt fogja hívogatni.

```csharp
    public async Task<bool> UpdateAsync(int id, DataItemInput input) =>
        (await _http.PutAsJsonAsync($"items/{id}", input)).IsSuccessStatusCode;

    public async Task<bool> DeleteAsync(int id) =>
        (await _http.DeleteAsync($"items/{id}")).IsSuccessStatusCode;
}
```

---

## Konzolos kliens és gyakori lekérdezések

A konzol projektben (ha hagyományos `Main` metódust használok) ne felejtsem el `static async Task Main(string[] args)` alakra átírni a fejlécet, hogy működjön az `await`. A legkülső szinten célszerű egy `try { ... } catch (HttpRequestException ex)` blokkba tenni a hívásokat, hogy ha véletlenül nem fut az API szerver, érthető hibaüzenetet kapjak.

Az első gyakori lekérdezés a legnagyobb érték és a hozzá tartozó elemek kiírása. Itt két hibába szoktam belefutni, amikre külön figyelek:
- Nem szabad szövegként összehasonlítani a `Value` mezőt, hanem a modellben lévő `NumericValue` tulajdonságot használom.
- Nem `.MaxBy(...)`-t használok, mert az csak egyetlen elemet ad vissza, akkor is, ha több elemnek ugyanaz a legnagyobb értéke! Előbb megkeresem a `maxVal` számot `.Max(...)`-szal, utána `.Where(...)`-rel kiírom az összes hozzá tartozó elemet.
- A `Console.OutputEncoding` és `Console.InputEncoding` legyen `Encoding.UTF8`, különben az ékezetes beírások és kiírások elromlanak.
- Az `if (all.Any())` azért kell, hogy üres lista esetén ne dobjon kivételt a `.Max()`.
- Az adatokat az `await api.GetAllAsync()` hívással kérem le az API-tól.

```csharp
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
ApiService api = new("http://localhost:5079/api/");
List<DataItem> all = await api.GetAllAsync();
if (all.Any())
{
    int maxVal = all.Max(x => x.NumericValue);
    Console.WriteLine($"Legnagyobb érték: {maxVal}");
    foreach (var x in all.Where(x => x.NumericValue == maxVal)) Console.WriteLine($" - {x.Name} ({x.Value})");
}
```

A következő gyakori rész egy azonosító bekérése és az adott rekord összes adatának kiírása. Itt mindig a dedikált `api.GetByIdAsync(id)` végpontot hívom meg, nem a korábban lekért teljes listában keresgélek.

Amire itt érdemes odafigyelni:
- Felhasználói bekérésnél mindig `int.TryParse` kell, hogy betű vagy üres Enter esetén se szálljon el a program.
- Ha `found is null`, kiírom, hogy nincs ilyen azonosítójú elem (`404`-nél ide fut be).
- Ha megvan az elem, minden tulajdonságát kiírom áttekinthetően (`Id`, `Name`, `Value`, `Year`, `Category`).
- A `\n` az elején szépen elválasztja egymástól a konzolon a különböző lekérdezéseket.
- Ezzel a `PUT` módosítás után is kényelmesen vissza lehet nézni, hogy frissültek-e az adatok.

```csharp
Console.Write("\nAdj meg egy ID-t: ");
if (int.TryParse(Console.ReadLine(), out int id))
{
    DataItem? found = await api.GetByIdAsync(id);
    if (found is null) Console.WriteLine("Nem található ilyen azonosítójú elem.");
    else Console.WriteLine($"ID: {found.Id} | Név: {found.Name} | Érték: {found.Value} | Év: {found.Year} | Kategória: {found.Category}");
}
else Console.WriteLine("Hibás számformátum.");
```

Évszám bekérésénél és szűrésénél szinte ugyanez a szerkezet, csak itt a `GetByYearAsync(year)` metódust hívom, ami listát ad vissza.

Pár apróság ennél a blokknál:
- Itt is `int.TryParse` védi a bekérést a hibás számformátumtól.
- Ha `byYear.Count == 0`, kiírok egy rövid üzenetet, hogy abban az évben nem volt találat, így nem marad üresen a konzol.
- Találatok esetén `foreach`-csel listázom ki az elemek nevét és kategóriáját.
- Ha év helyett szöveges mezőre (pl. kategóriára vagy névre) kell szűrni, egyszerűen `Console.ReadLine()` szöveget adok át `TryParse` nélkül a megfelelő `ApiService` metódusnak.
- Így az összes szűrő végpont kipróbálható konzolból is.

```csharp
Console.Write("\nAdj meg egy évet: ");
if (int.TryParse(Console.ReadLine(), out int year))
{
    List<DataItem> byYear = await api.GetByYearAsync(year);
    if (byYear.Count == 0) Console.WriteLine("Ebben az évben nem volt találat.");
    else foreach (var x in byYear) Console.WriteLine($" - {x.Name} ({x.Category})");
}
else Console.WriteLine("Hibás évszám.");
```

A kategóriák egymástól vesszővel elválasztott kiírásához és a kategóriánkénti darabszámhoz is a saját API végpontokat használom. A `string.Join(", ", categories)` azért sokkal jobb, mint egy `foreach` ciklus, mert az utolsó kategória után nem tesz felesleges vesszőt.

A darabszámhoz két módszer is működik:
- Ha végigfutok a `categories` listán és mindegyikre meghívom az `api.GetByCategoryAsync(cat)` végpontot, akkor közvetlenül a kategória végpontot használva kapom meg a `.Count` értéket.
- Ha nagyon sok kategória van és gyorsítani kell, a korábban lekért teljes listán az `all.GroupBy(x => x.Category)` is ugyanezt az eredményt adja egyetlen kéréssel.
- Mivel a `GetCategoriesAsync()` már magyar ábécérendben adja vissza a neveket, a statisztika is rendezve jelenik meg.
- Ha a konzolablak rögtön bezáródna futás végén, betehetek a végére egy `Console.ReadKey();` sort.
- Az `ApiService` miatt minden kategória neve URL-kódolva megy ki, így az ékezetes kategóriáknál sem akad el.

```csharp
List<string> categories = await api.GetCategoriesAsync();
Console.WriteLine($"\nKategóriák: {string.Join(", ", categories)}");
Console.WriteLine("\nElemek száma kategóriánként:");
foreach (string cat in categories)
{
    List<DataItem> inCat = await api.GetByCategoryAsync(cat);
    Console.WriteLine($" - {cat}: {inCat.Count} db");
}
```

---

## WPF grafikus felület és eseménykezelők

A WPF projektben is érdemes felvenni a `Shared` projekt hivatkozást (vagy bemásolni a modellt és az `ApiService`-t). Nekem egy háromfülű `TabControl` vált be legjobban, mert külön fülön van a böngészés, a módosítás és az új elem felvétele, így nem zsúfolt az ablak és átláthatóbbak a nevek is. A lenti vázlaton látszik a három fül felépítése és az események sorrendje.

A WPF-nél van négy dolog, amit mindig észben tartok, mert különben lefagy az ablak vagy furcsán jelennek meg az adatok:

| Vezérlő / Esemény | Tulajdonság | Mire használom | Mire figyeljek |
| :--- | :--- | :--- | :--- |
| `Window` | `Loaded="Window_Loaded"` | Kezdő kategóriák betöltése induláskor | Konstruktorban sose hívjak `.Result`-ot vagy `.Wait()`-et, mert lefagy a UI! |
| `ListBox` | `DisplayMemberPath="Name"` | Csak a név jelenjen meg az objektumból | Enélkül a teljes típusnév jelenik meg (`Namespace.DataItem`) |
| `ListBox` | `SelectionChanged` | Reagálás a kijelölés változására | Lista frissítésnél `SelectedItem == null` is jöhet, mindig ellenőrizzem! |
| `Button` | `Click="..._Click"` (`async void`) | Aszinkron API hívás gombra | Mindig `try/catch` + `MessageBox.Show`, hogy ne omoljon össze az ablak |

A `MainWindow.xaml` gyökér `<Window>` elemére felteszem a `Loaded="Window_Loaded"` eseményt, belé pedig egy `<TabControl Margin="10">` vezérlőt. Az első `<TabItem Header="Böngészés">` fülbe egy három egyenlő oszlopos `Grid` kerül:

- Bal oszlop (`Grid.Column="0"`): a `CategoryListBox` mutatja a kategóriákat, kiválasztásnál betölti a középső listát.
- Középső oszlop (`Grid.Column="1"`): az `ItemListBox` teljes `DataItem` objektumokat kap meg, de a `DisplayMemberPath="Name"` miatt csak a neveket írja ki.
- Jobb oszlop (`Grid.Column="2"`): egy `StackPanel` öt `TextBlock` eleme jeleníti meg a kiválasztott elem összes adatát.

```xml
<TabItem Header="Böngészés">
  <Grid Margin="10">
    <Grid.ColumnDefinitions><ColumnDefinition/><ColumnDefinition/><ColumnDefinition/></Grid.ColumnDefinitions>
    <ListBox x:Name="CategoryListBox" Grid.Column="0" Margin="5" SelectionChanged="CategoryListBox_SelectionChanged"/>
    <ListBox x:Name="ItemListBox" Grid.Column="1" Margin="5" DisplayMemberPath="Name" SelectionChanged="ItemListBox_SelectionChanged"/>
    <StackPanel Grid.Column="2" Margin="10">
      <TextBlock x:Name="DetailIdText"/><TextBlock x:Name="DetailNameText"/><TextBlock x:Name="DetailValueText"/>
      <TextBlock x:Name="DetailYearText"/><TextBlock x:Name="DetailCategoryText"/>
    </StackPanel></Grid>
</TabItem>
```

A második `<TabItem Header="Módosítás">` fül felső sorában van az ID kereső `TextBox` és a betöltés gomb egymás mellett (`Orientation="Horizontal"`). Alatta sorakozik a négy szerkeszthető `TextBox` a rekord mezőihez, legalul pedig a mentés gomb.

A XAML mezőknél ezekre szoktam figyelni:
- Következetesen `Edit...` előtaggal nevezem el ennek a fülnek a mezőit, és `New...` előtaggal a következő fül mezőit, így C#-ban nem keverem össze őket.
- A lenti rövid vázlatban a hely miatt nincs minden `TextBox` fölött külön felirat, de az ablakban érdemes mindegyik fölé tenni egy `<TextBlock Text="Név:"/>` (stb.) címkét, hogy látszódjon, melyik mező micsoda.
- A `MaxWidth="420"` azért hasznos a `StackPanel`-en, hogy nagyított ablaknál se nyúljanak szét a beviteli mezők.
- Ha a grafikus felületen törölni is kellene, a mentés gomb mellé egy új gomb felvehető a `DeleteAsync` hívásához.
- A `Margin` értékekkel egyszerűen adható egy kis térköz a mezők közé.

```xml
<TabItem Header="Módosítás">
  <StackPanel Margin="15" MaxWidth="420">
    <StackPanel Orientation="Horizontal" Margin="0,0,0,10">
      <TextBox x:Name="SearchIdTextBox" Width="160" Margin="0,0,8,0"/>
      <Button Content="Betöltés ID alapján" Click="LoadById_Click" Padding="10,4"/>
    </StackPanel>
    <TextBox x:Name="EditNameBox" Margin="0,3"/><TextBox x:Name="EditValueBox" Margin="0,3"/>
    <TextBox x:Name="EditYearBox" Margin="0,3"/><TextBox x:Name="EditCategoryBox" Margin="0,3,0,10"/>
    <Button Content="Módosítás mentése" Click="SaveEdit_Click" Padding="10,6"/>
  </StackPanel></TabItem>
```

A harmadik `<TabItem Header="Új adat">` fül nagyon hasonlít a módosító fülhöz, csak itt **egyáltalán nincs ID beviteli mező**, mert az új elem azonosítóját a szerver generálja. A négy mező kitöltése után a gomb a `CreateNew_Click` eseményt hívja meg.

Néhány apróság ehhez a fülhöz:
- Minden beviteli mező fölött ott van a saját `TextBlock` felirata, hogy egyértelmű legyen a kitöltés.
- A kategóriához a sima `TextBox` azért kényelmes, mert teljesen új kategórianevet is be lehet írni. Ha meglévőből is szeretnék választani, `ComboBox`-ot is használhatok `IsEditable="True"` beállítással.
- Sikeres mentés után a C# kódban ki fogom üríteni mind a négy `TextBox`-ot, hogy rögtön jöhessen a következő adat.
- A `Margin` és `MaxWidth` beállítás ugyanaz, mint a 2. fülön, így egységes marad a felület.
- Ez a blokk zárja a `TabControl` harmadik fülét, utána jön a `</TabControl>` és a `</Window>`.

```xml
<TabItem Header="Új adat">
  <StackPanel Margin="15" MaxWidth="420">
    <TextBlock Text="Név:"/><TextBox x:Name="NewNameBox" Margin="0,2,0,6"/>
    <TextBlock Text="Érték:"/><TextBox x:Name="NewValueBox" Margin="0,2,0,6"/>
    <TextBlock Text="Év:"/><TextBox x:Name="NewYearBox" Margin="0,2,0,6"/>
    <TextBlock Text="Kategória:"/><TextBox x:Name="NewCategoryBox" Margin="0,2,0,12"/>
    <Button Content="Új elem felvétele" Click="CreateNew_Click" Padding="10,6"/>
  </StackPanel>
</TabItem>
```

A `MainWindow.xaml.cs` fájl elejére kellenek a `using System.Globalization;`, `using System.Windows;` és `using System.Windows.Controls;` névterek (és a közös modellek névtere). Az osztályban felveszem az `_api` példányt, a magyar rendező `Hu` összehasonlítót, valamint egy `int? _editingId` változót, amiben megjegyzem, melyik ID-t töltöttem be utoljára szerkesztésre.

Miért tettem külön `LoadCategoriesAsync()` metódusba a kategóriák betöltését:
- Induláskor a `Window_Loaded` esemény hívja meg aszinkron módon, így a `MainWindow()` konstruktorban maradhat csak az `InitializeComponent();`.
- Ugyanezt a metódust később meghívom új adat felvétele vagy módosítás után is, így ha létrejött egy új kategória, azonnal megjelenik a böngésző fülön!
- Ha az API szerver épp nem fut, a `try/catch` miatt nem száll el az ablak, hanem kiírja a hibaüzenetet egy `MessageBox`-ban.
- A `_editingId` mező megvéd attól, hogy betöltés után a keresőmezőt átírva véletlenül rossz ID-t módosítsak mentéskor.
- A portszám itt is a `launchSettings.json` `http` portja legyen.

```csharp
private readonly ApiService _api = new("http://localhost:5079/api/");
private static readonly StringComparer Hu = StringComparer.Create(new CultureInfo("hu-HU"), true);
private int? _editingId;

private async void Window_Loaded(object sender, RoutedEventArgs e) => await LoadCategoriesAsync();
private async Task LoadCategoriesAsync()
{
    try { CategoryListBox.ItemsSource = await _api.GetCategoriesAsync(); }
    catch (Exception ex) { MessageBox.Show($"API hiba: {ex.Message}"); }
}
```

A böngésző fül első eseménykezelője a `CategoryListBox_SelectionChanged`. Amikor rákattintok egy kategóriára, lekéri az API-tól az oda tartozó elemeket, magyar ábécérendbe rendezi őket a nevük alapján, és betölti a középső `ListBox`-ba.

Erre a pár dologra figyelek ennél az eseménynél:
- Az első sor (`if (CategoryListBox.SelectedItem is not string category) return;`) nagyon fontos, mert ha újratöltöm a kategórialistát, az esemény `null` kiválasztással is lefut.
- Az `.OrderBy(x => x.Name, Hu).ToList()` gondoskodik a magyar ábécérendről az ékezetes neveknél is.
- A középső listába a teljes `DataItem` objektumok kerülnek, csak a `DisplayMemberPath="Name"` miatt jelennek meg a nevek.
- Kategória váltásakor kiürítem a jobb oldali `TextBlock`-okat, hogy ne maradjanak kint az előző kategória elemének adatai.
- A hálózati hívást `try/catch` védi.

```csharp
private async void CategoryListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
{
    if (CategoryListBox.SelectedItem is not string category) return;
    try
    {
        ItemListBox.ItemsSource = (await _api.GetByCategoryAsync(category)).OrderBy(x => x.Name, Hu).ToList();
        DetailIdText.Text = DetailNameText.Text = DetailValueText.Text = DetailYearText.Text = DetailCategoryText.Text = "";
    }
    catch (Exception ex) { MessageBox.Show($"Lekérési hiba: {ex.Message}"); }
}
```

A böngésző fül másik eseménykezelője az `ItemListBox_SelectionChanged`. Mivel a középső lista elemei maguk a `DataItem` objektumok, kattintáskor rögtön elérem a kiválasztott elem összes mezőjét és ki tudom írni őket a jobb oldali `TextBlock`-okba.

Itt csak pár dologra kell figyelni:
- Az `if (ItemListBox.SelectedItem is not DataItem item) return;` megvéd a `null` kijelöléstől, amikor kategóriát váltok és kiürül a középső lista.
- Mind az öt tulajdonságot (`Id`, `Name`, `Value`, `Year`, `Category`) kiírom előtte rövid címkével.
- Mivel itt nincs API hívás, ez a metódus sima `void` (nem `async`).
- Ha a 2. fülön módosítottam egy rekordot, a kategória újbóli kiválasztásakor már a frissített adatok jelennek meg itt is.
- Ha biztosra akarok menni, akár `_api.GetByIdAsync(item.Id)` hívással is frissíthető, de a kategória váltásnál már friss listát kértünk le.

```csharp
private void ItemListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
{
    if (ItemListBox.SelectedItem is not DataItem item) return;
    DetailIdText.Text = $"ID: {item.Id}";
    DetailNameText.Text = $"Név: {item.Name}";
    DetailValueText.Text = $"Érték: {item.Value}";
    DetailYearText.Text = $"Év: {item.Year}";
    DetailCategoryText.Text = $"Kategória: {item.Category}";
}
```

A módosítás fülön a `LoadById_Click` gomb olvassa ki a beírt ID-t, lekéri az elemet az API-tól, és kitölti vele a négy szerkeszthető szövegdobozt.

Amire itt figyelek:
- Először `int.TryParse`-szal ellenőrzöm, hogy számot írtam-e be a keresőbe.
- Ha a `_api.GetByIdAsync(id)` `null`-t ad vissza (nincs ilyen ID), akkor `_editingId = null`-ra állítom vissza a tárolt azonosítót és jelzem `MessageBox`-ban.
- Sikeres betöltésnél elmentem a `_editingId = item.Id;` értéket, mert mentéskor ezt fogom használni.
- A `Year` szám típusú, ezért `.ToString()` kell, amikor beteszem a `TextBox.Text` tulajdonságba.
- Ha a szerver épp nem érhető el, itt is érdemes köré tenni egy `try/catch`-et.

```csharp
private async void LoadById_Click(object sender, RoutedEventArgs e)
{
    if (!int.TryParse(SearchIdTextBox.Text, out int id)) { MessageBox.Show("Érvényes szám ID kell!"); return; }
    DataItem? item = await _api.GetByIdAsync(id);
    if (item is null) { _editingId = null; MessageBox.Show("Nem található ilyen ID!"); return; }
    _editingId = item.Id;
    EditNameBox.Text = item.Name; EditValueBox.Text = item.Value;
    EditYearBox.Text = item.Year.ToString(); EditCategoryBox.Text = item.Category;
}
```

A módosítás mentése (`SaveEdit_Click`) küldi ki a `PUT` kérést a korábban betöltött `_editingId` azonosítóra. Mielőtt bármit küldenék a szervernek, leellenőrzöm a mezőket.

A mentés lépései nálam így néznek ki:
- Ha `_editingId is null`, szólok `MessageBox`-ban, hogy előbb be kell tölteni egy rekordot ID alapján.
- Megnézem, hogy az évszám tényleg szám-e (`int.TryParse`) és a név nincs-e üresen hagyva.
- Összerakom a `DataItemInput` objektumot a négy mező `.Text.Trim()` értékéből.
- Meghívom az `await _api.UpdateAsync(_editingId.Value, dto)` metódust, és az eredménytől függően jelzem a sikert vagy a hibát.
- Ha sikerült a mentés, újratöltöm a kategórialistát (`LoadCategoriesAsync()`), hátha a kategória neve is megváltozott.

```csharp
private async void SaveEdit_Click(object sender, RoutedEventArgs e)
{
    if (_editingId is null) { MessageBox.Show("Előbb tölts be egy rekordot!"); return; }
    if (!int.TryParse(EditYearBox.Text, out int year) || string.IsNullOrWhiteSpace(EditNameBox.Text))
        { MessageBox.Show("Hibás vagy hiányzó adatok!"); return; }
    DataItemInput dto = new() { Name = EditNameBox.Text.Trim(), Value = EditValueBox.Text.Trim(), Year = year, Category = EditCategoryBox.Text.Trim() };
    bool ok = await _api.UpdateAsync(_editingId.Value, dto);
    MessageBox.Show(ok ? "Sikeres módosítás!" : "Sikertelen módosítás!");
    if (ok) await LoadCategoriesAsync();
}
```

Végül a 3. fülön az új rekord felvétele (`CreateNew_Click`) küldi el a `POST` kérést azonosító nélkül. Ezzel közvetlenül a grafikus ablakból is hozzá lehet adni új tételeket vagy akár új kategóriát.

Mire figyelek az új felvételnél:
- Ellenőrzöm az évszám számformátumát és hogy a szöveges mezők ki legyenek töltve.
- A `DataItemInput` csak a négy felhasználói mezőt tartalmazza, ID-t nem küldök.
- Ha a `_api.CreateAsync(dto)` nem `null`, akkor kiírom a szerver által generált `created.Id` értéket `MessageBox`-ban.
- Mentés után kiürítem mind a négy `TextBox`-ot (`.Clear()`), hogy rögtön lehessen újat felvinni.
- A legvégén meghívom az `await LoadCategoriesAsync();` metódust, hogy egy esetleges új kategória rögtön látszódjon a Böngészés fülön is.

```csharp
private async void CreateNew_Click(object sender, RoutedEventArgs e)
{
    if (!int.TryParse(NewYearBox.Text, out int year) || string.IsNullOrWhiteSpace(NewNameBox.Text) || string.IsNullOrWhiteSpace(NewCategoryBox.Text))
        { MessageBox.Show("Minden mezőt tölts ki helyesen!"); return; }
    DataItemInput dto = new() { Name = NewNameBox.Text.Trim(), Value = NewValueBox.Text.Trim(), Year = year, Category = NewCategoryBox.Text.Trim() };
    DataItem? created = await _api.CreateAsync(dto);
    if (created is null) { MessageBox.Show("Hiba történt mentés közben."); return; }
    MessageBox.Show($"Sikeres felvétel! Generált ID: {created.Id}");
    NewNameBox.Clear(); NewValueBox.Clear(); NewYearBox.Clear(); NewCategoryBox.Clear(); await LoadCategoriesAsync();
}
```

---

## Gyakori hibák, amikbe bele szoktam futni

Ide gyűjtöttem egy helyre azokat a hibákat, amikkel fejlesztés közben a legtöbbször találkoztam, és hogy mi volt a gyors javításuk:

| Mi történik / Hibaüzenet | Mi szokott lenni az oka | Hogyan javítom |
| :--- | :--- | :--- |
| `FileNotFoundException` API induláskor | A CSV fájl nem másolódott a `bin` mappába | CSV Properties -> **Copy to Output Directory = Copy if newer** |
| `POST`/`PUT` után eltűnik az új adat | Nem Singletonként lett regisztrálva az adattároló | `Program.cs`-ben: `AddSingleton<IDataStore, CsvDataStore>()` |
| `/api/categories` végpont `404`-et ad | `[Route("api/[controller]")]` maradt az osztályon | Átírás `[Route("api")]`-ra és pontos relatív útvonalak |
| Kliensben minden szöveg `""` és szám `0` | Kis/nagybetű eltérés JSON olvasáskor | `new JsonSerializerOptions { PropertyNameCaseInsensitive = true }` |
| Ékezetes kategória lekérése üres / `404` | Lemaradt az URL-kódolás a kliensben | `Uri.EscapeDataString(category)` használata az URL-ben |
| `HttpRequestException`: Connection refused | Nem fut az API szerver vagy más a port | Előbb induljon az API, port egyeztetése a `launchSettings.json`-nal |
| SSL tanúsítványhiba `HttpClient`-nél | HTTPS átirányítás aktív helyi HTTP-nél | `app.UseHttpsRedirection();` kikommentelése fejlesztéskor |
| Hibás maximum (`"50000"` > `"1000000"`) | Szövegként hasonlítottam össze az értékeket | A számjegyeket kiszedő `NumericValue` tulajdonság használata |
| WPF ablak lefagy induláskor vagy kattintásra | `.Result` vagy `.Wait()` került a UI szálra | Minden eseménykezelő legyen `async void` és `await` |
| `ListBox`-ban `Projekt.DataItem` látszik | Nincs megadva, melyik mezőt mutassa | `DisplayMemberPath="Name"` attribútum a `ListBox`-ra |

Ha minden elkészült, a végén még egyszer átnézem, hogy az API hiba nélkül indul-e, megvannak-e a magyar ékezetek, működik-e minden `GET`, `POST`, `PUT`, `DELETE` végpont a `.http` fájlból, a konzol az API végpontokon keresztül számol-e, és a WPF három fülén frissülnek-e a listák módosítás és új adat felvétele után is.
