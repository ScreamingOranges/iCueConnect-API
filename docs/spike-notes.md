# iCUE and mDNS spike notes (Phase 0 step 13)

Run on Dec 20, 2026. Spike code: `..\icue-spike` (outside the repo), SDK v4.0.84 (`iCUESDK.x64_2019.dll`),
iCUE 5.54.46. Run each part from that folder with `dotnet run -- <a|b|c|e>`.

**Result:** the iCUE SDK v4 works from .NET 10 with `LibraryImport`, and Windows' built-in `DnsServiceRegister`
advertises the service with its text fields. Keep both; no fallback package needed.

**Open:** resolving the service (host, port, TXT) on a phone is not yet proven, because the test app could not
resolve any service on this network, a printer included. The Android app re-checks this in Phase 5.

## (a) Devices and colours

- `CorsairConnect`, `CorsairGetDevices`, `CorsairGetLedPositions`, `CorsairSetLedColors` all return `CE_Success`.
  Session: SDK client 4.0.18, server 4.0.19.
- Fields per device: `type` (enum), `id` (a GUID string such as `{afc8b5e1-…}`), `model`, `serial`, `ledCount`,
  `channelCount`. There is no separate display name: use `model`.

  | Type | Model | LEDs | Channels |
  | --- | --- | --- | --- |
  | Cooler | H100i PRO | 1 | 1 |
  | LedController | LIGHTING NODE PRO | 76 | 2 |
  | Motherboard | ASUS MOTHERBOARD | 4 | 0 |
  | Mouse | HARPOON RGB WIRELESS | 1 | 0 |

- `CorsairGetLedColors` confirms the colour is applied, but it lags: right after `CorsairSetLedColors` it still
  returns the previous colour; about 0.5 s later it returns the new one. Do not read back to verify a set.
- After `CorsairDisconnect` the SDK's colours are dropped.
- Confirmed by eye: every device turned red, then green, then went back to the iCUE profile.

## (b) Exclusive control

- `CorsairRequestControl(device, CAL_ExclusiveLightingControl)` returns `CE_Success` for every device.
- Releasing control clears the colour: read-back goes from blue (0,0,255) to the iCUE profile colour
  (153,153,153). So `ReleaseControl` is how "revert to iCUE" works.
- iCUE 5 has no separate setting for exclusive control. Its settings have two switches: **iCUE SDK**
  (stored as `EnableSoftwareIntegrations` in `%APPDATA%\Corsair\CUE5\config.cuecfg`) and **Game SDK**.
  With iCUE SDK off, `CorsairConnect` is refused, and `CorsairRequestControl`, `CorsairSetLedColors` and
  `CorsairGetDevices` all return `CE_NotConnected`. Phase 2: show "Turn on iCUE SDK in iCUE settings" for this.
- iCUE also saved `IntegrationsClientsAccessExplicitDecisionPerformed = icue-spike.exe` in that file, so it
  tracks which apps it has given SDK access. Phase 2: check whether iCUE asks the user to allow the app.

## (c) Session states

- iCUE closed while connected: `ConnectionLost`, then `Connecting` → `Timeout` once a second, for as long as
  iCUE is closed. Session details report iCUE version 0.0.0 while it is down.
- Each device sends a "disconnected" event just before `ConnectionLost`.
- iCUE SDK switched off while connected: each device sends "disconnected", then `ConnectionLost`, then
  `Connecting` → `ConnectionRefused` once a second (session details show iCUE 5.54.46, so iCUE is running).
  So `ConnectionRefused` = SDK off in iCUE, `Timeout` = iCUE not running.
- Switched back on: `Connected` by itself within the next retry, and all four devices came back as
  "connected" events within 7 s.

## (d) iCUE restart

- Yes, the SDK reconnects by itself: `Connected` came about 1 s after iCUE started, with no call from the app.
- Devices are listed again, but not at once: `CorsairGetDevices` right at `Connected` returned none. Each device
  came back as a "connected" event 1 to 8 s later. Phase 2: keep the device list up to date from
  `CorsairSubscribeForEvents` events, not only from `Connected`.
- Never call the SDK from inside its own callback; the spike queues the work to the thread pool.

## (e) mDNS

- `DnsServiceRegister` works from a net10 console app with `LibraryImport`: it returns `DNS_REQUEST_PENDING` and
  the callback reports success.
- A multicast query from this PC to `_icueconnect._tcp.local` gets PTR, SRV (port 50505, host `GOLIATH.local`),
  TXT (`v=1`, `id=…`, `fp=…`) and A records back.
- If the instance name is already taken, Windows renames the new one (`Name(1)`, `Name(2)` …).
  `DnsServiceDeRegister` then removes the original name, not the renamed one, so the renamed one stays
  advertised after the app exits, until it is deregistered by that name or the PC restarts. Phase 5: use one
  fixed instance name, deregister on exit, and deregister that name once at startup before registering.
- The PC is on two networks (Ethernet 192.168.1.218 and Wi-Fi 192.168.3.34) and answers on both, each with
  its own address. A router at 192.168.2.1 also answers for the PC, so this network relays mDNS between subnets.
- Windows' address record uses the DNS host name (`Goliath.local`), not `Environment.MachineName`
  (`GOLIATH`). Phase 5: pass `Dns.GetHostName() + ".local"` as the host, so both records match.
- Windows Firewall lets incoming mDNS reach only the DNS Client service (`dnscache`), and only from the local
  subnet. Fine for `DnsServiceRegister`; a custom mDNS listener would be blocked.
- Phone (Android, Wi-Fi 192.168.1.94, app "mDNS Discovery – bonsoir&avahi"): browsing `_icueconnect._tcp`
  **finds** `iCueConnect-GOLIATH`. "Resolve host & TXT" leaves host, port and TXT empty, but it does the same
  for a network printer, so the app's resolve does not work on this phone. A query sent from the PC's
  Ethernet side gets the full answer: SRV port 50505, TXT `v=1 id=… fp=…`, A 192.168.1.218.
- Windows does not list services registered with `DnsServiceRegister` when asked for all service types
  (`_services._dns-sd._udp.local`); other devices on this network do. So browser apps that show "all services"
  (he.net Network Tools tried) never show iCueConnect. No impact: the Android app browses `_icueconnect._tcp`
  by name.
- Choice for Phase 5: Windows' built-in `DnsServiceRegister`. `Makaretu.Dns.Multicast.New` is not needed.
