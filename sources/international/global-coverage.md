# Global postal-code source catalog for PostalCodes: research output

The inventory uses 248 unique ISO 3166-1 alpha-2 folders from 254 Wikipedia
table rows. Duplicate rows describe multiple postal-code formats for DE, PY,
PT and SG.

**Method and caveats**
- **Inventory source:** I pulled the wikitext of `https://en.wikipedia.org/wiki/List_of_postal_codes` and parsed 254 rows. I checked each "Postal codes in XXX" title through the MediaWiki API.
- **Link status:** In the flags below, `A` means the article exists, `R` means a red link or a missing article, and `O` means the link goes to another page (GB, US, UM and others).
- **ISO mapping:** The list's ISO column is itself ISO 3166-1 alpha-2, so the mapping comes straight from it. A few rows are not one-to-one:
  - DE, SG and PY each appear several times for different code lengths.
  - Some cells are malformed (Afghanistan's date leaked into the ISO cell, so AF is mapped by hand).
  - Kosovo is `XK`, which is user-assigned and not an official ISO code.
- **Verified live:**
  - GeoNames' `readme.txt` and its country list.
  - HTTP 200 for these hosts: `download.geonames.org/export/zip/`, `data.gov.uk`, `geoportal.statistics.gov.uk`, the data.gouv.fr "base officielle des codes postaux" dataset, `poste.it`, `correos.es`, `pocztapolska.pl`, `mti.gov.sg`, `post.japanpost.jp/zipcode/download.html`, `epost.go.kr`, `eircode.ie`, the ABS digital boundary page, `census.gov` cartographic boundaries, and `correios.com.br`.
  - The `statcan.gc.ca` boundary page returned 403, probably bot blocking.
  - `post.at` and `bpost.be` returned 404 for the guessed paths. `posti.fi` also returned 404 for my guessed path, so I give only its host.
- **Not verified live:** Everything else in the per-country source rows comes from my own knowledge of these publishers and is unverified (confidence M or L). The per-country search-query column holds the query to run. I did not run those searches, except the GeoNames check above. A full per-country web verification of about 250 entries is too large for one bounded pass. I stopped after the inventory and the high-confidence recommendations.
- **Licensing:** Nothing here is legal advice. Treat every "licence" cell as a note to re-check against the publisher's current terms.

## 1. Folder scheme and classification rules

```
sources/international/
  global-coverage.md        (this file)
  geonames/                 (global fallback, CC BY 4.0)
europe/{north,south,central,east,west,international}/{iso2}
americas/{north,central,south}/{iso2}
asia/{iso2}   africa/{iso2}   oceania/{iso2}   international/{aq,tf,...}
```

- **Continent placement:** I used the UN geoscheme loosely, and the placements marked "ambiguous" below are judgment calls.
- **Europe sub-regions:** Because the user asked for six folders, I assigned the sub-regions as follows:
  - **north:** the Nordic and Baltic states, plus GB, IE, GG, JE and IM, which follow the UN scheme.
  - **west:** BE, FR, LU, MC and NL.
  - **central:** AT, CH, CZ, DE, LI, PL, SK, SI and HU.
  - **south:** the Iberian, Italian and Balkan states.
  - **east:** BG, RO, MD, UA, BY and RU.
  - **international:** anything pan-European, such as a EuroGeographics or Eurostat-wide dataset.
- **Caucasus and Cyprus:** AM, AZ, GE and CY are placed under `asia/`, following the UN scheme and the UPU region. Cyprus is also an EU member, so you may prefer `europe/south/cy`. This is ambiguous.
- **Turkey:** `asia/tr` is ambiguous, because the postal operator PTT is a member of the European postal bloc.
- **Russia:** `europe/east/ru` is a transcontinental choice.
- **Overseas territories:** each goes under its geographic continent, not under its sovereign state. Examples: `GF` under americas/south, `RE` and `YT` under africa, `PF`, `NC` and `WF` under oceania.
- **Combined code ranges:** US territories (AS, GU, MH, FM, MP, PW, PR, VI, UM) use US ZIP codes, so they share a source with US. The French DOM-TOMs use the French La Poste base, with the 97xxx/98xxx prefixes.
- **Territories under another system:** Ã…land shares the Finnish system (22xxx), SJ shares the Norwegian one, and the Crown dependencies share the UK PAF format. Cases like these may need a parent-country dataset filtered by prefix.

## 2. Cross-cutting findings

1. **Global fallback: GeoNames postal codes.**
   - **URL:** `https://download.geonames.org/export/zip/` (`allCountries.zip` and `{ISO}.zip`).
   - **Format:** tab-delimited UTF-8 text.
   - **Licence:** CC BY 4.0, and attribution is required.
   - **Coverage:** about 120 countries. The directory listing I fetched includes: AD, AE, AI, AL, AM, AR, AS, AT, AU, AX, AZ, BD, BE, BG, BM, BR, BY, CA, CC, CH, CL, CN, CO, CR, CX, CY, CZ, DE, DK, DO, DZ, EC, EE, ES, FI, FK, FM, FO, FR, GB, GF, GG, GI, GL, GP, GS, GT, GU, HK, HM, HN, HR, HT, HU, ID, IE, IM, IN, IO, IS, IT, JE, JP, KE, KR, LI, LK, LT, LU, LV, MA, MC, MD, MH, MK, MN, MO, MP, MQ, MT, MW, MX, MY, NC, NF, NL, NO, NR, NU, NZ, PA, PE, PF, PH, PK, PL, PM, PN, PR, PT, PW, PY, RE, RO, RS, RU, SE, SG, SI, SJ, SK, SM, TC, TH, TR, UA, US, UY, VA, VI, VN, WF, WS, YT, ZA.
   - **Caveats:** the readme gives these limits.
     - Chile, China, Ireland, Malta and Argentina are truncated "for copyright reasons". The truncation is not the same everywhere:
       - Chile: first digits only.
       - China: only codes ending in 00.
       - Ireland: routing key (first letters) only.
       - Malta: first letters only.
       - Argentina: first 5 positions only.
     - Brazil has only major codes (the `-000` codes plus the major code per municipality).
     - Coordinates are algorithmic estimates.
     - CA, NL and GB are first-part only in `allCountries.zip`. The `_full` files exist for those three.
     - **UK `GB_full`:** this file contains Royal Mail data under Royal Mail's copyright and database right. The CC BY grant is therefore doubtful for it. Flag this as a legal risk.
   - **Confidence:** H for existence and licence text, M for per-country completeness.
   - **Search query:** `geonames postal codes download readme`.
2. **UPU postal-code resource:** the UPU "Postal Addressing Systems" database at `https://www.upu.int` holds format metadata for each country, not code lists. Use it only to confirm formats. Confidence M, not fetched.
3. **Most national postcode databases are commercial or restricted.** Examples are the UK PAF (Royal Mail), Canada Post, Australia Post's PAF and others. For these countries the practical open route is boundary or area data from the statistics agency, which gives area-only coverage. Examples are the ABS POA and Statistics Canada FSA.
4. **Wikipedia's "no codes" rows:** these are the countries Wikipedia marks as having no postal-code system. They need no source, only a recorded "no system" entry. Details are in section 5.

## 3. Inventory and source recommendations (countries with codes)

**Column key:**
- **Wiki** is the article flag from section 0 (A, R or O).
- **Gran.** is the granularity: U = unit or delivery-point level, S = street or locality level, A = area or district only, X = sector.
- **Conf.** is confidence in the recommended source: H, M or L.
- "GN" means GeoNames, with the licence in section 2.

### 3.1 Europe

| ISO | Territory | Folder | Wiki | Primary source (access) | Gran. | Licence / note | Conf. | Search query |
|---|---|---|---|---|---|---|---|---|
| AX | Ã…land | europe/north/ax | R | Posti postal code dataset (`posti.fi`), filter 22xxx; GN AX | S | Posti CSV is free for use, terms to confirm | M | `Posti postinumerotiedosto avoin data` |
| AD | Andorra | europe/south/ad | A | GN AD; Andorra Post (`correus.ad`) | A (parish) | GN CC BY | M | `Andorra codi postal parrÃ²quia llista` |
| AL | Albania | europe/south/al | A | GN AL; Posta Shqiptare (`postashqiptare.al`) | A | GN CC BY | M | `Albania postal codes list Posta Shqiptare` |
| AT | Austria | europe/central/at | A | Ã–sterreichische Post (`post.at`, 404 on guessed path), Statistik Austria Gemeinde/PLZ list; GN AT | S | Post's PLZ list is free to download, terms unverified | M | `Ã–sterreichische Post PLZ Verzeichnis Download` |
| BE | Belgium | europe/west/be | A | bpost postal-code CSV (`bpost.be`, 404 on guessed path); GN BE | S (municipality) | bpost publishes free reference file, terms unverified | M | `bpost postcodes belgique csv open data` |
| BA | Bosnia and Herzegovina | europe/south/ba | A | BH PoÅ¡ta (`posta.ba`); no GN | S | unknown | L | `BH PoÅ¡ta poÅ¡tanski brojevi spisak` |
| BG | Bulgaria | europe/east/bg | A | Bulgarian Posts (`bgpost.bg`); GN BG | S | GN CC BY | M | `Ð‘ÑŠÐ»Ð³Ð°Ñ€ÑÐºÐ¸ Ð¿Ð¾Ñ‰Ð¸ Ð¿Ð¾Ñ‰ÐµÐ½ÑÐºÐ¸ ÐºÐ¾Ð´Ð¾Ð²Ðµ ÑÐ¿Ð¸ÑÑŠÐº` |
| HR | Croatia | europe/south/hr | A | HP Hrvatska poÅ¡ta (`posta.hr`); GN HR | S | GN CC BY | M | `Hrvatska poÅ¡ta popis poÅ¡tanskih brojeva` |
| CY | Cyprus | asia/cy (see ambiguity) | A | Cyprus Post (`cypruspost.post`); GN CY | S | GN CC BY | M | `Cyprus Post postal codes list` |
| CZ | Czechia | europe/central/cz | A | ÄŒeskÃ¡ poÅ¡ta "BalÃ­kovna/RUIAN" open dataset (`ceskaposta.cz`); RÃšIAN via ÄŒÃšZK (`ruian.cuzk.cz`) | S, U (via RUIAN) | RÃšIAN is open data under CC BY 4.0 per ÄŒÃšZK, to confirm | M | `RÃšIAN PSÄŒ otevÅ™enÃ¡ data ÄŒÃšZK` |
| DK | Denmark | europe/north/dk | A | DAWA (`dawa.dk`), Danish Agency for Data Supply; the API returns postnumre | S | Open data, free, licence terms on dawa.dk | M | `DAWA postnumre API Danmarks Adresser` |
| EE | Estonia | europe/north/ee | R | Omniva/Eesti Post (`omniva.ee`) and Maa-amet ADS (`xgis.maaamet.ee`) address system | U (ADS) | Maa-amet data is open | M | `Maa-amet aadressiandmete sÃ¼steem sihtnumber` |
| FO | Faroe Islands | europe/north/fo | A | Postverk FÃ¸roya (`postverk.fo`); GN FO | S | GN CC BY | M | `Faroe Islands postal codes list Postverk` |
| FI | Finland | europe/north/fi | A | Posti postal code file (`posti.fi`); Statistics Finland postal-code area boundaries (`stat.fi`) | S, A (areas) | Statistics Finland boundaries CC BY 4.0, to confirm | M | `Tilastokeskus postinumeroalueet paikkatietoaineisto` |
| FR | France | europe/west/fr | A | `https://www.data.gouv.fr/fr/datasets/base-officielle-des-codes-postaux/` (HTTP 200); La Poste dataset on the same portal; BAN (`adresse.data.gouv.fr`) | S (commune), U (BAN) | Licence Ouverte / ODbL on the La Poste dataset, to confirm | H | `base officielle des codes postaux La Poste data.gouv` |
| DE | Germany | europe/central/de | A | Deutsche Post has no free official list; open route is OSM-derived or the federal geodata portal; GN DE | S | OSM data is ODbL; GN CC BY | M | `Deutschland Postleitzahlen Open Data Gebiete` |
| GI | Gibraltar | europe/south/gi | A | Gibraltar Post (`royalgibraltar.post`) single code GX11 1AA; GN GI | single | n/a | H | `Gibraltar postcode GX11 1AA` |
| GR | Greece | europe/south/gr | A | ELTA (`elta.gr`) and ELSTAT; no GN | S | unknown | L | `Î•Î›Î¤Î‘ Ï„Î±Ï‡Ï…Î´ÏÎ¿Î¼Î¹ÎºÎ¿Î¯ ÎºÏŽÎ´Î¹ÎºÎµÏ‚ Î»Î¯ÏƒÏ„Î±` |
| GG | Guernsey | europe/north/gg | O | Guernsey Post (`guernseypost.com`); GN GG | U | UK PAF format; GN GG | M | `Guernsey postcodes list GY` |
| HU | Hungary | europe/central/hu | A | Magyar Posta (`posta.hu`) irÃ¡nyÃ­tÃ³szÃ¡m list; GN HU | S | GN CC BY | M | `Magyar Posta irÃ¡nyÃ­tÃ³szÃ¡m tÃ¶rzs letÃ¶ltÃ©s` |
| IS | Iceland | europe/north/is | A | ÃslandspÃ³stur/PÃ³sturinn (`postur.is`) and Registers Iceland HMS (`hms.is`); GN IS | S | HMS data open | M | `PÃ³sturinn pÃ³stnÃºmeraskrÃ¡ opin gÃ¶gn` |
| IE | Ireland | europe/north/ie | A | Eircode (`eircode.ie`, HTTP 200): commercial licensed database. Open fallback: Eircode routing keys via GN IE (routing keys only) | U (licensed), A (routing key) | Full Eircode is a paid licence; do not redistribute | H | `Eircode database licence routing key open data` |
| IM | Isle of Man | europe/north/im | O | Isle of Man Post Office; GN IM | U | UK PAF format; GN IM | M | `Isle of Man postcodes IM list` |
| IT | Italy | europe/south/it | A | Poste Italiane (`poste.it`, HTTP 200) CAP; ISTAT comuni list; GN IT | S | ISTAT is CC BY 4.0, to confirm | M | `Poste Italiane CAP elenco ISTAT comuni open data` |
| XK | Kosovo | europe/south/xk | A | Posta e KosovÃ«s (`postakosoves.com`); no GN | S | unknown | L | `Posta e KosovÃ«s kodet postare lista` |
| LV | Latvia | europe/north/lv | A | Latvijas Pasts (`pasts.lv`) and VARIS (`data.gov.lv`) address register | U (VARIS) | Open data | M | `data.gov.lv pasta indeksi VARIS` |
| LI | Liechtenstein | europe/central/li | A | Liechtensteinische Post; share Swiss data (`post.ch` PLZ) | S | see CH | M | `Liechtenstein Postleitzahlen 9485` |
| LT | Lithuania | europe/north/lt | A | Lietuvos paÅ¡tas (`post.lt`) and RegistrÅ³ centras address register | U (register) | Open data via `data.gov.lt` | M | `Lietuvos paÅ¡to kodai atviri duomenys` |
| LU | Luxembourg | europe/west/lu | A | POST Luxembourg and `data.public.lu` code postal dataset; GN LU | S | Luxembourg open data portal, licence per dataset | M | `data.public.lu codes postaux` |
| MT | Malta | europe/south/mt | A | MaltaPost (`maltapost.com`); GN MT (first letters only) | U (licensed) | full list is MaltaPost proprietary | M | `MaltaPost postcode finder database licence` |
| MD | Moldova | europe/east/md | A | PoÈ™ta Moldovei (`posta.md`); GN MD | S | GN CC BY | M | `PoÈ™ta Moldovei coduri poÈ™tale` |
| MC | Monaco | europe/west/mc | A | La Poste Monaco; single code range 980xx; GN MC | A | n/a | H | `Monaco code postal 98000` |
| ME | Montenegro | europe/south/me | R | PoÅ¡ta Crne Gore (`posta.me`); no GN | S | unknown | L | `PoÅ¡ta Crne Gore poÅ¡tanski brojevi` |
| NL | Netherlands | europe/west/nl | A | PDOK BAG addresses (`pdok.nl`), CC0; GN NL (4-digit only, plus `_full`) | U | BAG is open data (CC0 per PDOK, to confirm); postcode areas from CBS | H | `PDOK BAG postcode huisnummer download CC0` |
| MK | North Macedonia | europe/south/mk | A | PoÅ¡ta na Severna Makedonija (`posta.com.mk`); GN MK | S | GN CC BY | M | `ÐŸÐ¾ÑˆÑ‚Ð° Ð½Ð° ÐœÐ°ÐºÐµÐ´Ð¾Ð½Ð¸Ñ˜Ð° Ð¿Ð¾ÑˆÑ‚ÐµÐ½ÑÐºÐ¸ ÐºÐ¾Ð´Ð¾Ð²Ð¸` |
| NO | Norway | europe/north/no | A | Posten Norge (`posten.no`) Postnummerregister, free file (CSV/ISO 8859); Kartverket | S, A | Posten free with terms, to confirm | H | `Posten postnummerregister last ned` |
| PL | Poland | europe/central/pl | A | Poczta Polska (`pocztapolska.pl`, HTTP 200) PNA (Krajowy Rejestr Adresowy); GUGiK/TERYT | U (PNA), S | PNA is a paid licence; TERYT is open | H | `Poczta Polska PNA baza kodÃ³w pocztowych licencja` |
| PT | Portugal | europe/south/pt | A | CTT (`ctt.pt`) codigos postais, a paid licence; GN PT; Geoapi open source | U (CTT), S | CTT PT7 dataset licensed; do not redistribute | M | `CTT cÃ³digos postais base de dados licenÃ§a` |
| RO | Romania | europe/east/ro | A | PoÈ™ta RomÃ¢nÄƒ (`posta-romana.ro`); GN RO; INS | S | GN CC BY | M | `PoÈ™ta RomÃ¢nÄƒ coduri poÈ™tale bazÄƒ de date` |
| RU | Russia | europe/east/ru | A | Russian Post (`pochta.ru`) postal index lists; GN RU | U | GN CC BY | M | `ÐŸÐ¾Ñ‡Ñ‚Ð° Ð Ð¾ÑÑÐ¸Ð¸ ÑÐ¿Ñ€Ð°Ð²Ð¾Ñ‡Ð½Ð¸Ðº Ð¿Ð¾Ñ‡Ñ‚Ð¾Ð²Ñ‹Ñ… Ð¸Ð½Ð´ÐµÐºÑÐ¾Ð²` |
| SM | San Marino | europe/south/sm | A | Poste San Marino; code 47890-47899; GN SM | A | n/a | H | `San Marino CAP 47890` |
| RS | Serbia | europe/south/rs | A | PoÅ¡ta Srbije (`posta.rs`); GN RS | S | GN CC BY | M | `PoÅ¡ta Srbije poÅ¡tanski brojevi` |
| SK | Slovakia | europe/central/sk | A | SlovenskÃ¡ poÅ¡ta (`posta.sk`) PSÄŒ list; GN SK | S | GN CC BY | M | `SlovenskÃ¡ poÅ¡ta zoznam PSÄŒ` |
| SI | Slovenia | europe/central/si | A | PoÅ¡ta Slovenije (`posta.si`) plus GURS RPE register; GN SI | U (RPE), S | RPE is open data (`e-prostor.gov.si`) | M | `PoÅ¡ta Slovenije poÅ¡tne Å¡tevilke seznam GURS RPE` |
| ES | Spain | europe/south/es | A | Correos (`correos.es`, HTTP 200): no free official full dataset (the code-to-street file is a paid product). Open fallback: INE / CNIG; GN ES | S, A | Do not scrape Correos. GN is CC BY | M | `Correos cÃ³digos postales datos abiertos CNIG` |
| SJ | Svalbard and Jan Mayen | europe/north/sj | O | Norwegian Posten; Svalbard codes 9170-9178; GN SJ | S | see NO | M | `Svalbard postnummer 9170` |
| SE | Sweden | europe/north/se | A | PostNord (`postnord.se`, 403 to my probe); LantmÃ¤teriet open address data; GN SE | U, S | PostNord's list is a paid product; LantmÃ¤teriet partly open | M | `PostNord postnummerregister licens Ã¶ppna data` |
| CH | Switzerland | europe/central/ch | A | Swiss Post "Match" PLZ file (`post.ch`) and opendata.swiss PLZ dataset; GN CH | S | Swiss Post publishes a free PLZ directory with terms, to confirm | M | `opendata.swiss PLZ Verzeichnis Post` |
| UA | Ukraine | europe/east/ua | A | Ukrposhta (`ukrposhta.ua`) address classifier; GN UA | S | GN CC BY | M | `Ð£ÐºÑ€Ð¿Ð¾ÑˆÑ‚Ð° Ð¿Ð¾ÑˆÑ‚Ð¾Ð²Ñ– Ñ–Ð½Ð´ÐµÐºÑÐ¸ Ð±Ð°Ð·Ð°` |
| GB | United Kingdom | europe/north/gb | O | Royal Mail PAF is paid. Open fallback: ONS Postcode Directory (`geoportal.statistics.gov.uk`, HTTP 200) and `data.gov.uk` (HTTP 200); Code-Point Open (Ordnance Survey) | U (ONSPD, Code-Point Open) | ONSPD under OGL v3 with Royal Mail and OS caveats; contains Royal Mail data, so check the notice | H | `ONS Postcode Directory download licence Royal Mail` |
| VA | Vatican City | europe/south/va | A | Vatican Post; code 00120 | single | n/a | H | `Vatican City postal code 00120` |
| BY | Belarus | europe/east/by | R | Belpochta (`belpost.by`); GN BY | S | GN CC BY | M | `Ð‘ÐµÐ»Ð¿Ð¾Ñ‡Ñ‚Ð° Ð¿Ð¾Ñ‡Ñ‚Ð¾Ð²Ñ‹Ðµ Ð¸Ð½Ð´ÐµÐºÑÑ‹ ÑÐ¿Ñ€Ð°Ð²Ð¾Ñ‡Ð½Ð¸Ðº` |

### 3.2 Asia

| ISO | Territory | Folder | Wiki | Primary source | Gran. | Licence / note | Conf. | Search query |
|---|---|---|---|---|---|---|---|---|
| AF | Afghanistan | asia/af | A | Afghan Post; no GN; only a format description | A | unknown | L | `Afghanistan postal codes list Afghan Post` |
| AM | Armenia | asia/am | A | HayPost (`haypost.am`); GN AM | S | GN CC BY | M | `HayPost postal codes Armenia list` |
| AZ | Azerbaijan | asia/az | A | AzerpoÃ§t (`azerpost.az`); GN AZ | S | GN CC BY | M | `AzÉ™rpoÃ§t poÃ§t indekslÉ™ri siyahÄ±` |
| BH | Bahrain | asia/bh | R | Bahrain Post; no GN | A | unknown | L | `Bahrain postal code format NNN NNNN list` |
| BD | Bangladesh | asia/bd | O | Bangladesh Post Office (`bdpost.gov.bd`); GN BD | S | GN CC BY | M | `Bangladesh Post postcode list` |
| BT | Bhutan | asia/bt | A | Bhutan Post; GN missing | S | unknown | L | `Bhutan Post postal code list` |
| BN | Brunei | asia/bn | A | Brunei Postal Services; no GN | S | unknown | L | `Brunei postcode list Postal Services` |
| KH | Cambodia | asia/kh | R | Cambodia Post; no GN | A | unknown | L | `Cambodia postal codes list` |
| CN | China | asia/cn | A | China Post (`chinapost.com.cn`); NBS administrative codes; GN CN (only codes ending 00) | S | Full China Post code list is restricted. GN partial | M | `ä¸­å›½é‚®æ”¿ç¼–ç  æŸ¥è¯¢ æ•°æ®` |
| GE | Georgia | asia/ge | R | Georgian Post (`gpost.ge`); GN missing | S | unknown | L | `Georgian Post postal codes list` |
| HK | Hong Kong | asia/hk | A | No postal code system | none | see section 5; GN lists HK | H | `Hong Kong postal code system` |
| IN | India | asia/in | A | India Post PIN directory on `data.gov.in` (All India Pincode Directory); GN IN | S | OGD India licence (GODL-India), to confirm | H | `data.gov.in all India pincode directory` |
| ID | Indonesia | asia/id | A | Pos Indonesia (`posindonesia.co.id`); GN ID; BPS | S | GN CC BY | M | `Pos Indonesia kode pos database` |
| IR | Iran | asia/ir | A | Iran Post (`post.ir`) | U | the national postcode lookup is a service, not a download | L | `Iran Post postal code database` |
| IQ | Iraq | asia/iq | A | Iraq Post; no GN | A | unknown | L | `Iraq postal codes list` |
| IL | Israel | asia/il | A | Israel Post (`israelpost.co.il`) zip-code finder; GN missing | U | the finder is a web service; ToS to review | M | `Israel Post zip code database download` |
| JP | Japan | asia/jp | A | Japan Post `https://www.post.japanpost.jp/zipcode/download.html` (HTTP 200); GN JP | U, S | Free CSV, Japan Post terms say free use; verify | H | `éƒµä¾¿ç•ªå·ãƒ‡ãƒ¼ã‚¿ãƒ€ã‚¦ãƒ³ãƒ­ãƒ¼ãƒ‰ æ—¥æœ¬éƒµä¾¿` |
| JO | Jordan | asia/jo | R | Jordan Post; GN missing | S | unknown | L | `Jordan Post postal code list` |
| KZ | Kazakhstan | asia/kz | R | Kazpost (`post.kz`); GN missing | U | unknown | L | `ÐšÐ°Ð·Ð¿Ð¾Ñ‡Ñ‚Ð° Ð¿Ð¾Ñ‡Ñ‚Ð¾Ð²Ñ‹Ðµ Ð¸Ð½Ð´ÐµÐºÑÑ‹ ÑÐ¿Ð¸ÑÐ¾Ðº` |
| KP | North Korea | asia/kp | R | No code system | none | see section 5 | M | n/a |
| KR | South Korea | asia/kr | A | Korea Post (`epost.go.kr`, HTTP 200) road-name zip code DB; juso.go.kr; GN KR | U | Korea Post provides a free zip-code database download with terms; verify | H | `ìš°íŽ¸ë²ˆí˜¸ DB ë‹¤ìš´ë¡œë“œ ìš°ì²´êµ­ ë„ë¡œëª…ì£¼ì†Œ` |
| KW | Kuwait | asia/kw | R | Kuwait Post; GN missing | S | unknown | L | `Kuwait postal code list` |
| KG | Kyrgyzstan | asia/kg | R | Kyrgyz Post; GN missing | S | unknown | L | `Kyrgyz Post postal indexes list` |
| LA | Laos | asia/la | R | Lao Post; GN missing | S | unknown | L | `Lao postal codes list` |
| LB | Lebanon | asia/lb | R | Liban Post; GN missing | S | unknown | L | `Liban Post postal codes` |
| MO | Macau | asia/mo | R | No postal code system | none | GN lists MO, treat as unverified | M | `Macau postal code` |
| MY | Malaysia | asia/my | A | Pos Malaysia (`pos.com.my`); GN MY | S | GN CC BY | M | `Pos Malaysia poskod senarai` |
| MV | Maldives | asia/mv | R | Maldives Post; GN missing | S | unknown | L | `Maldives postal codes list` |
| MN | Mongolia | asia/mn | R | Mongol Post; GN MN | S | GN CC BY | M | `Mongol Post postal codes list` |
| MM | Myanmar | asia/mm | A | Myanma Posts; no GN | S | unknown | L | `Myanmar postal codes list` |
| NP | Nepal | asia/np | O | Nepal Post; GN missing | S | unknown | L | `Nepal postal codes list` |
| OM | Oman | asia/om | R | Oman Post; GN missing | A | unknown | L | `Oman Post postal codes` |
| PK | Pakistan | asia/pk | O | Pakistan Post (`pakpost.gov.pk`); GN PK | S | GN CC BY | M | `Pakistan Post postal codes list` |
| PS | Palestine | asia/ps | R | Palestine Post; GN missing | A | unknown | L | `Palestine postal codes` |
| PH | Philippines | asia/ph | A | PHLPost (`phlpost.gov.ph`); GN PH | S | GN CC BY | M | `PHLPost zip codes list` |
| QA | Qatar | asia/qa | R | no code system | none | see section 5 | M | n/a |
| SA | Saudi Arabia | asia/sa | A | Saudi Post / SPL National Address (`splonline.com.sa`); no GN | U | the national address is an API, licensed | M | `SPL national address postal code API` |
| SG | Singapore | asia/sg | A | Singapore Post (`singpost.com`); data.gov.sg / OneMap; GN SG | U | data.gov.sg Singapore Open Data Licence, verify; `mti.gov.sg` returned 200 | M | `OneMap SG postal code open data` |
| LK | Sri Lanka | asia/lk | A | Sri Lanka Post; GN LK | S | GN CC BY | M | `Sri Lanka Post postal codes list` |
| SY | Syria | asia/sy | R | no code system | none | see section 5 | M | n/a |
| TW | Taiwan | asia/tw | A | Chunghwa Post (`post.gov.tw`) 3+2/3+3 zip files; data.gov.tw | S, U | Open data on data.gov.tw, check licence | M | `ä¸­è¯éƒµæ”¿ éƒµéžå€è™Ÿ è³‡æ–™ä¸‹è¼‰ æ”¿åºœè³‡æ–™é–‹æ”¾å¹³è‡º` |
| TJ | Tajikistan | asia/tj | R | Tajik Post; GN missing | S | unknown | L | `Tajik postal codes list` |
| TH | Thailand | asia/th | A | Thailand Post (`thailandpost.com`); GN TH | S | GN CC BY | M | `Thailand Post à¸£à¸«à¸±à¸ªà¹„à¸›à¸£à¸©à¸“à¸µà¸¢à¹Œ à¸‚à¹‰à¸­à¸¡à¸¹à¸¥` |
| TL | Timor-Leste | asia/tl | R | no code system | none | see section 5 | M | n/a |
| TR | TÃ¼rkiye | asia/tr | A | PTT (`ptt.gov.tr`) posta kodu; GN TR | S | GN CC BY | M | `PTT posta kodu listesi` |
| TM | Turkmenistan | asia/tm | R | Turkmenpost; GN missing | S | unknown | L | `Turkmenistan postal codes list` |
| AE | United Arab Emirates | asia/ae | R | no code system (GN lists AE, treat as unverified) | none | see section 5 | M | n/a |
| UZ | Uzbekistan | asia/uz | R | O'zbekiston Pochtasi; GN missing | S | unknown | L | `Uzbekistan postal codes list` |
| VN | Vietnam | asia/vn | A | VNPost (`vnpost.vn`) mÃ£ bÆ°u chÃ­nh; GN VN | S, U | GN CC BY | M | `VNPost mÃ£ bÆ°u chÃ­nh quá»‘c gia danh sÃ¡ch` |
| YE | Yemen | asia/ye | R | no code system | none | see section 5 | M | n/a |
| IO | British Indian Ocean Territory | asia/io | R | UK format `BBND 1ZZ`; GN IO | single | n/a | H | `BIOT postcode BBND 1ZZ` |
| CX | Christmas Island | asia/cx | R | Australia Post, uses AU 6798; GN CX | A | see AU | M | `Christmas Island postcode 6798` |
| CC | Cocos (Keeling) Islands | asia/cc | R | Australia Post, uses AU 6799; GN CC | A | see AU | M | `Cocos Islands postcode 6799` |

### 3.3 Africa

| ISO | Territory | Folder | Wiki | Primary source | Gran. | Licence / note | Conf. | Search query |
|---|---|---|---|---|---|---|---|---|
| DZ | Algeria | africa/dz | A | AlgÃ©rie Poste; GN DZ | S | GN CC BY | M | `AlgÃ©rie Poste code postal liste` |
| CV | Cape Verde | africa/cv | R | Correios de Cabo Verde; GN missing | S | unknown | L | `Cabo Verde cÃ³digo postal lista` |
| EG | Egypt | africa/eg | R | Egypt Post (`egyptpost.gov.eg`); GN missing | S | unknown | L | `Egypt Post postal codes list` |
| SZ | Eswatini | africa/sz | A | Eswatini Post; GN missing | A | unknown | L | `Eswatini Post postal codes` |
| ET | Ethiopia | africa/et | R | Ethiopian Postal Service; GN missing | S | unknown | L | `Ethiopia postal codes list` |
| GH | Ghana | africa/gh | A | GhanaPostGPS (`ghanapostgps.com`) | U | Licensed API | M | `GhanaPostGPS digital address API licence` |
| GN | Guinea | africa/gn | R | Guinea Post; GN missing | A | unknown | L | `Guinea postal codes` |
| GW | Guinea-Bissau | africa/gw | R | Correios GuinÃ©-Bissau; GN missing | A | unknown | L | `GuinÃ©-Bissau cÃ³digo postal` |
| KE | Kenya | africa/ke | R | Posta Kenya; GN KE | S | GN CC BY | M | `Posta Kenya postal codes list` |
| LS | Lesotho | africa/ls | R | Lesotho Post; GN missing | A | unknown | L | `Lesotho postal codes list` |
| LR | Liberia | africa/lr | R | Liberia Postal Service; GN missing | A | unknown | L | `Liberia postal codes` |
| MG | Madagascar | africa/mg | R | Paositra Malagasy; GN missing | S | unknown | L | `Madagascar code postal liste` |
| MW | Malawi | africa/mw | R | Malawi Post; GN MW | S | GN CC BY | M | `Malawi Post postal codes` |
| MU | Mauritius | africa/mu | A | Mauritius Post (`mauritiuspost.mu`); GN missing | S | unknown | L | `Mauritius Post postcodes list` |
| MA | Morocco | africa/ma | R | Barid Al-Maghrib; GN MA | S | GN CC BY | M | `Barid Al-Maghrib code postal liste` |
| MZ | Mozambique | africa/mz | R | Correios de MoÃ§ambique; GN missing | S | unknown | L | `MoÃ§ambique cÃ³digo postal lista` |
| NA | Namibia | africa/na | A | NamPost; GN missing | S | unknown | L | `NamPost postal codes` |
| NE | Niger | africa/ne | R | Niger Poste; GN missing | A | unknown | L | `Niger code postal` |
| NG | Nigeria | africa/ng | A | NIPOST postcode (`nipost.gov.ng`); GN missing | S | unknown | L | `NIPOST postcode list` |
| SN | Senegal | africa/sn | R | La Poste SÃ©nÃ©gal; GN missing | S | unknown | L | `SÃ©nÃ©gal code postal liste` |
| SO | Somalia | africa/so | R | Somali Post; GN missing | A | unknown | L | `Somalia postal codes` |
| ZA | South Africa | africa/za | A | SAPO postal code lookup (`postoffice.co.za`); GN ZA | S | GN CC BY; official data restricted | M | `South African Post Office postal code list` |
| SD | Sudan | africa/sd | R | Sudan Post; GN missing | S | unknown | L | `Sudan postal codes` |
| TZ | Tanzania | africa/tz | R | Tanzania Posts; GN missing | S | unknown | L | `Tanzania postcode list` |
| TN | Tunisia | africa/tn | A | La Poste Tunisienne (`poste.tn`); GN missing | S | unknown | L | `La Poste Tunisienne code postal liste` |
| ZM | Zambia | africa/zm | R | Zampost; GN missing | S | unknown | L | `Zambia postal codes` |
| SH | Saint Helena | africa/sh | R | UK format `STHL 1ZZ`-style; official source unknown | single | n/a | L | `Saint Helena postcode format` |
| RE | RÃ©union | africa/re | A | La Poste base, 974xx; GN RE | S | see FR | H | see FR |
| YT | Mayotte | africa/yt | A | La Poste base, 976xx; GN YT | S | see FR | H | see FR |

### 3.4 Americas

| ISO | Territory | Folder | Wiki | Primary source | Gran. | Licence / note | Conf. | Search query |
|---|---|---|---|---|---|---|---|---|
| AI | Anguilla | americas/north/ai | R | Anguilla Postal Service (`AI-2640`) | single | n/a | H | `Anguilla postcode AI-2640` |
| AG | Antigua and Barbuda | americas/north/ag | R | no code system | none | see section 5 | M | n/a |
| AR | Argentina | americas/south/ar | A | Correo Argentino (`correoargentino.com.ar`) CPA; GN AR (first 5 positions only) | A (CP), U (CPA) | Full CPA data is licensed | M | `Correo Argentino CPA base de datos licencia` |
| AW | Aruba | americas/north/aw | R | no code system | none | see section 5 | M | n/a |
| BS | Bahamas | americas/north/bs | R | no code system | none | see section 5 | M | n/a |
| BB | Barbados | americas/north/bb | A | Barbados Postal Service; no GN | S | unknown | L | `Barbados Postal Service postcode list` |
| BZ | Belize | americas/central/bz | R | no code system | none | see section 5 | M | n/a |
| BM | Bermuda | americas/north/bm | A | Bermuda Post Office; GN BM | S | GN CC BY | M | `Bermuda postal codes list` |
| BO | Bolivia | americas/south/bo | R | no code system | none | see section 5 | M | n/a |
| BQ | Caribbean Netherlands | americas/north/bq | R | no code system | none | see section 5 | M | n/a |
| BR | Brazil | americas/south/br | A | Correios CEP (DNE) via `correios.com.br` (HTTP 200); IBGE | U (DNE), A | DNE is a paid licence; IBGE is open. GN only covers major codes | M | `Correios DNE base de CEP licenÃ§a` |
| VG | British Virgin Islands | americas/north/vg | A | BVI Postal Service; format VGNNNN | S | n/a | L | `BVI postal codes VG1110` |
| CA | Canada | americas/north/ca | A | Canada Post (`canadapost.ca`) PCCF/postal database is commercial. Open fallback: Statistics Canada FSA boundaries (`www12.statcan.gc.ca`, 403 to my probe); GN CA, first part only | A (FSA), U (paid) | Statistics Canada Open Licence for FSA boundaries; do not scrape Canada Post | H | `Statistics Canada forward sortation area boundary file` |
| KY | Cayman Islands | americas/north/ky | A | Cayman Islands Postal Service; no GN | S | unknown | L | `Cayman Islands postal codes KY1` |
| CL | Chile | americas/south/cl | A | Correos de Chile (`correos.cl`); GN CL (first digits only) | S | full data restricted | M | `Correos de Chile cÃ³digos postales base` |
| CO | Colombia | americas/south/co | A | 4-72 (`4-72.com.co`) codigo postal; GN CO | S | GN CC BY | M | `4-72 cÃ³digo postal Colombia lista` |
| CR | Costa Rica | americas/central/cr | A | Correos de Costa Rica; GN CR | S | GN CC BY | M | `Correos de Costa Rica cÃ³digo postal lista` |
| CU | Cuba | americas/north/cu | R | Correos de Cuba; GN missing | S | unknown | L | `Cuba cÃ³digo postal lista` |
| DM | Dominica | americas/north/dm | R | no code system | none | see section 5 | M | n/a |
| DO | Dominican Republic | americas/north/do | R | Inposdom (`inposdom.gob.do`); GN DO | S | GN CC BY | M | `Inposdom cÃ³digo postal lista` |
| EC | Ecuador | americas/south/ec | A | Correos del Ecuador; GN EC | S | GN CC BY | M | `Correos del Ecuador cÃ³digo postal lista` |
| SV | El Salvador | americas/central/sv | R | Correos de El Salvador; GN missing | S | unknown | L | `El Salvador cÃ³digo postal lista` |
| FK | Falkland Islands | americas/south/fk | R | UK format `FIQQ 1ZZ`; GN FK | single | n/a | H | `Falkland Islands postcode FIQQ 1ZZ` |
| GF | French Guiana | americas/south/gf | A | La Poste base, 973xx; GN GF | S | see FR | H | see FR |
| GL | Greenland | americas/north/gl | A | Post Greenland (`post.gl`); GN GL | S | GN CC BY | M | `Post Greenland postnumre` |
| GD | Grenada | americas/north/gd | R | no code system | none | see section 5 | M | n/a |
| GP | Guadeloupe | americas/north/gp | A | La Poste base, 971xx; GN GP | S | see FR | H | see FR |
| GT | Guatemala | americas/central/gt | A | El Correo de Guatemala; GN GT | S | GN CC BY | M | `Guatemala cÃ³digo postal lista` |
| GY | Guyana | americas/south/gy | R | no code system | none | see section 5 | M | n/a |
| HT | Haiti | americas/north/ht | R | Haiti Post; GN HT | S | GN CC BY | M | `HaÃ¯ti code postal liste` |
| HN | Honduras | americas/central/hn | R | Honducor; GN HN | S | GN CC BY | M | `Honduras cÃ³digo postal lista` |
| JM | Jamaica | americas/north/jm | A | Jamaica Post (`jamaicapost.gov.jm`); no GN | A | unknown | L | `Jamaica Post postal zones list` |
| MQ | Martinique | americas/north/mq | A | La Poste base, 972xx; GN MQ | S | see FR | H | see FR |
| MX | Mexico | americas/north/mx | A | SEPOMEX catÃ¡logo nacional de cÃ³digos postales (`correosdemexico.gob.mx`); GN MX | S | Free download from Correos de MÃ©xico, terms to confirm; `sepomex.gob.mx` not checked | H | `SEPOMEX catÃ¡logo nacional de cÃ³digos postales descarga` |
| MS | Montserrat | americas/north/ms | A | single code MSR 1110-1350; GN missing | A | n/a | L | `Montserrat postcode MSR` |
| NI | Nicaragua | americas/central/ni | A | Correos de Nicaragua; GN missing | S | unknown | L | `Nicaragua cÃ³digo postal lista` |
| PA | Panama | americas/central/pa | A | Correos de PanamÃ¡; GN PA | S | GN CC BY | M | `PanamÃ¡ cÃ³digo postal lista` |
| PY | Paraguay | americas/south/py | O | Correo Paraguayo; GN PY | S | GN CC BY | M | `Correo Paraguayo cÃ³digo postal lista` |
| PE | Peru | americas/south/pe | O | Serpost (`serpost.com.pe`); GN PE | S | GN CC BY | M | `Serpost cÃ³digo postal lista` |
| PR | Puerto Rico | americas/north/pr | A | USPS ZIP; Census ZCTA; GN PR | A (ZCTA) | see US | H | see US |
| BL | Saint BarthÃ©lemy | americas/north/bl | A | La Poste 97133 | single | see FR | H | see FR |
| KN | St Kitts and Nevis | americas/north/kn | R | no postal-code system in practice; KN format | none | see section 5 | L | `St Kitts Nevis postal code` |
| LC | Saint Lucia | americas/north/lc | R | Saint Lucia postal code LC format | A | unknown | L | `Saint Lucia postal code LC` |
| MF | Saint Martin (FR) | americas/north/mf | A | La Poste 97150 | single | see FR | H | see FR |
| PM | Saint-Pierre and Miquelon | americas/north/pm | A | La Poste 97500; GN PM | single | see FR | H | see FR |
| VC | St Vincent and the Grenadines | americas/north/vc | R | VC postal code format; no source | A | unknown | L | `St Vincent postal code VC` |
| SR | Suriname | americas/south/sr | R | no code system | none | see section 5 | M | n/a |
| SX | Sint Maarten | americas/north/sx | R | no code system | none | see section 5 | M | n/a |
| TT | Trinidad and Tobago | americas/north/tt | A | TTPost; no GN | S | unknown | L | `TTPost postal code list` |
| TC | Turks and Caicos | americas/north/tc | R | UK format `TKCA 1ZZ`; GN TC | single | n/a | H | `Turks and Caicos postcode TKCA 1ZZ` |
| US | United States | americas/north/us | O | USPS ZIP (no free full dataset); Census ZCTA boundaries (`census.gov`, HTTP 200); HUD USPS crosswalk; GN US | A (ZCTA), U (paid) | Census data is public domain; USPS data is licensed | H | `Census ZCTA cartographic boundary files` |
| VI | US Virgin Islands | americas/north/vi | R | USPS ZIP, see US; GN VI | A | see US | H | see US |
| CW | CuraÃ§ao | americas/north/cw | R | no code system | none | see section 5 | M | n/a |
| UY | Uruguay | americas/south/uy | R | Correo Uruguayo; GN UY | S | GN CC BY | M | `Correo Uruguayo cÃ³digo postal lista` |
| VE | Venezuela | americas/south/ve | R | IPOSTEL (`ipostel.gob.ve`); GN missing | S | unknown | L | `Ipostel cÃ³digo postal lista` |
| GS | South Georgia | americas/south/gs | R | UK format `SIQQ 1ZZ`; GN GS | single | n/a | H | `South Georgia postcode SIQQ 1ZZ` |

### 3.5 Oceania

| ISO | Territory | Folder | Wiki | Primary source | Gran. | Licence / note | Conf. | Search query |
|---|---|---|---|---|---|---|---|---|
| AS | American Samoa | oceania/as | A | USPS ZIP 96799, see US | A | see US | H | see US |
| AU | Australia | oceania/au | A | Australia Post PAF is paid. Open fallback: ABS POA digital boundaries (`abs.gov.au`, HTTP 200); GN AU | A (POA) | ABS data is CC BY 4.0, to confirm. POA is an approximation of postcodes | H | `ABS postal area POA digital boundary file` |
| CK | Cook Islands | oceania/ck | R | no code system | none | see section 5 | M | n/a |
| FJ | Fiji | oceania/fj | R | no code system | none | see section 5 | M | n/a |
| PF | French Polynesia | oceania/pf | A | La Poste base, 987xx; GN PF | S | see FR | H | see FR |
| GU | Guam | oceania/gu | R | USPS ZIP, see US; GN GU | A | see US | H | see US |
| HM | Heard and McDonald Islands | oceania/hm | R | no code system | none | see section 5 | M | n/a |
| KI | Kiribati | oceania/ki | R | no code system | none | see section 5 | M | n/a |
| MH | Marshall Islands | oceania/mh | R | USPS ZIP, see US; GN MH | A | see US | H | see US |
| FM | Micronesia | oceania/fm | R | USPS ZIP, see US; GN FM | A | see US | H | see US |
| NR | Nauru | oceania/nr | R | no code system | none | see section 5 | M | n/a |
| NC | New Caledonia | oceania/nc | A | OPT-NC (`opt.nc`) 988xx; GN NC | S | GN CC BY | M | `OPT Nouvelle-CalÃ©donie code postal liste` |
| NZ | New Zealand | oceania/nz | A | NZ Post (`nzpost.co.nz`) postcode finder; LINZ NZ Addresses; GN NZ | U | LINZ address data is CC BY 4.0, to confirm; NZ Post file is licensed | M | `LINZ NZ addresses postcode open data` |
| NU | Niue | oceania/nu | R | no code system (GN lists NU) | none | see section 5 | M | n/a |
| NF | Norfolk Island | oceania/nf | R | Australia Post 2899; GN NF | A | see AU | M | `Norfolk Island postcode 2899` |
| MP | Northern Mariana Islands | oceania/mp | A | USPS ZIP, see US; GN MP | A | see US | H | see US |
| PW | Palau | oceania/pw | A | USPS ZIP, see US; GN PW | A | see US | H | see US |
| PG | Papua New Guinea | oceania/pg | R | PNG Post (`postpng.com.pg`); GN missing | A | unknown | L | `PNG Post postcode list` |
| PN | Pitcairn Islands | oceania/pn | R | UK format `PCRN 1ZZ`; GN PN | single | n/a | H | `Pitcairn postcode PCRN 1ZZ` |
| WS | Samoa | oceania/ws | R | Samoa Post; GN WS | A | GN CC BY | M | `Samoa postal codes WS` |
| SB | Solomon Islands | oceania/sb | R | no code system | none | see section 5 | M | n/a |
| TK | Tokelau | oceania/tk | R | no code system | none | see section 5 | M | n/a |
| TO | Tonga | oceania/to | R | no code system | none | see section 5 | M | n/a |
| TV | Tuvalu | oceania/tv | R | no code system | none | see section 5 | M | n/a |
| VU | Vanuatu | oceania/vu | R | no code system | none | see section 5 | M | n/a |
| WF | Wallis and Futuna | oceania/wf | A | La Poste 986xx; GN WF | S | see FR | H | see FR |
| UM | US Minor Outlying Islands | oceania/um | O | USPS ZIP 96898 (Wake Island) | single | see US | M | `US Minor Outlying Islands ZIP 96898` |

### 3.6 International

| ISO | Territory | Folder | Wiki | Note |
|---|---|---|---|---|
| AQ | Antarctica | international/aq | R | The list shows the UK format `BIQQ 1ZZ` for the British Antarctic Territory. Single code, no dataset. |
| TF | French Southern Territories | international/tf | A | The list shows "no codes". |

## 4. Recommended priority tiers (high-confidence official or open sources)

Tier 1 has an official or open dataset, a stable licence and good coverage:
- **FR:** the data.gouv.fr base officielle (HTTP 200).
- **JP:** Japan Post zip CSV (HTTP 200).
- **KR:** Korea Post zip-code DB (HTTP 200).
- **IN:** the data.gov.in pincode directory.
- **MX:** the SEPOMEX catalog.
- **NL:** PDOK BAG.
- **NO:** the Posten Norge postnummerregister.
- **PL:** TERYT plus the paid PNA.
- **GB:** ONSPD (HTTP 200).
- **US:** Census ZCTA (HTTP 200).
- **AU:** ABS POA (HTTP 200).
- **CA:** Statistics Canada FSA.

**Tier 2** is GeoNames with attribution (CC BY 4.0). It covers about 120 countries and is the practical fallback. Review the Royal Mail caveat on `GB_full`.

**Tier 3** is the majority of the long tail, rated L above. Official sources are unknown or unverified, so use GeoNames where it covers the country and defer the rest. For the roughly 80 territories with no postal-code system, record the fact and skip them.

## 5. Territories with no postal-code system (per Wikipedia, "no codes")

AO, AG, AW, BS, BZ, BM, BO, BQ, BF, BI, CM, CF, TD, KM, CG, CD, CK, CI, CW, DJ, DM, TL, GQ, ER, FJ, GA, GM, GD, GY, HM, HK, KI, KP, LY, MO, ML, MR, NR, NU, QA, RW, SX, ST, SC, SL, SB, SS, SR, SY, TG, TK, TO, TV, UG, AE, VU, YE, ZW, BM, TF.

- **Inconsistent entries:** GeoNames has files for HK, MO, NR, NU and AE, even though Wikipedia lists no code system. Treat these as unverified and spot-check before you rely on them. Bermuda and Hong Kong carry a flag in my table, and the Bermuda row carries both a "no codes" entry and a GN file.
- **Record only:** list these in the CSV with `postal_system=none` and no source.

## 6. Ambiguous classifications and legal uncertainty

1. **Continent placement.**
   - CY and AM/AZ/GE are placed under asia.
   - TR is under asia, and RU is under europe/east, so both are transcontinental choices.
   - The Caribbean is grouped under americas/north.
   - Sub-regions for GB/IE and for CH, AT and LI vary between schemes.
2. **Overseas territories.** They are filed by geography, but their codes belong to the sovereign's system. Examples: GP, MQ, GF, RE, YT, PM, BL, MF, PF, NC, WF, plus the US territories and the UK overseas territories.
3. **Partly shared codes.** Examples: AX with FI, SJ with NO, LI with CH, and the CX, CC and NF trio with AU. Decide whether to give them their own folder or parent-folder filters.
4. **Wikipedia article flags.** The R flag is not proof of no postal system, only of a missing article. The title-existence check could miss redirects.
5. **Licensing.** Treat the following as legally uncertain:
   - GeoNames GB data (Royal Mail terms).
   - Truncated GeoNames data (CL, CN, IE, MT, AR), where the truncation is about copyright.
   - The licence terms of the national postal operators I rated M or L, including La Poste, Posten, Japan Post and Korea Post.
   - Scraping lookup web services. Do not do this.
6. **Accuracy of the sources I listed.** Only the items marked HTTP 200 were reached live, and none of them had their licence text read.

## 7. Suggested follow-up

Verify the Tier 1 licence terms by reading the licence on each dataset page, then re-run the L-rated countries one at a time.
