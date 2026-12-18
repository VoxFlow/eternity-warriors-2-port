# Lessons learned

1. **Use the exact engine as the oracle.** A nearby Unity 4 editor is not a stand-in: Unity 4.5.4 differed from 4.2.1 on enemy
   steering. Opening the rip in the Unity 4.2.1f4 editor with the shipped bundles gives a reference that runs the original.
2. **Name the target before measuring.** Here it is what the developers saw in their 4.2.1 editor, not a phone. Where the editor
   showed something only because of its host renderer, the maintainer chooses between the editor and the phone, asked each time.
3. **Repair data once; shim only what data cannot carry.** Static data is repaired by re-runnable tools; a run-time shim is added
   only for a proven engine difference, dynamic behaviour or an outside service, and each is registered.
4. **Probe both engines from one source, with controls.** Each probe runs with a same-input pair and a planted fault, and a
   negative control for every "nothing happens" premise. Write the predictions down before reading the output.
5. **Build a probe from the game's own setup.** A generic test character gave a wrong trigger rule; the player's own components
   gave the right one.
6. **Judge float code on the runtime that ships it.** Unity 6's Mono kept float steps in double precision, so .NET checks agreed
   while the game computed other bits.
7. **A shim restores what it changes.** A shim that writes state while a condition holds writes the default back when it ends.
8. **A soak needs its log check.** A process that stays alive is not a clean session.
9. **A desktop adapter is a change on every platform that compiles it.** Android reports touches as mouse buttons.
10. **Check the original first.** The arena fall, the boss stalls and the fingerprint-sensor lockout were the original's own
    behaviour; running the reference or the original first tells a port fault from a shipped one.
11. **Re-check a list before acting on it.** 126 open fidelity lines held 32 distinct gaps, and 25 of 103 lines had a wrong
    reason or tracker.
12. **Act on a difference only where a player can meet it.** Physics differences were acted on only when reachable in play with a
    visible impact over 0.09 cm.

## Where to go next

- [Working with AI agents](working-with-ai-agents.md)
- [Reusable notes for other ports](../knowledge/porting-unity4-to-unity6.md)
