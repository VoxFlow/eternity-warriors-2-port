// EW2Audio (COMPAT_DEBT CD-015, RUNTIME_SHIM, SOURCE_FAITHFUL): Unity 4.2 3D-sound semantics for the SoundManager channels.
// Sites: SoundManager.PlaySoundEffect (the 4 Play() calls on _sfxChannel) and StreamPlay (_bgmSource.Play()); one site family.
// Evidence: Reports/Audio/audio_survey.md (L-API-12, L-SYS-17, L-SYS-18) and the two-engine probe
// Inventory/probes/audio_twoengine (v1: the engines' rules; v2: this shim in a Unity 6 player). Report Reports/Audio/audio_fix.md.
// Rule (per play, after the clip is on the source):
//   spatialBlend = the clip's SHIPPED import flag m_3D ? 1 : 0       (Unity 4 played a 3D clip at pan level 1; Unity 6's runtime
//                                                                     AudioSource defaults to 0 and ignores the legacy flag)
//   outputAudioMixerGroup = U4_3DAtListener (setting +2.406 dB) for a 3D clip on a source whose GameObject carries an enabled
//                           AudioListener, else none (the listener directly, as before)
// Calibrated adapter (KB POLICY: fit range and residual): Unity 4.5.4 plays a 3D clip at the listener's own position at 0.93507 of
// the input per channel, Unity 6 at 0.70668 (spatial blend 0 or 1); 20*log10(0.93507/0.70668) = +2.432 dB (from the probe's
// own Unity 6 level 0.70650: +2.435 dB). AudioSource.volume
// clamps at 1, so the gain lives in a mixer group. Fit range: distance 0 on the listener's GameObject, which is every EW2 play
// (all 21 SoundManager sources sit on the GameObject of the only enabled gameplay listener). Residual: probe v2 measures it
// (target 0.935 +-0.003); outside the fit range (a 3D source at 0 m on ANOTHER GameObject, 4.5: 0.935) the shim gives Unity 6's
// 0.707 (-2.43 dB); EW2 has no such source. From 0.25 m out the engines agree with spatialBlend 1 and no group.
// Not platform-specific: the Android build is made by Unity 6 too and has the same engine difference, so it applies everywhere.
// The 3D table: EW2AudioClip3D.g.cs, generated from the shipped clips by Inventory/tools/audio_clip3d_table.py.
// Calibration (probe v2 sweep): Unity 6's mixer attenuation gives +0.03 dB more than its setting between 2 and 3 dB (setting
// 2.432 -> 0.93805, +0.003 over the target), so the group is set to 2.406 dB (interpolated: effective +2.435 dB).
// Mixer: Resources/EW2Audio/EW2AudioMixer.mixer (Master 0 dB + U4_3DAtListener setting +2.406 dB), made by the Editor tool
// Assets/Editor/Audio/EW2AudioMixerBuild.cs.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Glu.Plugins.EngineCompat
{
	public static class EW2Audio
	{
		public const string MixerResource = "EW2Audio/EW2AudioMixer";
		public const string GroupName = "U4_3DAtListener";
		public const float GroupDb = 2.406f;  // calibrated setting (target effective +2.435 dB)

		static AudioMixerGroup s_Group;
		static bool s_GroupLoaded;
		// audit 2026-12-17: the answer per clip instance (instance ids are not reused in a run), so a play no longer reads clip.name
		// (a new string each read); the first play of a clip looks it up as before. Declared outside the diagnostic block above:
		// f47d2f07 had it inside, which compiled in the Editor only (RC13 verify, a player compile, caught it)
		static readonly Dictionary<int, bool> s_3D = new Dictionary<int, bool>();


		public static AudioMixerGroup Group
		{
			get
			{
				if (!s_GroupLoaded)
				{
					s_GroupLoaded = true;
					AudioMixer m = Resources.Load(MixerResource, typeof(AudioMixer)) as AudioMixer;
					AudioMixerGroup[] g = m != null ? m.FindMatchingGroups(GroupName) : null;
					if (g != null)
						foreach (AudioMixerGroup x in g)
							if (x.name == GroupName) s_Group = x;
				}
				return s_Group;
			}
		}

		/// <summary>The shipped m_3D flag of the source's current clip (unknown names: logged once, treated as 2D).</summary>
		public static bool Shipped3D(AudioClip clip)
		{
			if (clip == null) return false;
			bool is3D;
			int id = clip.GetInstanceID();
			if (s_3D.TryGetValue(id, out is3D)) return is3D;
			is3D = Lookup(clip);
			s_3D[id] = is3D;
			return is3D;
		}

		static bool Lookup(AudioClip clip)
		{
			bool is3D;
			if (EW2AudioClip3D.TryGet(clip.name, out is3D)) return is3D;
			return false;
		}

		/// <summary>Apply the rule to a source that is about to Play() its clip; the 3D flag from the shipped table.</summary>
		public static void Apply(AudioSource s)
		{
			if (s == null) return;
			Apply(s, Shipped3D(s.clip));
		}

		/// <summary>Apply the rule with an explicit shipped 3D flag (BGM: WWW.GetAudioClip(threeD: false); probe clips).</summary>
		public static void Apply(AudioSource s, bool shipped3D)
		{
			if (s == null) return;
			s.spatialBlend = shipped3D ? 1f : 0f;
			AudioListener l = shipped3D ? s.GetComponent<AudioListener>() : null;
			AudioMixerGroup want = l != null && l.isActiveAndEnabled ? Group : null;
			if (s.outputAudioMixerGroup != want) s.outputAudioMixerGroup = want;
		}
	}
}
