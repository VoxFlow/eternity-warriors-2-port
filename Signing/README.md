# Eternity Warriors 2 port: public APK signing key

Every Android release build of the port is signed with this key, and the key is published on purpose. Community builds can then
update an installed copy without an uninstall; an uninstall deletes the Android save.

- File: `ew2-port.keystore` (PKCS12), alias `ew2port`, store and key password `ew2port`.
- Certificate: `CN=Eternity Warriors 2 Port` (no personal details), RSA 2048, SHA256withRSA, valid 2026-12-01 to 2054-04-18.
- SHA-256 fingerprint: `1F:67:59:18:2A:64:C4:13:22:61:DB:5A:BA:1D:DC:EF:4C:78:C2:2D:7D:63:5D:53:AF:9F:AB:B0:AE:A0:BC:D6`.
- Used by `EW2Build.Run` with `-ew2Android -ew2Keystore Signing/ew2-port.keystore -ew2KeyAlias ew2port -ew2KeyPass ew2port`. The
  keystore settings apply to that build only and are restored after it, so no password stays in the project settings.
- Consequences of a public key:
  - anyone can sign an APK that installs as an update to this one. "Official" means the APK from the project's release page, not
    the signature;
  - never reuse this key for another app.
