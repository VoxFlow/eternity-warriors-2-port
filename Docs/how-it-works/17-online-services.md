# Online services

## The rule

The original called Glu's servers and several third-party services through Java plugins and native libraries that the port does
not have. Glu's servers are gone. Each service gets an adapter at its boundary that answers as a device without the service, or
with a dead server, would. Third-party keys the original stored but the port never uses were blanked. Glu's own server key in the game's
constants data is left as shipped: no code reads it, and the hosts it was for are answered locally.

## Glu's hosts

[CD-011](../technical/compatibility-register.md#cd-011) points every request for a Glu-owned host (`glu.com` and its subdomains,
Glu's storage buckets, its content network and an internal test address) at a local file address that cannot exist. The request
fails on a later frame, as it does on a phone today, but with no network traffic. Nobody who registers one of those names again
can serve anything to the game. The version check then reports offline, and the store uses the store data shipped with the game.

## The answers

| Service | The port's answer |
|---|---|
| Wallet (gems) | A supported device whose server never answers: the balance is a local ledger of credits and debits, and an overdraft is refused ([CD-009](../technical/compatibility-register.md#cd-009)). |
| In-app purchases | "Unable to bind to billing service", on the next frame ([CD-008](../technical/compatibility-register.md#cd-008)). |
| Play Games | An alert that the service is not available. |
| Ads and analytics | Not initialised, or the shipped dummy versions. |
| Server time (Boss Rush) | The device clock, when the time request fails ([CD-057](../technical/compatibility-register.md#cd-057)). |
| Old Unity networking | Offline only ([CD-001](../technical/compatibility-register.md#cd-001)). |

The original asks a dead PvP server for the time before it opens the Boss Rush towers, so in the original today those towers stay
locked. The maintainer chose to make them playable with the device's clock, on every platform.

In the port's check (50 matches, 0 differences), the offline routes and the purchases with in-game currency matched the original;
real-money purchases cannot succeed in either. One difference is left: after a failed purchase the port shows a connection
time-out after about 33 seconds, where the original today most likely shows "purchase failed" (**inferred**). The maintainer accepted this as a divergence.

## Photon multiplayer

The multiplayer library, Photon, is left as shipped. It talks to its maker's servers, not Glu's, so the dead-host adapter does not
cover it. Multiplayer itself does not start: every way into it waits for the Google Play sign-in, which fails here as it does in
the original game's editor. Whether the original game's account on Photon's servers still answers has not been checked. On the first start of a profile it looks
up three region servers. The shipped lookup froze the game for 120-191 ms per region;
[CD-022](../technical/compatibility-register.md#cd-022) runs it on a worker thread with the same result rule. This was the
maintainer's choice and is a divergence.

## Messages in the editor

Played in the editor, the game logs the messages the original logs offline, for example that the wallet and in-app purchases are
not initialised and that the user is not signed in. The Unity 4.2.1 reference shows the same.

## Where to go next

- [Every place the port differs](../fidelity/divergences.md)
