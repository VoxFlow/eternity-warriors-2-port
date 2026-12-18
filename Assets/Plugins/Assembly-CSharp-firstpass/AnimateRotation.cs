using UnityEngine;

public class AnimateRotation : EZAnimation
{
	protected GameObject subject;

	protected Transform subTrans;

	protected Quaternion temp;

	protected Quaternion delta;

	protected Quaternion start;

	protected Quaternion end;

	public AnimateRotation()
	{
		type = ANIM_TYPE.Rotate;
	}

	public override object GetSubject()
	{
		return subject;
	}

	public override void _end()
	{
		if (subTrans != null)
		{
			EW2U4Xf.SetLocalRot(subTrans, end);
			subTrans.BroadcastMessage("OnEZRotated", SendMessageOptions.DontRequireReceiver);
		}
		base._end();
	}

	protected override void LoopReset()
	{
		if (base.Mode == ANIM_MODE.By && !restartOnRepeat)
		{
			start = end;
			end.x = start.x + delta.x;
			end.y = start.y + delta.y;
			end.z = start.z + delta.z;
			end.w = start.w + delta.w;
		}
	}

	protected override void WaitDone()
	{
		base.WaitDone();
		if (base.Mode == ANIM_MODE.By && subTrans != null)
		{
			start = EW2U4Xf.LocalRot(subTrans);
			end.x = start.x + delta.x;
			end.y = start.y + delta.y;
			end.z = start.z + delta.z;
			end.w = start.w + delta.w;
		}
	}

	protected override void DoAnim()
	{
		if (subTrans == null)
		{
			_stop();
			return;
		}
		temp = EW2U4Xf.Slerp(start, end, interpolator(timeElapsed, 0f, 1f, interval));
		EW2U4Xf.SetLocalRot(subTrans, temp);
		subTrans.BroadcastMessage("OnEZRotated", SendMessageOptions.DontRequireReceiver);
	}

	public static AnimateRotation Do(GameObject sub, ANIM_MODE mode, Vector3 begin, Vector3 dest, Interpolator interp, float dur, float delay, CompletionDelegate startDel, CompletionDelegate del)
	{
		AnimateRotation animateRotation = (AnimateRotation)EZAnimator.instance.GetAnimation(ANIM_TYPE.Rotate);
		animateRotation.Start(sub, mode, begin, dest, interp, dur, delay, startDel, del);
		return animateRotation;
	}

	public static AnimateRotation Do(GameObject sub, ANIM_MODE mode, Vector3 dest, Interpolator interp, float dur, float delay, CompletionDelegate startDel, CompletionDelegate del)
	{
		AnimateRotation animateRotation = (AnimateRotation)EZAnimator.instance.GetAnimation(ANIM_TYPE.Rotate);
		animateRotation.Start(sub, mode, dest, interp, dur, delay, startDel, del);
		return animateRotation;
	}

	public override bool Start(GameObject sub, AnimParams parms)
	{
		if (sub == null)
		{
			return false;
		}
		pingPong = parms.pingPong;
		restartOnRepeat = parms.restartOnRepeat;
		repeatDelay = parms.repeatDelay;
		if (parms.mode == ANIM_MODE.FromTo)
		{
			Start(sub, parms.mode, parms.vec, parms.vec2, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, global::Glu.EngineCompat.EW2U4Delegate.Of(parms.transition, __ew2t => new EZAnimation.CompletionDelegate(__ew2t.OnAnimEnd), "OnAnimEnd"));
		}
		else
		{
			Start(sub, parms.mode, sub.transform.localEulerAngles, parms.vec, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, global::Glu.EngineCompat.EW2U4Delegate.Of(parms.transition, __ew2t => new EZAnimation.CompletionDelegate(__ew2t.OnAnimEnd), "OnAnimEnd"));
		}
		return true;
	}

	public void Start(GameObject sub, ANIM_MODE mode, Vector3 dest, Interpolator interp, float dur, float delay, CompletionDelegate startDel, CompletionDelegate del)
	{
		if (!(sub == null))
		{
			Start(sub, mode, sub.transform.localEulerAngles, dest, interp, dur, delay, startDel, del);
		}
	}

	public void Start(GameObject sub, ANIM_MODE mode, Vector3 begin, Vector3 dest, Interpolator interp, float dur, float delay, CompletionDelegate startDel, CompletionDelegate del)
	{
		subject = sub;
		subTrans = subject.transform;
		start = EW2U4Xf.Euler(begin);
		m_mode = mode;
		if (mode == ANIM_MODE.By)
		{
			Quaternion quaternion = EW2U4Xf.Euler(begin + dest);
			delta = new Quaternion(quaternion.x - start.x, quaternion.y - start.y, quaternion.z - start.z, quaternion.w - start.w);
		}
		else
		{
			Quaternion quaternion2 = EW2U4Xf.Euler(dest);
			delta = new Quaternion(quaternion2.x - start.x, quaternion2.y - start.y, quaternion2.z - start.z, quaternion2.w - start.w);
		}
		end.x = start.x + delta.x;
		end.y = start.y + delta.y;
		end.z = start.z + delta.z;
		end.w = start.w + delta.w;
		interpolator = interp;
		duration = dur;
		m_wait = delay;
		completedDelegate = del;
		startDelegate = startDel;
		StartCommon();
		if (mode == ANIM_MODE.FromTo && delay == 0f)
		{
			EW2U4Xf.SetLocalRot(subTrans, start);
		}
		EZAnimator.instance.AddAnimation(this);
	}

	public void Start()
	{
		if (!(subject == null))
		{
			direction = 1f;
			timeElapsed = 0f;
			wait = m_wait;
			if (m_mode == ANIM_MODE.By)
			{
				start = subject.transform.localRotation;
				end.x = start.x + delta.x;
				end.y = start.y + delta.y;
				end.z = start.z + delta.z;
				end.w = start.w + delta.w;
			}
			EZAnimator.instance.AddAnimation(this);
		}
	}
}
