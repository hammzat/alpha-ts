# Reverse engineering notes — EFT Alpha 0.1.0.1191

Everything here was derived in-session from the files listed. Each claim says
how it is known. `<game>` = the client folder
(`E:/Games/INSTALL/EscapeFromTarkovAlphav0.1.0.1191`).

## Target

| Fact | Value | Source |
| --- | --- | --- |
| Client version | `0.1.0.1191` | `<game>/version.json` |
| Engine | Unity, **Mono** (managed, not IL2CPP) | `<game>/Escape from Tarkov Alpha_Data/Mono/`, `Managed/Assembly-CSharp.dll` |
| Main assembly | `Assembly-CSharp.dll`, 3 211 776 bytes, md5 `706746f4866eae7527c7cd9d2970d0c9` | `md5sum` |
| Launcher | `eft_launcher.exe`, .NET, **not obfuscated** | `ilspycmd` output in `refs/launcher/` |
| Backend config | `<game>/client.config.json` → `BackendUrl` | read in decompiler: `EFT/MainApplication.cs:1772` |

The identical `Assembly-CSharp — копия.dll` is just a backup (same md5). The
copy under `Escape From Tarkov AntiWaterMark/` is a *different* build
(md5 `e3aa2d36e95031955675ccb9b0d91a67`) — an optional watermark-removal patch,
not installed.

## Obfuscation (client only)

`Assembly-CSharp.dll` is obfuscated: types and members are renamed
(`_E914`, `m__E000`), control flow is flattened into `while(true)/switch` with
arithmetic-garbled case labels, and **string literals are encrypted**.

- Decryption entry point: `_E914._E000(int)` — read in decompiler at
  `refs/decompiled/-.cs:87715`.
- The decryptor is *generated at runtime* with `Reflection.Emit`
  (`TypeBuilder`/`MethodBuilder.DefineMethod`, same region), reading an
  encrypted blob and splitting it on a separator.
- Consequence: endpoint paths and taxonomy IDs are **not** recoverable with
  `grep`. Confirmed: zero matches for `"/client/..."` and zero matches for
  `"[0-9a-f]{24}"` across all 1146 decompiled `.cs` files, and the same scan
  over the raw DLL bytes in UTF-16LE and ASCII.
- Two literals did survive unencrypted and are useful:
  `"http://{0}/push/notifier/get/{1}"` and `"https://dev-eft.absc.local"`.

Not attempted: running the decryptor to dump the string table. It was not
needed — the endpoint list came from EmuTarkov plus the client's own request
log, and the taxonomy answer came from the error messages below.

## The taxonomy version — solved

The client logs `Wrong current taxonomy version:<A> instead:<B>`. Comparing the
six runs in `<game>/Logs/` shows which number is which:

| Log file | Message | `No C# type` errors |
| --- | --- | --- |
| `09.23 19-31-13` | — (8 × HTTP 404) | 0 |
| `09.23 19-38-56` | `115 instead:341` | **72** |
| `09.23 19-57-32` | `115 instead:105` | 0 |
| `09.23 20-07-37` | `115 instead:105` | 0 |
| `09.23 20-11-30` | `115 instead:105` | 0 |
| `09.24 18-27-44` | `115 instead:105` | 0 |

`341` is SPT/0.12-era data and `105` is what EmuTarkov's login hardcodes, so
**`A` = the version the client carries (115)** and `B` = whatever the server
sent. Therefore:

- The client wants **taxonomy 115**. EmuTarkov sent 105 because it targeted
  build 0.1.0.1002 — hence that error on every single run.
  → `alpha-ts` sends `115` (`config.json: taxonomy`).
- The 72 `No C# type for taxonomy item with id ...` errors belong **only** to
  the run against modern data. Those node IDs
  (`590c745b86f7743cc433c5f2` = cigarettes-type barter node,
  `5a2c3a9486f774688b05e574` = night-vision node) are later additions the alpha
  client has no C# class for. Verified absent from EmuTarkov's dataset:
  neither ID appears anywhere under `emut/`, and `items.json` has **no dangling
  `_parent` references at all** (535 entries: 444 `Item`, 91 `Node`).

So the 2019 EmuTarkov dataset is era-appropriate for this client; there is no
item-filtering work to do.

## Launcher: why logging in always failed

`eft_launcher.exe` has its backend **compiled in** and never reads
`client.config.json`:

- `EFT_Launcher.Backend.baseUrl = "http://dev-prod-01.escapefromtarkov.com"`
  (`refs/launcher/EFT_Launcher/Backend.cs`)
- endpoints: `baseUrl + "/launcher/login"`, `baseUrl + "/client/game/keepalive"`

That host died years ago, which is exactly what `<game>/log.txt` records
(`Login error: ... InnerException`). The launcher can only be used if that
hostname is redirected to `127.0.0.1` in the hosts file.

## Starting the client without the launcher

From `EFT_Launcher.ViewModel` `PlayCommand` (`ViewModel.cs:371`):

```
"Escape from Tarkov Alpha.exe" -bC5vLmcuaS5u=<LoginAppData> -token=<SessionId>
```

- `bC5vLmcuaS5u` is base64 for `l.o.g.i.n` (decoded in-session).
- `LoginAppData` = base64 of the JSON `{"email":…,"password":…,"toggle":…}`
  (`Backend.CreateLoginAppData`, `DataContract` members `email`, `password`,
  `toggle` — alphabetical order under `DataContractJsonSerializer`).
- `SessionId` is the **raw `Set-Cookie` header value** from the login response;
  the launcher later sends it back verbatim as a `Cookie` header
  (`ViewModel.cs:500-517`).

`tools/launch-client.js` reproduces this exactly.

## Wire format

- Request and response bodies are **zlib-deflated** JSON; responses carry
  `Content-Encoding: deflate` and a `Set-Cookie`.
  (Observed in EmuTarkov's `server.js` and confirmed by this server's own
  traffic with the client.)
- The launcher decompresses with `ComponentAce.Compression.Libs.zlib`
  (`SimpleZlib.Decompress`) — plain zlib, so `zlib.inflateSync` matches.
- Envelope: `{"err":0,"errmsg":null,"data":…}`, some endpoints adding `"crc"`.

## Trader data mapping

Trader IDs in this dataset are literal names, not ObjectIds: `ItemTrader`,
`ItemTrader_2` … `ItemTrader_6` (`data/traderList.json`), matching the
`assort/` and `prices/` filenames.

EmuTarkov sliced the ID out of the URL with hardcoded offsets
(`url.substring(36)`, `(46)`, `(30)`). The 46 only lines up if the price URL
carries an extra `trader/` segment, i.e.
`/client/trading/api/getUserAssortPrice/trader/<id>`. `alpha-ts` matches both
shapes with a regex instead of counting characters.

## Bugs found in EmuTarkov's server.js (fixed in alpha-ts)

1. **Chunked POST bodies were corrupted.** `req.on('data', …)` inflated *every
   chunk separately*; any body split across TCP segments failed to inflate.
   Now the body is buffered and inflated once.
2. **Shared mutable globals.** `FinalOutput` / `ItemOutput` were module-level,
   so concurrent requests could overwrite each other's response.
3. **Out-of-bounds stash scan.** `TradingConfirm` indexed `Stash2D[y + itemY]`
   with no bounds check, crashing the server when a bought item did not fit
   near the bottom edge.
4. **Array mutated while iterating.** `Remove` used `splice` inside `for…in`
   over the item array, skipping elements.
5. **`/client/game/keepalive` returned an empty body** rather than an envelope.
6. **Unknown endpoints returned an empty body**, with no record of what was
   missing. Now they answer a valid envelope and are logged once to
   `logs/unhandled.log`.
7. `activeProfileId` in the login reply was hardcoded to
   `5c71b934354682353958e984`, while `list.json` only contains
   `5c71b934354682353958e983`. Now taken from the profile actually served.

## "Profile data loading…" hangs forever — solved

Symptom: the client reaches `Open screen: Loading Profile` and never leaves it.
It logs one `ArgumentNullException: Argument cannot be null. Parameter name:
source` and then only sends `/client/game/keepalive` every 30 s. It never
requests `/client/game/profile/list`.

**This is not specific to `alpha-ts`.** A control run against the untouched
EmuTarkov (`refs/emut-original`, port 1337) produced the identical request
sequence and the identical hang. It is a defect in the shipped dataset.

### Where the real log lives

`NLog`'s `<game>/Logs/*errors.log` only records `Error` level and strips the
stack. The full Unity log — every `Debug.Log`, every backend response body, and
complete stack traces — is **`<game>/Escape from Tarkov Alpha_Data/output_log.txt`**
(Unity 5 era wrote it there, not to `AppData/LocalLow`, which for this build is
empty). That file is what cracked this.

### The stack

```
System.Linq.Enumerable.ToDictionary[,String,Item] (IEnumerable`1 source, …)
  at EFT.MainApplication+…(Result`1 )
```

### The code

`refs/decompiled/EFT/MainApplication.cs:1300` — the `/client/globals` callback:

```csharp
_E049<_E136>._E000(_E000.Value.config);                 // globals.config
_E049<_E25D>.Instance._E002(_E000.Value.ItemPresets);   // globals.ItemPresets
_E12C._E000(_E000.Value.time);                          // globals.time
this._E001._backEnd.Session._E264(delegate(Result<Profile[]> result)  // profile/list
```

The globals DTO (`-.cs:20930`) and the consumer (`-.cs:29133`):

```csharp
public class _E19A {            // what /client/globals deserializes into
    public _E136   config;
    public long    time;
    public _E182[] ItemPresets; // ← array
}

public void _E002(_E182[] _E000) {
    ItemPresets = _E000.ToDictionary(obj => obj.Encyclopedia, obj => obj._E000());
}
```

`globals.json` ships `config` and `time` but **no `ItemPresets`**, so the field
deserializes to `null`, `ToDictionary` throws, and the `Session._E264(…)` call
on the next line — the one that fetches `Result<Profile[]>`, i.e.
`/client/game/profile/list` — is never reached. Hence the eternal spinner.

### The fix

Add an empty array to `data` in `globals.json`:

```json
"ItemPresets": []
```

Safe to leave empty: the only reader, `_E25D._E003(string)` (`-.cs` just below
`_E002`), falls back to building a fresh item when a key is absent:

```csharp
return (!ItemPresets.ContainsKey(_E000)) ? this._E000(Guid.NewGuid().ToString(), _E000, null) : ItemPresets[_E000];
```

Presets are default weapon builds shown in the handbook; with none defined the
handbook simply has no prebuilt entries.

Ruled out along the way: `config.exp.loot` was the only explicit `null` in
`globals.json`, and setting it to `[]` changed nothing (game log
`12.01 18-35-56`) — it was reverted. A recursive scan of `items.json` (all 535
templates), `characteristics.json`, `locations.json`, `templates.json`,
`quest_list.json`, `serverList.json` and `traderList.json` finds zero nulls,
confirming the problem was a *missing* key rather than an explicit null.

Also noted, not investigated: `quest_list.json` serves `data: {}` — an object
where a list would be expected.

## `/client/weather2` — an endpoint EmuTarkov never had

With `ItemPresets` in place the client got through `profile/list`,
`locations`, `profile/select`, `locale/En` and `profile/status`, then asked for
**`/client/weather2`** — which EmuTarkov does not implement. The generic
fallback envelope (`data: null`) produced:

```
NullReferenceException
  at +`1[JsonType.LocationWeatherTime].(Result`2 )
```

The expected type is named in the trace, and it is **not obfuscated**, so the
exact contract is readable:

`refs/decompiled/JsonType/LocationWeatherTime.cs`

```csharp
[_E065("weather")]      public _E5DC Weather;
[_E065("acceleration")] public float Acceleration;
[_E065("date")]         public string Date;
[_E065("time")]         public string Time;
```

The weather node needs care. Its runtime class `_E5DC` (`-.cs:64499`) has
fields `Time, Cloudness, Wind, WindDirection, Turbulence, Rain,
RainRandomness, ScaterringFogDensity/Height, GlobalFogDensity/Height,
Temperature, AtmospherePressure, MainWind*/TopWind* (Vector2), LyingWater` —
**but none of those names appear on the wire.** The node is deserialized
through a surrogate, `_E5DD : _E079<_E5DC>` (`-.cs:64558`), and *its* field
names are the contract:

```
time  cloud  wind_speed  wind_direction  wind_gustiness  rain  rain_intensity
fog   temp   pressure    LyingWater
MainWindPositionX/Y  MainWindDirectionX/Y  TopWindPositionX/Y  TopWindDirectionX/Y
```

Mapping back to the runtime class (`_E5DD.Deserialize`, `-.cs:64598`):
`cloud→Cloudness`, `wind_speed→Wind`, `wind_gustiness→Turbulence`,
`rain_intensity→RainRandomness`, `fog→ScaterringFogDensity`,
`temp→Temperature`, `pressure→AtmospherePressure`.

So EmuTarkov's field names were correct all along — they match the surrogate
exactly. Sending the runtime names instead fails.

The one real trap is `time`: it is a **date string**, not a number.

```csharp
obj.Time = DateTime.ParseExact(time, <encrypted format>, CultureInfo.InvariantCulture).Ticks;
```

Feeding it a tick count leaves the surrogate's `time` null and throws
`ArgumentNullException … Parameter name: s` *while deserializing the
response* — verified by doing exactly that, which produced
`In response to /client/weather2: Argument cannot be null. Parameter name: s`
followed by the same `NullReferenceException` as an unhandled endpoint. The
format string is encrypted; `yyyy-MM-dd HH:mm:ss` is what EmuTarkov sent and
it parses.

`alpha-ts` serves the surrogate's names, with `_E5DC._E000()`'s default
values, on both `/client/weather` and `/client/weather2`.

## The raid location screen — 6436 exceptions from two fields

Clicking through to **Matchmaker Location Selection** produced a flood of

```
ArgumentOutOfRangeException: Argument is out of range.
  at System.DateTime..ctor (Boolean check, TimeSpan value)
  at System.DateTime.op_Addition (DateTime d, TimeSpan t)
  at +.get_GetCurrentLocationTime ()
  at LocationConditionsPanel.get_ ()
  at EFT.UGUI.MatchMakerSelectionLocationScreen…
```

Both causes are fields of the `/client/weather2` envelope. They are assigned
straight onto the session (`-.cs:69740`):

```csharp
Weather      = result.Value.Weather;
LocationTime = result.Value.Time;          // the envelope's "time"
Acceleration = result.Value.Acceleration;  // the envelope's "acceleration"
```

### 1. `time` is a time of day, not a timestamp

`-.cs:69069`:

```csharp
m__E00E = TimeSpan.Parse(LocationTime) - m__E00D.TimeOfDay;
```

`TimeSpan.Parse`, not `DateTime.Parse`. It must be `"HH:mm:ss"`. Note this is
the *outer* `time`; the one inside the weather node goes to
`DateTime.ParseExact` and stays a full `"yyyy-MM-dd HH:mm:ss"`. Two fields
named `time` in one response, two different formats.

### 2. `acceleration` must stay under ~4.9

`-.cs:69075`:

```csharp
public DateTime GetCurrentLocationTime {
    get {
        TimeSpan timeSpan = TimeSpan.FromTicks((long)((float)(DateTime.Now - this.m__E00D).Ticks * Acceleration));
        DateTime dateTime = this.m__E00D + timeSpan;
        return dateTime + this._E001;   // ← only _E001's getter ever sets m__E00D
    }
}
```

`m__E00D` is assigned **only** inside the `_E001` getter on the last line, so
on the first call it is still `DateTime.MinValue`. The multiplication
therefore runs on the ticks from year 1 to now — about 6.4e17 — and anything
over `DateTime.MaxValue.Ticks` (3.157e18) throws. That caps `Acceleration` at
roughly **4.9**, and the cap tightens every year as `DateTime.Now` grows.

EmuTarkov's `acceleration: 7` gives 4.5e18 and throws on every repaint of the
panel. `alpha-ts` sends **1**: the in-game clock then tracks real time and the
margin is the widest available.

Note the exception repeats from `LocationConditionsPanel.Update()` — once per
frame — which is why one run logged 10511 of them.

## The raid never started: EmuTarkov's locations are fiction

`locations.json` as shipped describes two made-up places — "Tarkov Streets"
and an `"hvh map"` with the description `"epic style"` — pointing at
`maps/develop.bundle` and **`maps/dust2.bundle`**. The log shows the client
resolving the second one and giving up immediately:

```
scene preset path:maps/dust2.bundle rcid:dust2.scenespreset.assets
TRACE-NetworkGameMatching G
/client/match/group/exit_from_menu    send time:…
```

No such bundle exists. What the build actually ships
(`StreamingAssets/Windows/maps/`):

| bundle | asset name (`rcid`) | scenes it pulls in |
| --- | --- | --- |
| `factory_preset.bundle` | `factory.ScenesPreset` | `factory4`, `factory4_scripts`, `FactoryNavmesh` |
| `customs_preset.bundle` | `bigmap.ScenesPreset` | `bigmap_multiScene` + ~15 `custom_*` scenes, `BigmapNavmesh` |
| `woods_preset.bundle` | `woods.ScenesPreset` | `woods_combined` |
| `develop_preset.bundle` | `develop.ScenesPreset` | `develop`, `RenderSetup` |

Asset names come from each `.bundle.manifest`; the scene lists from the
bundles' own strings and from `globalgamemanagers` (all of these scenes are
compiled into the build's 38 `levelN` files, so the maps really are present).

**`rcid` is matched exactly, case included** (`-.cs:1989`):

```csharp
UnityEngine.Object obj = (!string.IsNullOrEmpty(rcid))
    ? data.Assets.FirstOrDefault(o => o.name == rcid)
    : (data.SameNameAsset ?? data.Assets[0]);
```

so EmuTarkov's lowercased `dust2.scenespreset.assets` could never have matched
anything, even had the bundle existed. `customs_preset.bundle` holds two
assets (`bigmap.ScenesPreset` and `…_streamer`), so there an explicit `rcid`
is required rather than relying on the `Assets[0]` fallback.

### The Location DTO (`-.cs:20820`)

Worth having in full, because several fields are collections the client walks:

```
_Id Id Enabled Locked Name Scene(ResourceKey) Description Area
RequiredPlayerLevel session_duration_minutes surv_gather_minutes
sav_gather_minutes exit_count exit_access_time exit_time escape_time_limit
Preview(ResourceKey) filter_ex[] waves[] limits[] points{} doors{}
containers{} Banners[] MinPlayers MaxPlayers AveragePlayerLevel
AveragePlayTime Rules(LocationRules) SpawnAreas[] Loot(List<_E17E>)
```

Two traps: `Rules` is an **enum** — `Normal | AvoidOwnPmc | AvoidAllPmc`
(`-.cs:20814`) — and EmuTarkov sent `false` for it on the enabled location;
and `Loot` is a `List`, so `[]`, not `{}`. Every collection is written empty
rather than omitted, on the `ItemPresets` lesson.

`alpha-ts` ships all four real locations enabled. `Develop` is the lightest
(two scenes) and so the best first test of entering a raid.

With the real presets in place the client resolves them correctly — the log
now reads `scene preset path:maps/customs_preset.bundle rcid:bigmap.ScenesPreset`
— and the `ArgumentOutOfRangeException` flood is gone from the same run, which
confirms the `acceleration` fix above.

`/client/match/group/status` and `/client/match/group/exit_from_menu` are still
answered by the fallback envelope. `status` returning `data:null` makes the
client log `Error updating group list:` and carry on, so it is cosmetic for a
solo offline raid; its DTO could not be recovered, as the error string itself
is encrypted and absent from the decompiled source. **`exit_from_menu` is not
a failure path** — despite the name it is the client leaving the menu *for* the
raid, and it fires on the normal route in.

## Stuck at "Loading game files 100%" — two missing bundles

Every item template points at an asset bundle through `_props.Prefab.path`.
EmuTarkov's dataset is newer than this build, and two templates name bundles
that were never shipped:

| template | `_name` |
| --- | --- |
| `56ea70acd2720b844b8b4594` | `scope_all_hensoldt_ff_3-12×56` |
| `576fd4ec2459777f0b518431` | `scope_dovetail_belomo_pso_1m2-1_4×24` |

Exactly two out of 535 — `tools/check-bundles.js` resolves every template
against the client's `StreamingAssets/Windows` and finds no others (428 resolve,
105 carry no `Prefab.path` at all).

This is not cosmetic. The raid loader reads them during
`Loading bundles for pools...`, and the log ends like this:

```
FileNotFoundException: Could not find file "…\items\mods\scopes\scope_all_…"
  at System.IO.File.ReadAllBytes (System.String path)
  at +.MoveNext ()
  at UnityEngine.SetupCoroutine.InvokeMoveNext (…)
EasyAssets:Update()
```

`File.ReadAllBytes` throws **inside the loader coroutine**, so
`InvokeMoveNext` tears the coroutine down and nothing ever finishes loading.
The progress bar sits at 100% and the only thing still moving in the log is
`keepalive`. One absent file is enough to lose the whole raid.

`tools/check-bundles.js --prune` drops the offending templates from
`items.json`, the two trader assorts that sold them, and the handbook, keeping
a `.bak` of each file. 533 templates are served afterwards.

## Location names in the UI

The client resolves a location's name through the locale, not through
`locations.json`, looking up `<locationId> Name` and `<locationId> Description`
in `data.locations` under the key `node_<locationId>`. Missing entries log

```
InvalidLocaleOrStringId; id = 56f40101d2720b2a4d8b45d6 Name, locale = En
```

and leave the map unnamed on the selection screen. EmuTarkov's locale ships
four: `Factory`, `Arena`, `Interchange` and `Streets of Tarkov` — of which only
Factory corresponds to a map this build contains, and its id is the one
`locations.json` already uses. `alpha-ts` adds `Customs` and `Woods`, and
renames the `Streets of Tarkov` entry to `Develop (test scene)`, since that id
is reused for the developer scene.

One more path quirk: the client asks for banners as
`//uploads/CONTENT/banners/SYS1.jpg`, with a doubled slash, so the redirect
patterns match `/^\/+uploads\//` rather than a single leading slash.

## The trader screen — 21 NullReferenceExceptions from an empty quest list

Opening a trader threw 21 times. The first stack is the only one that matters;
the rest follow from it:

```
at . (.& , IEnumerable`1 )
at . ()
at . (EFT.Profile , . )
at TraderScreensGroup. (. , EFT.Profile , . ,  ,  , System.Action )
```

`TraderScreensGroup._E000` (`TraderScreensGroup.cs:157`) builds a quest
controller before it builds any tab:

```csharp
_E007 = new _E755();
_E007._E000(_E001, this.m__E003);   // _E001 is the Profile
```

`_E755 : _E549` (`-.cs:76136`) feeds its base from

```csharp
protected override IEnumerable<_E545> GetTemplates() => _E547.GlobalTemplates;
```

and `GlobalTemplates` is the same trap as `globals.ItemPresets`:

```csharp
public static List<_E545> GlobalTemplates = new List<_E545>();   // -.cs:58520
...
_E547.GlobalTemplates = _E001.Value.Templates;   // MainApplication.cs:317
```

It starts as an empty list and is then **overwritten with whatever the server
sent**. EmuTarkov answers `/client/quest/list` with `"data":{}`, the DTO is
`_E19B { List<_E545> Templates; }` (`-.cs:20940`), so `Templates`
deserializes to null, the empty list is replaced by null, and the first
enumeration throws. The failure lands on the trader screen rather than at
startup only because that is the first thing to read it.

Serving `"data":{"Templates":[]}` is the fix. The tabs are built after the
controller, which is why `Tab.OnPointerClick` and `TraderScreensGroup.Close`
then threw on every click — those 20 are fallout, not separate bugs.

## The notifier channel, recovered by bisection

Two things were wrong with it, and the second took nine launches to pin down.

**It must not be compressed.** The notifier is the one channel whose pump
parses the body directly instead of inflating it, so a deflated payload
arrives as its own zlib header:

```
notification manager received message: x...
notification parse exception: : Illegal JSON sequence
```

**An empty object is not enough either.** Sending `{}` got past that and into
a different failure:

```
notification manager received message: {}
notification parse exception: System.Collections.Generic.KeyNotFoundException
  at Dictionary`2[System.String,System.String].get_Item (System.String key)
notification parse error reached
```

`Dictionary<string, string>` says the message is a flat map of strings - no
numbers, no nesting - and `get_Item` says a required key was indexed. The type
names are encrypted, so the keys were found the empirical way: send sixteen
plausible keys at once, confirm the exception disappears, then bisect by
launching the game and reading the log. Nine launches, and the answer is two
fields:

```json
{"type": "ping", "EventId": "ping"}
```

`type` is required on its own - every set without it threw, including sets
carrying `Type`, `eventId` and `notificationType`. `EventId` is the second,
and it is not decoration: the client sends it straight back as the cursor of
the next long poll.

```
long polling request started: .../push/notifier/get/<session>?last_id=ping
```

The first poll of a session uses `last_id=default_id`, which is the value to
answer from if this ever carries real events. Holding the id steady is the
honest answer to "nothing new".

Pairs that look right but are not: `{type, eventId}` throws, and so does
`{EventId, Event, event}` without `type`. The capital `EventId` beside the
lowercase `type` is not a typo - it is what the client asks for.
## Notes

`{"Action":"AddNote","note":{"Time":1796154115,"Text":"..."}}`, captured from
a live client. They are stored at `profile.Notes.Notes` — a holder object
around the list, not a bare array. `AddNote`, `EditNote` and `DeleteNote` are
implemented; Edit and Delete address a note by its index in that list.

## `rcid` for a scene preset is not the asset name — unresolved

With the real bundle in place, matching now gets three stages further
(`TRACE-NetworkGameMatching G → H → I`, where it used to stop at `G`) and
`Loading bundles for pools...` completes. It then fails here:

```
Can't fix assetName:develop.scenespreset
Can't load asset:'develop.scenespreset' from bundle:'maps/develop_preset.bundle'
Local game matching failed. Can't load asset:'develop.scenespreset' from bundle:'maps/develop_preset.bundle'
```

The name is **lowercased** — we sent `develop.ScenesPreset`, the real asset
name — and a "fix assetName" step ran before the load and failed. So this path
does not use the exact-match loader at `-.cs:1989`; it normalizes the name
first, and a short mixed-case asset name is not what it normalizes against.
The routine could not be located: `assetName` appears nowhere in the
decompiled source and the message is an encrypted literal.

The most likely key is the bundle's own container table, whose entries are
lowercase full paths — `assets/content/locations/_presets/develop.scenespreset.asset`
is present verbatim in `develop_preset.bundle`. Three candidates are in
`locations.json`, one per map, so a single session identifies the format:

| map | `rcid` | candidate |
| --- | --- | --- |
| Develop | `assets/content/locations/_presets/develop.scenespreset.asset` | container path |
| Customs | `assets/content/locations/_presets/bigmap.scenespreset.asset` | container path |
| Factory | `factory.ScenesPreset.asset` | asset name + extension |
| Woods | *(empty)* | `SameNameAsset ?? Assets[0]` fallback |

The empty case is the documented fallback in `_E003` and needs no name at all;
it is only safe where the bundle holds a single asset, which is true of
`woods_preset`, `factory_preset` and `develop_preset` but not `customs_preset`.

## `rcid` — resolved

The three-way experiment came back from a live session: **Develop, Customs and
Factory all loaded and were played through**, Woods did not. So both non-empty
formats work — the bundle's container path and the bare asset name plus
`.asset` — and the empty one does not. Its failure says exactly why:

```
Can't fix assetName:maps/woods_preset
Can't load asset:'maps/woods_preset' from bundle:'maps/woods_preset.bundle'
```

Given no `rcid`, the scene-preset loader derives a name from the bundle path
(`maps/woods_preset.bundle` minus its extension) and looks for an asset called
that. Nothing is ever named after its own bundle here, so this path has no
usable fallback at all — unlike `_E003` (`-.cs:1989`), which falls back to
`SameNameAsset ?? Assets[0]`. Two different loaders, two different rules; the
preset path is the stricter one.

`locations.json` now uses the container path for all four maps, verified
present in each bundle's own string table:

```
assets/content/locations/_presets/factory.scenespreset.asset
assets/content/locations/_presets/bigmap.scenespreset.asset
assets/content/locations/_presets/woods.scenespreset.asset
assets/content/locations/_presets/develop.scenespreset.asset
```

Two observations from those raids. Static loot spawns even though `Loot`,
`waves` and `SpawnAreas` are all served empty — it lives in the scenes
themselves, not in the location data. And the client throws
`IndexOutOfRangeException` from `Door`:

```
at UnityEngine.AnimationCurve.get_Item (Int32 index)
at Door+.MoveNext ()
```

an `AnimationCurve` indexed past its last keyframe, on a curve that has none.
That is the alpha's own asset data, nothing the server feeds it.

## Why the server is TypeScript

Four of the nine defects above are the same mistake: a field the client
enumerates arrived missing, became `null`, and took down whatever read it
first — `ItemPresets`, `quest/list`'s `Templates`, and the location
collections. The client never guards any of them.

`src/types.ts` encodes the recovered contract, and marks every such field
required, so omitting one is a compile error instead of a crash in the game.
`Rules` is a union of the three enum names rather than a string, and the
comments carry the client's line numbers next to the field they constrain.

Node 23.6+ strips types and runs `.ts` directly, so this costs no build step
and no runtime dependency; `tsconfig.json` sets `erasableSyntaxOnly`, which
makes the syntax that type stripping cannot handle (`enum`, `namespace`,
parameter properties) a compile error too.

## Woods — my own regression, and the filename that caused it

Woods failed where three maps had succeeded, with a different exception:

```
Error: Couldn't create item with template id: 576fd4ec2459777f0b518431
KeyNotFoundException: The given key was not present in the dictionary.
  at Dictionary`2[System.String,EFT.InventoryLogic.Item].get_Item (String key)
  at EFT.LocalGame. (Int32, Boolean, EPlayerSide, ...)
```

I got this wrong twice before getting it right, so the whole chain is worth
writing down.

**What I first blamed.** Pruning the two templates whose bundles looked
missing left references to them behind. Slot filters name what may be screwed
into a socket and write the id with a prefix - `"node:576fd4ec..."` - so an
exact-id scrub reported nothing while `grep` counted nine, and one `_proto`
named a removed template outright. All of that was real, and I scrubbed it.
Woods still died at the same line. Clearing dangling references was treating
a symptom.

**What was actually wrong.** The template id in the message comes from the
*scene*, not from anything the server sends: Woods spawns a Zenit-Belomo PSO
1M2-1 scope as static loot, the client looks the template up in the dictionary
it built from `/client/items`, and the raid dies the moment it starts. The
other three maps survived only because their scenes never ask for it. So the
prune was the bug, and the question became why those two bundles looked
missing at all.

**The real cause is a filename.** Both templates point at bundles whose names
contain a multiplication sign:

```
assets/content/items/mods/scopes/scope_all_hensoldt_ff_3-12×56.bundle
assets/content/items/mods/scopes/scope_dovetail_belomo_pso_1m2-1_4×24.bundle
```

`×` is U+00D7, which is `C3 97` in UTF-8. Whatever unpacked this build read
`C3` as Cyrillic `Г` in a single-byte codepage and left `97` behind as the
literal text `%97`, so what sits on disk is

```
scope_all_hensoldt_ff_3-12Г%9756.bundle
```

The bundles themselves are intact - 1.4 MB and 16 MB, with their `.manifest`
sidecars - and exactly four files in the whole of `StreamingAssets` are
affected. Nothing was missing. Two names had been mangled on the way out of
the archive, and I deleted the items rather than fixing the names.

Renaming the four files, restoring both templates, and reverting the scrub
puts it right: 535 templates, every one resolving to a real bundle. Verified
in game - Woods loads to a playable raid, `Complete loading preset:
woods.ScenesPreset`, no `Couldn't create item`, no `KeyNotFoundException`.

`check-bundles` will not make this mistake again. Before calling a bundle
missing it looks in the same folder for a name that matches once percent
escapes and non-ASCII are stripped, reports those separately as **mangled**
rather than missing, never prunes them, and with `--fix-names` renames them -
bundle and manifest both.

The lesson generalises past this build: when data references a file that is
not there, suspect the transport before deleting the reference. An archive, a
zip, a git checkout or a filesystem that disagrees about encoding will lose a
name long before it loses the bytes.

## Traders

EmuTarkov served six placeholders — `ItemTrader`, `ItemTrader_2` … — with
`name`, `surname` and `nickname` all set to the id, so the game showed six
identical strangers with no names. Meanwhile its own locale already carried
**eleven real alpha traders** in `data.trading`, keyed by their genuine ids,
and nothing ever asked for them. The log says the client was trying:

```
InvalidLocaleOrStringId; id = ItemTrader_6 Nickname, locale = En
InvalidLocaleOrStringId; id = ItemTrader_6 FullName, locale = En
InvalidLocaleOrStringId; id = ItemTrader_6 Location, locale = En
```

It looks a trader up by `<traderId> <field>` in exactly the way it looks up a
location. Give it the real ids and the names appear.

Each assortment was matched to the trader it suits, by what it actually sells:

| id | trader | sells | currency |
| --- | --- | --- | --- |
| `54cb50c76803fa8b248b4571` | Prapor — Pavel Romanenko, Town | barrels, stocks, magazines, sights | RUB |
| `54cb57776803fa99248b456e` | Nurse — Elvira Habibulina | food, household goods, electronics, barter | RUB |
| `581c7af7ace78e2454d146cf` | Bashkir — Farit Genatulin | ammunition and ammo boxes | RUB |
| `579dc571d53a0658a154fbec` | Fence | anything and everything | RUB |
| `581c7a7dace78e2454d146c9` | Locksmith — Sergey Samoilov | keys and containers | RUB |
| `581c79e4ace78e2454d146c5` | Pshek — Tadeush Pilsudski | suppressors, mounts, optics | USD |

The Locksmith assignment is not arbitrary: that assortment holds sixteen keys.
`getTrader/<id>` is now served out of `traderList.json` rather than fabricated
in code, so the list and the detail cannot drift apart.

## Localization

The client runs three different things through the locale, and logs
`InvalidLocaleOrStringId` for each miss:

- **items**, as `node_<templateId>` in `data.templates` — nine of the 533
  templates had no entry, among them the Beta and Gamma secure containers, the
  AKS-74UN and AKS-74UB, both EOTech XPS3 sights and the VOMZ Pilad. The stash
  had an entry with a blank `ShortName`, which counts as a miss. All 533 now
  resolve.
- **locations and traders**, as `<id> <field>` in `data.locations` and
  `data.trading`.
- **plain UI text**, keyed by the English string itself. Because the key *is*
  the original text, the value is free to improve on it — the game's own
  "you … also receieve Left the Action exit status" is corrected in passing.
  These moved out of a literal in `routes.ts` into `data/menu_locale.json`;
  the file is the list of every string a real session asked for.

## There was no economy

EmuTarkov's trading was decorative in three separate ways, and they covered
for each other well enough that it looked like it worked:

1. Every `barter_scheme` entry in every assortment asked for **1 rouble** —
   not a price, a placeholder.
2. Nothing was ever charged. `TradingConfirm` placed the goods in the stash
   and left the money alone.
3. The sell prices it shipped (`prices/<trader>.json`) were keyed by the
   **item ids of the starting profile**, so a rifle carried out of a raid was
   worth nothing: its id had not existed when the file was written.

The prices are in the client's own data, in two places that disagree:

| source | an AK-74 |
| --- | --- |
| `_props.CreditsPrice` | 18 100 |
| handbook `Price` | 212 898 |

`CreditsPrice` is the trader price and the handbook is a flea-market style
figure, so `src/economy.ts` prefers the first and falls back to the second.
394 of the 533 templates carry a `CreditsPrice` and 396 appear in the
handbook; the 100 with neither are category nodes (`Knife`, `Backpack`) that
are never sold. Traders pay 40% of what they ask.

Nothing in `data/` was rewritten for this. Assortments are served with their
`barter_scheme` filled in on the way out, and what a trader will pay is worked
out from the player's actual inventory each time the client asks — which is
the only way an item picked up in a raid can have a price.

Two things fell out of doing it:

**Traders were selling money.** The cheapest offer in Prapor's assortment was
one rouble, for one rouble. Currency templates are now taken off the shelf,
along with any offer that has no price at all — an offer with no
`barter_scheme` entry cannot be bought, so leaving it on display is just a
button that does nothing.

**Roubles stack to 50 000 a cell** in this build (`StackMaxSize`), so a payout
tops up the stacks that are there and then takes further cells, instead of
writing one impossible stack. A payout that cannot fit is refused outright
rather than paid in part.

The starting profile held 1337 roubles, which was fine while everything cost
one. It now holds 250 000 across five stacks, in `data/list.json` as well as
in the live save, so `npm run reset` gives a playable profile too.

## The client dictates its own localization to-do list

Every failed lookup is written to the Unity log with the exact id it wanted:

```
InvalidLocaleOrStringId; id = Woods, locale = En
InvalidLocaleOrStringId; id = 5857a8bc2459772bad15db29 ShortName, locale = En
```

So the log is a to-do list, and `tools/check-locale.ts` turns it into one: it
reads `output_log.txt`, collects the ids, and asks the running server whether
each one resolves now. One session's log gave 58 distinct misses.

Two things that list made clear:

**The string id is the English text.** `"NEXT": "NEXT"` in EmuTarkov's menu
table is not a placeholder, it is the design - the key is the source string and
the value is what the game shows. That is why `{0} Beta version` can be mapped
to something else entirely, and why a miss is harmless to look at: the client
falls back to printing the id, which is already readable English. It is also
why a location's `Name` and `Description` are themselves string ids: the
client takes the field's value and looks *that* up.

**A raid warning has to keep the typo.** The client asks for

```
When you leave the raid you can't get anything and also receieve Left the
Action exit status.
```

and `receieve` is BSG's own slip. The key has to match it exactly; the
correction belongs in the value, where it is what the player actually reads.
I had first written the key with the typo fixed, so the lookup missed and the
player kept seeing the misspelling - the one place the correction could not
land.

Three ids can never resolve and are reported separately rather than counted
as failures. The client composes them out of live numbers:

```
<color=#949286>current:</color> 94 516
```

The id differs every raid, so no table can hold it.

The audit now also runs against the current data instead of a past log, as two
smoke tests: every map must have a localized name and description, and every
trader a Nickname, FullName, Location and Description. A map or trader added
later cannot quietly go unnamed.

### The group endpoints were never implemented by anyone

`Error updating group list:` - with nothing after the colon - comes from
`POST /client/match/group/status`, which EmuTarkov does not answer either; the
message is empty because the client has nothing to report. The flow carries on
regardless (`Open screen: MatchMakerAcceptScreen` follows it), so for a
single-player offline raid it costs nothing. Recovering the DTO needs the
client assemblies, and guessing at it risks the raid path that works today.

## What this build actually calls

A full session, from launch to a raid and back, touches sixteen endpoints and
no more:

```
/client/game/login              /client/items
/client/game/version/validate   /client/items/characteristics
/client/game/profile/list       /client/globals
/client/game/profile/select     /client/locations
/client/profile/status          /client/locale/En
/client/game/keepalive          /client/quest/list
/push/notifier/get/<session>    /client/weather2
/client/match/group/status      /client/match/group/exit_from_menu
```

A **new player** adds three more, and only ever on that first run:
`/client/game/profile/nickname/reserved`,
`/client/game/profile/nickname/validate` and `/client/game/profile/create` -
see the character-creation section below. `/client/locale/En` is `/Ru` on a
client set to Russian; the same table answers both.

Trader endpoints appear only when the trading screen is opened. Several
endpoints EmuTarkov implements are never requested by 0.1.0.1191 at all -
`/client/handbook/templates`, `/client/languages`, `/client/server/list`,
`/client/friend/list`, `/client/mail/dialog/list`, and, more interestingly,
**`/client/menu/locale/*`**.

That last one settles a question. The free-form UI strings - map names, the
raid-exit warnings, the experience lines on the result screen - are looked up
by their own English text, and this build never fetches the table that could
answer them. So `InvalidLocaleOrStringId; id = Woods` is not a gap to be
closed: the client falls back to printing the id, the id *is* the English
text, and the screen reads correctly. `data/menu_locale.json` is still served
in case a flow asks for it, and it is where a translation would go, but
nothing in this build reads it.

What the locale genuinely drives is `/client/locale/En`, whose three tables
are keyed by id - `templates` for items, `locations` for maps, `trading` for
traders. Those are the ones that must be complete, and the smoke test checks
them.

## PvE is a client-side switch, and the server cannot fill it

The offline raid screen has three boxes: **Enable OFFLINE mode for this raid**,
**Random weather and time conditions**, and **Enable PvE**. The last one is
bots.

Ticking it changes nothing on the wire. A full Factory raid with PvE enabled
never requested `/client/game/bot/generate` - the endpoint EmuTarkov answers
with nineteen fully kitted Scavs, which this server still serves. The client
does not ask.

So bots are spawned from the location itself, out of the `waves` and
`SpawnAreas` collections, and both are served empty. That is why the maps are
quiet, and why the static loot that lives in the scenes appears anyway.

Filling them needs the `BotWave` and `SpawnPointParams` DTOs, and those are
obfuscated like everything else - they would have to come out of the client
assemblies. Guessing at the shape is the exact failure mode that has bitten
this project four times already: a field the client enumerates arrives as
null and the raid dies on the first frame. Raids work now, so this stays a
known gap rather than an experiment.

## An item in an occupied cell is silently not there

Writing the starting money into the stash by hand went wrong in a way worth
recording, because the game gives almost no sign of it.

The cells in use were worked out from each item's top-left corner alone. A
rifle is 1x5, so four of the five rouble stacks landed underneath one, and the
client's answer was a line in its own log:

```
Could not add item item 5449016a4bdc2d6f028b456f (id: alphats000money0001)
to container grid hideout in item 566abbc34bdc2d...
```

Nothing in the UI says so. The stash simply renders without them, the player
starts with 50 000 instead of 250 000, and a pistol that had been sitting
there is displaced for good measure. An item in an occupied cell is not an
error - it is an item that is not there.

Two things came out of it. `stashGrid()` now takes an inventory instead of
always reading the live profile, so a tool can lay items out in the seed as
well, and it already knows about width, height, rotation and the attachments
that make a weapon wider. `tools/seed-money.ts` uses it, and
`tools/check-stash.ts` verifies afterwards that nothing overlaps and nothing
runs off the edge - it runs as part of `npm test`.

There is a second trap behind the first. The server keeps the profile in
memory and writes it out as it goes, so editing `profiles/profile.json` while
it is running changes nothing: the next save puts the old contents back. The
first fix looked like it had failed for the same reason the original bug was
hard to see. **Stop the server before touching a profile on disk** - or tell
it to let go: `POST /alpha-ts/reload` drops the in-memory copy and re-reads the
file, and `tools/profile.ts` calls it after every write. The client still has
to be restarted either way; it is handed the profile once at login and never
asks again.

## The client can create a character itself, if the server says there are none

`data/list.json` is the only starting profile this server ships, and for a
while it looked like the only way to have another one was to write it. It is
not. The client has a character-creation flow of its own, and the condition
that triggers it is on our side of the wire.

`MainApplication.cs:1300` — the `/client/globals` callback, continuing past
the `ItemPresets` crash this project started with:

```csharp
this._E001._backEnd.Session._E264(delegate(Result<Profile[]> result)  // profile/list
{
    if (result.Succeed)
    {
        if (result.Value == null || result.Value.Length <= 0)
            this._E001._E007();                                  // create a character
        else
            this._E001.StartCoroutine(this._E001._E008());       // go to the menu
    }
    ...
```

So an **empty** profile list is not an error state - it is the new-player
path. `_E007()` (`MainApplication.cs:1984`) closes the loading screen and hands
control to `_E61B` (`-.cs:65299`), which walks three screens in order:
`WelcomeScreen`, `SetNicknameScreen`, `SideSelectionScreen`. Three session
calls hang off them (`-.cs:70755`):

```csharp
public void _E261(_E8D6<string> _E000)                  // suggested nickname
    => this._E000(_E914._E000(40750), _E000);

public void _E260(string _E000, _E8D5 _E001)            // validate a nickname
    => this._E001(_E914._E000(40773), cb, new _E8FE<string>(_E000));

public void _E263(EPlayerSide _E000, string _E001, _E8D6<Profile> _E002)   // create
    => this._E000(_E914._E000(37337), cb, new _E8FF<string, string>(_E000.ToString(), _E001));
```

The request bodies survive obfuscation, because they are anonymous types and
their property names are what goes on the wire (`-.cs:86720`, `-.cs:86756`):

```csharp
internal sealed class _E8FE<_E03B>            { public _E03B nickname => _E000; }
internal sealed class _E8FF<_E03C, _E03B>     { public _E03C side => _E000;
                                                public _E03B nickname => _E001; }
```

- `{ "nickname": "..." }` → a string: empty means accepted, anything else is
  shown on the nickname screen as the reason it was not.
- `{ "side": "Usec" | "Bear", "nickname": "..." }` → a whole `Profile`, which
  is what the client then plays with.

The URLs are `_E914._E000(40750 / 40773 / 40881)`, and `_E914` is the runtime
string decryptor - a method built with `Reflection.Emit` behind control-flow
flattening, so the paths exist only in the running process. (Two classes
implement the session interface; the one at `-.cs:70755` loads everything from
`Resources.Load<TextAsset>` instead of HTTP and is the offline mock, so its
copy of these methods carries different string ids. The HTTP one at
`-.cs:69287` is the one that matters.)

They never had to be decrypted. The three calls tell themselves apart by their
bodies, so `src/character.ts` sniffs the body of any unrecognised endpoint
while no character exists and answers accordingly - `{nickname}` is a
validation, `{side, nickname}` is a creation, no body at all is a request for a
suggestion. Serve an empty list, launch the client, and the names fall out of
`logs/alpha-ts.log` on the way past. One run was enough:

```
GET  /client/game/profile/nickname/reserved        -> "Sokol917"
POST /client/game/profile/nickname/validate        <- {"nickname":"Gggg123"}
POST /client/game/profile/create                   <- {"side":"Bear","nickname":"Gggg123"}
POST /client/game/profile/select                   <- {"uid":"5c71b934354682353958e983"}
```

All four are now real routes, and the body sniffer stays behind them as the
thing that found them. The run that recovered them went login -> Welcome ->
nickname -> side -> menu -> stash with **no exceptions in the client log**, and
the character it produced is a BEAR wearing the `bear_*` bundles.

The errors come back the way the nickname screen reads them: a refusal is a
non-zero `err` with the reason in `errmsg`, because the client builds
`Error = (err == 0) ? null : errmsg + <code text>` (`-.cs:21663`) and shows
that string on the screen. `err: 0` with `data: null` means accepted.

One other thing fell out of the same run: after creating a character this
client asked for **`/client/locale/Ru`**, not `En`. The route pattern serves
the same table for any locale, so nothing broke - but the claim elsewhere in
this file that the client asks for exactly `En` was only true of the sessions
that had been watched until then.

`EPlayerSide` is a flags enum (`EFT/EPlayerSide.cs`), `Usec = 1, Bear = 2,
Savage = 4`, and `Profile.Customization` is a
`Dictionary<EBodyModelPart, ResourceKey>` over exactly `Body, Feet, Head,
Hands` (`-.cs:53338`, `EFT/EBodyModelPart.cs`). The bundles for all three looks
ship with the client: `usec_head/body/feet` and `usec_hands_skin`,
`bear_head/body/feet` and `bear_hands_skin`, and the `wild_*` set the starting
profile uses. EmuTarkov's character is USEC by `Side` and a scav by model - a
detail nobody would notice from the data alone.

## The pre-order editions are in the data, and we had the stash size wrong

A container's size reaches the client through exactly one channel: the `Grids`
entry on the item template it is built from. That is the whole of it
(`-.cs:28212`):

```csharp
public _E23C Deserialize(_E094 settings)
{
    return new _E23C(_name, _props.cellsH, _props.cellsV,
                     _E049<_E25F>.Instance._E003(_proto, _props.filters), null);
}
```

Nothing on the wire overrides it - the stash is however big its own template
says, and the profile only chooses which template that is. This build ships
four:

```
566abbc34bdc2d92178b4576  "StupidStash"   10x20   created 2015-12-11
5811ce572459770cba1a34ea  "stash 10x30"   10x30   created 2016-10-27
5811ce662459770f6f490f32  "stash 10x40"   10x40   created 2016-10-27
5811ce772459770e9e5f9532  "stash 10x60"   10x60   created 2016-10-27
```

Those are the same four template ids retail Escape From Tarkov uses for
Standard, Left Behind, Prepare for Escape and Edge of Darkness, where they
later grew to 10x28 / 38 / 48 / 68. Three of the four were created on one day
in October 2016 - the batch that arrived with the pre-order editions. All four
are byte-for-byte alike apart from the cell counts: same 31 props, same empty
`Prefab`, no filters, and - the part that matters - the grid in each is named
`hideout`, which is the `slotId` every item in the stash is parented by. A
template whose grid had another name would orphan the entire stash.

**The client has no notion of an edition.** The string `Edition` does not
appear anywhere in the assembly. The edition was a backend decision about
which stash template went into the profile, which is why it is one field here
(`npm run profile -- edition edge`).

### What this cost us

`config.json` carried `stash: 10 x 66` while the shipped profile uses the
10x20 template. So `stashGrid()` believed in 660 cells where the client
renders 200, and `findFreeSlot()` was free to place things in 460 cells that
do not exist - which is the exact failure already recorded above under *An
item in an occupied cell is silently not there*: the client logs

```
Could not add item item <tpl> (id: <id>) to container grid hideout
```

and renders the stash without them. It never fired only because nothing had
reached row 20 yet; the starting kit stops at row 4. `tools/check-stash.ts`
would not have caught it either, since it was measuring against the same
wrong number.

The size now comes from the template (`src/stash.ts`), `config.json` is the
fallback for a profile whose stash template declares no grid, and the smoke
test holds the four editions to being present, ascending, and all named
`hideout`.

## The trader screen was a mock screen, and one missing field did it

Reported as "only one trader left, and going into him I see a mock screen and
cannot get out". All three parts of that have one cause.

The trader DTO is `_E6B5` (`-.cs:73126`) and it carries

```csharp
public Standing standing;
```

which EmuTarkov's `traderList.json` has never had. Four places dereference it
with no null check, the first being the opening line of the player panel:

```csharp
_currentRank._E000(_E001.Info.standing.level);   EFT.UGUI/TradingPlayerPanel.cs:139
_rankPanel._E000(obj.standing.level);            EFT.UGUI/TraderInfoPanel.cs:90
_rankPanel._E000(obj.standing.level);            TraderPanel.cs, _E002(bool)
_loyaltyLevel.text = ... _E000.standing.level    TraderTooltip.cs:46
```

Missing from the JSON, the field deserializes to null and all four throw. What
that produces is not an error the player can see:

1. **"Cannot get out."** `TraderScreensGroup._E000` calls `_playerPanel._E001`
   before it reaches `_tabs._E001(_buyTab, ...)`, so the exception means none
   of the four tabs - Buy, Sell, Tasks, Services - is ever wired to a screen.
   `Tab` holds its callbacks in plain fields and checks nothing:

   ```csharp
   public void OnPointerClick(PointerEventData eventData) {
       if (!this.m__E001 && Interactable) { _E004(); }    // null
   }
   ```

   So every click throws, and `Close()` throws the same way when it deselects
   the active tab. The Back button cannot work.

2. **"A mock screen."** Literally. Everything the panel would have written is
   left as the placeholder text the Unity prefab was designed with - the
   player sees `LVL 21`, `0.25`, `522k (spent)` against a character who is
   level 1 with nothing sold. None of those numbers came from this server.

3. **"Only one trader left."** In the list, each `TraderPanel` renders on
   `InfoChanged` and throws as it does, so the list fills partially.

The fix is `standing: { level, sales_sum, standing, next_level }` per trader.
`next_level` may be null - the UI hides that panel - and `level` is
presentation only here, because `loyal_level_items` in the assortments is not
read by this build at all. `src/traders.ts` fills the field in on the way out
as well as in the data file, along with `sell_category` and `buy_category`
(both `string[]` in the DTO), so an edit to the dataset cannot bring the crash
back, and the smoke test checks every trader for all three.

Verified in game: the list shows all six with their real names, descriptions
and locations; Prapor's screen opens with his goods priced and the stash
beside them; Back returns to the list; the client log has no exceptions at all.
The red `?` avatars are the dead BSG CDN and are expected.

## Editions also decided the secure container

Alongside the four stash templates, the dataset carries three secure
containers, and the profile's `SecuredContainer` slot is the other half of
what an edition was:

```
544a11ac4bdc2d470e8b456a  Контейнер Альфа   2x2   created 2014-10-24
5857a8b324597729ab0a0e7d  Beta container    2x3   created 2016-12-19
5857a8bc2459772bad15db29  Gamma container   3x3   created 2016-12-19
```

All three point their `Prefab` at `item_meds_first_aid_box.bundle` - in this
era the containers had no model of their own and borrowed the first aid box.
Retail's fourth, Epsilon, is absent: its template id dates from 2017. So what
Prepare for Escape carried in this era cannot be read off the data, and this
project's choice of Beta for it is an inference, flagged as one in
`npm run profile -- editions`.

The shipped profile is a consistent **Standard** edition by both markers - the
10x20 stash and the Alpha container - which is worth saying because the kit
around it (SV-98, AK-74N, a keycard, 250 000) reads like a developer profile.
Whether BSG varied the starting kit by edition is not answerable from this
build: the kit comes from the profile the backend hands out, and EmuTarkov
only ever had the one.

Verified in game: `npm run profile -- edition edge` and a restart gives a
stash the client renders at 10x60 and a secure container labelled **Gamma**
with a 3x3 grid.

## Bots: the switch was spelled wrong and the waves were empty

An offline raid in this build was silent, and two independent things made it
so. Neither is a missing feature - both are a field.

### The switch has a different name than EmuTarkov thought

`client.config.json` shipped with `"BotsCount": -1`. `ApplicationConfig`
(`_E5F0`) has no such field. It has two:

```csharp
public int UsecBotCount;
public int SavageBotCount;
```

and `MainApplication._E000` reduces them to one boolean (`MainApplication.cs:1776`):

```csharp
_botsEnabled = applicationConfig.UsecBotCount > 0
            || applicationConfig.SavageBotCount > 0;
```

An unknown key deserializes to nothing, so both stayed 0, `_botsEnabled` was
false, and `_E1F4._E000` returned on its first line without even constructing a
spawner. The two counts are then handed to `LocalGame._E000` as parameters 4
and 5 and never read again - the method stores every other argument and drops
those - so they are an on/off switch and nothing more. 1 is as true as 100.

There is a second switch: the **Включить ПвЕ** checkbox on the offline-raid
screen writes `_botsEnabled` directly (`MainApplication.cs:1475`, `:2102`), and
it is not pre-ticked from the config. So the config decides whether bots are
possible and the checkbox decides whether this raid has them. Both are needed.

### The waves are server data, and EmuTarkov served none

`MainApplication.cs:2314` hands the location's array straight to the raid:

```csharp
localGame._E002(5, _botsEnabled, EPlayerSide.Savage, _E000.waves, ...)
```

and a wave (`_E193`) is `time_min/time_max` (seconds from raid start),
`slots_min/slots_max`, `SpawnPoints` and `BotSide`.
`BotsWaveSpawnScenario._E002` rolls `Random.Range(time_min, time_max + 1)` for
the start and `Random.Range(slots_min, slots_max + 1)` for the count.

Nothing else is needed from the backend. Bot *profiles* are not fetched at all:
`_E21B._E002` loads them from the client's own Resources by name, cycling
`Savage1`..`Savage6`, alternating `Usec0Profile`/`Usec1Profile`, and one
`BearProfile`. All of them are in resources.assets. There is no bot endpoint to
implement, which is why none was ever missed.

### SpawnPoints has to name a real BotZone, and BSG shipped it blank

When a wave's timer fires, `_E1FA._E004` looks the zone up by name, and there
is no fallback:

```csharp
BotZone botZone = zones.FirstOrDefault(z => z.name == wave.SpawnAreaName);
if (botZone != null) { spawn } else { Debug.LogError(...) }
```

BSG's own copies of the location definitions are inside the client, as
Resources TextAssets named `factory41`..`factory45`, `bigmap1`..`bigmap5`,
`develop1`..`develop5` - `LocalGame._E002` loads one at random for the player's
spawn areas. Extracting them gives the real wave timings, but every wave in
them carries `"SpawnPoints": ""`, because the live values came from the
backend. So the names had to come from the scenes instead, by reading the
length-prefixed GameObject names out of the level files:

```
level1  FactoryNavmesh   BotZone
level2  develop          BotZoneMain, BotZoneFar
level5  BigmapNavmesh    ZoneBrige, ZoneCrossRoad, ZoneDormitory,
                         ZoneFactory, ZoneGasStation
```

Each sits beside the `BornPositions`, `PatrolPoint`, `CoverPoints` and `Links`
children that are `BotZone`'s serialized fields, which is what confirms them
rather than just matching on the word "zone". `ZoneBrige` is misspelled in the
build and is used as stored, since the correct spelling matches nothing.

`woods` is the one left open, and the first pass got it wrong. Its location
TextAssets do exist - they are `Woods1`..`Woods6`, capitalised, which is why a
search for `woods1` missed them and briefly suggested the map could not load at
all. It loads; it has been played.

What could not be found is a zone name. The Woods scene (level25, the sawmill)
carries `CoverPoint` children, so it has bot navigation data, but no GameObject
whose name contains "zone" or "bot". That is an absence of evidence, not
evidence of absence: this search matches names, and a `BotZone` component can
sit on a GameObject called anything. So Woods gets no waves, and whether it
could is unverified.

### What it costs

Every bot of every wave is instantiated before the raid starts, not when its
wave lands (`_E1FA._E001`): `_E0B4` builds a full Player, disables its
renderers and parks it in a pool, and the wave timer later pulls one out, moves
it to a spawn point and switches the renderers back on. The loading screen
therefore pays for every bot in the raid, which is why the presets stay modest.

Verified in game on Factory, with `light`: eight bots pre-created at load
(`Savage1` through `Savage6`, then `Savage1`, `Savage2` - the cycle in
`_E21B._E002`), and the first wave landing on time:

```
ActivateBotFromPool (0.9, 1.3, 62.8)   zoneName:BotZone
ActivateBotFromPool (34.5, 7.5, 24.6)   zoneName:BotZone
```

Two bots, which is `slots_max` for that preset. They found the player and
killed them.

## The launcher is a page, because eft_launcher.exe cannot be fixed

The shipped launcher is useless here and not for want of configuration: its
backend host is compiled in as `http://dev-prod-01.escapefromtarkov.com` and it
never reads `client.config.json`, so it can only ever dial a server that has
been dead for years. (`eft_launcher.exe` ->
`EFT_Launcher.Backend.baseUrl`, `EFT_Launcher.ViewModel.PlayCommand`.) What it
does at the end is run

```
"Escape from Tarkov Alpha.exe" -bC5vLmcuaS5u=<base64 login> -token=<session>
```

which `src/client.ts` does instead.

The replacement is served by this server at `/launcher` and opened in the
browser's app mode - a window with a title bar and no address bar. That keeps
the project's no-dependency rule, and it puts the launcher in the one process
that already knows the profile, the editions, the waves and where the game
lives.

Loopback is not a security boundary: any site open in the same browser can POST
to 127.0.0.1:1337. The writes are therefore guarded twice - they require an
`X-Alpha-Launcher` header, which a cross-origin form post cannot set at all and
a cross-origin fetch can only set after a CORS preflight, and no CORS headers
are ever sent, so that preflight fails. The smoke test checks that an
unguarded POST to `/launcher/play` comes back 403.

One incidental confirmation of the design: publishing the launcher page as a
hosted artifact and opening it from claude.ai renders it correctly and then
reports "сервер не отвечает" on every field, because a page served from
anywhere but this machine cannot reach the loopback port. The launcher has to
be served locally; there is no hosted version of it.

## Loot does survive a raid, and the raid-result endpoint had been answered all along

The question was whether anything a player picks up in an offline raid gets
back to the server. It does, and this server was already storing it.

At the end of a raid `MainApplication` (`:2301`) does:

    if (_localGameSaveResults && result.Succeed)
        _backEnd.Session._E281(profile, result.Value0, () => _E013(...));

`_E281` (`-.cs:69762`) is `POST /client/game/profile/save`, carrying
`{"profile": {...}}` - the whole profile as the client has it when the raid
ends. Right after it the client re-reads `/client/game/profile/list`, so
whatever the server stores is what the player keeps. `_localGameSaveResults`
is `SaveResuls` in client.config.json (misspelled in the DTO as well, `:1779`)
and is on by default.

Two things that were not obvious:

**It fires on death too.** `LocalGame._E00B` builds
`new Result<ExitStatus, TimeSpan>(status, elapsed)` with no error whether the
player extracted, left through the menu, or was killed, so `result.Succeed` is
true in all three cases. The save had already happened once in this project and
nobody noticed, because nothing reported it - the logged body had the
whole body sitting in it: 47 items, 250 000 roubles, `Experience: 260`.

**Which is also how the character ended up stored dead.** The profile the
client posts after a lost raid says so:

    "IsAlive": false, "DestroyedParts": ["LeftLeg"],
    "BodyPartsHealth": { "LeftLeg": { "CurrAndMaxValue": { "CurrentValue": 0 ... } } }

Stored as sent, that is permanent. Nothing in the client ever heals a profile -
`Player._E060` builds the health controller straight from `profile.Health` -
and `IsAlive` gates damage entirely (`-.cs:43805`):

    public void _E1B6(EBodyPart part, float damage, EDamageType type) {
        if (IsAlive) { damage = Math.Abs(damage) * DamageCoeff; ApplyDamage(...); }
    }

so the character comes out both dead and unkillable, with a destroyed leg, for
every raid after the first one they lose. The post-raid heal was the backend's
job. `src/raid.ts` does it: alive, every part at its maximum, no destroyed
limbs, no lingering effects, water and food back up. It runs after each save
and again at startup, because a profile already stored dead would otherwise
stay that way. `raid.heal` in config.json turns it off.

No death penalty is applied. Real Tarkov takes everything outside the secure
container; this build's client posts the inventory intact, so a death here
costs nothing, and that is left alone deliberately - there is no economy to
earn a stash back with.

The server now also says what a raid did, which is the part that was missing:

    raid over: items 47 -> 52 (+5), roubles +12400, xp +260
    raid over: revived, restored LeftLeg, healed LeftLeg, water, food

## Matchmaking cannot be emulated: the other side of it is a game server

Leaving **Enable OFFLINE mode** unticked was worth chasing to the end, because
the request was for the raid to start as though the server had matched the
player into it. It cannot, and the reason is not a missing endpoint.

The branch is in `MainApplication` (`:1490`):

    if (_localGame) { routine = _E00E(location, side, randomWeather); }
    else            { routine = _E00C(location, "...", groupId, matchingType, side); }

Both paths load the same scene through `_E00F`. They differ only in the
callback at the end of it: `_E012` (`:2294`) creates a `LocalGame`, while
`_E011` (`:1544`) does

    NetworkGame networkGame = NetworkGame._E000(...);
    NetworkGameSession session = NetworkGameSession._E000(networkGame, id);
    HostTopology topology = new HostTopology(_E443._E000(), 1);
    session._E001(topology, ipAddress, port);

a UNet connection to the address matchmaking hands back, guarded by
`ActiveProfileStatus.status == EProfileStatus.Busy`. The thing at that address
runs the raid: positions, hits, bots, loot, the lot. An HTTP server cannot
stand in for it, and writing one means implementing this build's raid protocol
from the client side up. That is a different project, not a missing route.

Three smaller findings fell out of looking:

- `/client/match/available` (`_E27A`, `-.cs:69621`) returns a plain `bool`, and
  the client reads `result.Succeed && result.Value`. Answering `data: null`
  left the player with nothing to read; this server now answers a definite
  `false`, so the client's own "no matchmaking" screen comes up at once instead
  of a wait that never ends.
- The group endpoints (`_E00E`, `-.cs:69644`) POST, then poll
  `/client/profile/status` until it reports `Busy` and reads `IpAddress` and
  `Port` off it. So the server really did drive raid entry - straight into the
  network game. Reporting `MatchWait` or `Busy` from `/client/profile/status`
  skips the menu entirely and goes there, which is a good reason not to.
- **The offline checkbox cannot be pre-ticked from the server, or from the
  config.** `MatchmakerOfflineRaid` never reads `ApplicationConfig`: the three
  toggles come up at whatever the prefab serialized, and its Next button writes
  `_localGame` and `_botsEnabled` from `isOn` on every press, overwriting what
  `applicationConfig.LocalGame` set at startup (`:1775`). The developer console
  can set `_localGame` (`ShowConsole`, `:2426`) and the offline screen then
  overwrites that too. Skipping the box means patching the assembly or the UI
  scene; it is not reachable over the wire. The toggle does stay ticked for the
  rest of the session once set, so it is one click per launch.

## The deploy screen that never goes away: one weapon, one missing node

The symptom was precise and that is what made it findable: after the deploy
countdown the loading screen stays up, but the player is clearly already in the
world - the HUD is drawn and the crouch indicator works.

The client log gives the whole thing away. One exception, inside the raid's own
start coroutine:

    NullReferenceException: Object reference not set to an instance of an object
      at EFT.Firearms. ()
      at EFT.Firearms. (ProceduralWeaponAnimation, ContainerCollectionView, Boolean, Transform)
      at EFT.Player+FirearmController.[FirearmController] (EFT.Player, Weapon)
      ...
      at EFT.Player.Proceed (Weapon weapon, ...)
      at EFT.Player.TryProceed (Item item, ...)
      at EFT.PlayerOwner. ()
      at EFT.GamePlayerOwner. ()
      at EFT.LocalGame. ()
      at EFT.LocalGame+.MoveNext ()
      at UnityEngine.SetupCoroutine.InvokeMoveNext (...)

followed by `Player.FixedUpdate` throwing out of `Animator:Update` on every
physics frame afterwards. The raid equips the primary weapon from inside the
coroutine that starts it, so a throw there does not merely fail to draw a gun -
it ends the coroutine. Everything after that step never runs, and taking the
deploy screen down is one of those steps. The player is left standing in a
finished world behind a screen that will never close, with a half-built
weapon controller grinding out an exception sixty times a second.

What throws is the first thing `Firearms._E1F2` does (`EFT/Firearms.cs:123`):

    this.m__E004 = _E5BB._E015(this.m__E00B, _E914._E000(53519));
    this.m__E00C = this.m__E004.localPosition;

`_E5BB._E015` is a recursive find-child-by-name that **returns null when
nothing matches** (`-.cs:63367`), and nothing checks. The node it wants is
where the spent case is spawned and thrown from - `m__E004` is handed to
`AmmoPoolObject`, and `m__E004.localPosition - m__E00C` (its travel since the
weapon was built) scales the ejection velocity three times further down, with
`ShellExtractionData` for the rest. The name is `shellport`.

**Exactly one weapon prefab in this build has no `shellport`.** The MR-43E-1C -
`weapon_izhmeh_mr43e-1c_12g`, `5580223e4bdc2d1c128b457f` - is a double-barrel,
and carries `shellport_0001` and `shellport_002` instead, one per barrel, and
numbered inconsistently at that. All 21 others have the plain name. So this is
a data bug in the alpha: that shotgun cannot be taken into a raid at all, and
no server can mend it. `npm run check-weapons` derives the list from the
prefabs rather than asserting it, the launcher says so before the player walks
into it, and the server warns at startup.

Two things that were nearly mistaken for the cause and are not:

- `Could not add item SKS Standard Rearsight to container slot mod_sight_rear in
  item Saiga 12ga ... Add method returned false` appears three times just
  before. The line above it is `Savage6`: it is a **bot** profile, loaded from
  the client's own Resources, and BSG shipped it with a rear sight the slot
  filter rejects. The mod is dropped and the bot is fine.
- The MR-133, the TT and the P226 have no `fireport` node either, which looked
  promising for a while - but those are exactly the weapons the bots built
  successfully in the same log. Bots go through a third-person path that never
  touches `ProceduralWeaponAnimation`. Only the player's own first-person draw
  reaches `Firearms._E1F2`.

### How the prefabs were read: the bundles are XOR 0x47

None of this needed a disassembler, only the bundle. The client's asset bundles
are XOR-encrypted with a single byte:

    12 29 2e 33 3e 01 14   ^ 0x47 = "UnityFS"

and the runs of 0x47 that pad the header are zero bytes, which is how the key
was read off a hex dump. Underneath is an ordinary Unity 5.3.6p5 bundle,
format 6, directory and data block compressed with LZ4HC (`flags` 0x43).
`tools/unbundle.ts` does the XOR, parses the header and decompresses the
blocks in forty lines of LZ4 and no dependency; GameObject and Transform names
inside the serialized file are 4-byte-length-prefixed, the same framing the
BotZone names were recovered with, so `--names` lists them without parsing the
type tree. Every bundle in the game is now readable, which is a good deal more
than this one bug needed.

## The alpha's watermark, and the one profile field nothing else reads

The build stamps the screen with the tester's identity and throws the label to
a new random position every two seconds, which is why it seems to be everywhere
(`EFT.UGUI/AlphaClientWatermark.cs`):

    _label.text = profile.AccountId + "\n" + profile.Info.Nickname + "\n"
                + DateTime.Now.ToString(...);

    private static Vector2 _E003(int height, int width, int h, int w) {
        System.Random random = new System.Random();
        ...  return new Vector2(num3, num4);     // re-rolled by a 2s coroutine
    }

Three lines: account id, nickname, clock. The third is `DateTime.Now` and no
server can touch it - the trailing `A12` is part of the format string.

The useful part is the first line. `Profile.AccountId` is the profile's `aid`
(`EFT/Profile.cs:193`, `[_E065("aid")]`), and a search of the whole decompiled
client finds **exactly two** references to it: the field itself and this label.
Nothing else in the build reads it. So `aid` is free text as far as this client
is concerned, and `npm run profile -- watermark` writes it along with the
nickname.

It also survives a raid by construction: `aid` is one of the identity fields
`src/raid.ts` deliberately leaves out of `SAVED_KEYS`, so the profile the
client posts at the end of a raid cannot overwrite it. The smoke test sends a
deliberately wrong `aid` through `/client/game/profile/save` to keep that true.

Incidentally this corrects the type: `aid` was declared `number` in
`src/types.ts` while both the client's DTO and every profile on disk have it
as a string.
