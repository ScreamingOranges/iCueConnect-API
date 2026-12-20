# iCUE and mDNS spike notes (Phase 0 step 13)

Spike code: `..\icue-spike` (outside the repo). SDK: iCUE SDK v4.0.84, `iCUESDK.x64_2019.dll`.
Run each part from that folder with `dotnet run -- <a|b|c|e>`.

## (a) Devices and colours

- Did your devices light up red, then green?
- Fields per device (type, id, model, serial, LED count, channel count):
- Did the lights go back to the iCUE profile after disconnect?

## (b) Exclusive control

- Did the colour clear after `CorsairReleaseControl`?
- Error with exclusive control turned off in iCUE:

## (c) Session states

- With iCUE closed:
- With the SDK switched off in iCUE:

## (d) iCUE restart

- Does the SDK reconnect by itself?
- Are the devices listed again?

## (e) mDNS

- Did `DnsServiceRegister` work? Does the phone's mDNS browser show `_icueconnect._tcp` with the text fields (v, id, fp)?
- If not, did `Makaretu.Dns.Multicast.New` work?
- Choice for Phase 5:
