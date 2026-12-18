using UnityEngine;

public class DefenseBase : MonoBehaviour
{
	protected EW_DEFENCE_ACTION _defenseStep;

	protected int _currentDamageLvl;

	protected int _currentRageLvl;

	protected int _currentSpecialLvl;

	protected bool _inBlock;

	protected bool _inBlockBullet;

	protected Vector3 _inBlockDirection;

	protected Vector3 _inBlockSpeed;

	protected bool _parryAttIsOver;

	public Material _bladeSlide;

	public EW_DEFENCE_ACTION DefenseStep
	{
		get
		{
			return _defenseStep;
		}
	}

	public int CurrentDamageLvl
	{
		get
		{
			return _currentDamageLvl;
		}
	}

	public int CurrentRageLvl
	{
		get
		{
			return _currentRageLvl;
		}
	}

	public int CurrentSpecialLvl
	{
		get
		{
			return _currentSpecialLvl;
		}
	}

	public virtual void InitStateAni(ref EW_State_code[] stateCode, ref AnimationViewer aniViewer)
	{
	}

	public virtual void AttackEnd()
	{
	}

	public virtual void PlayEffect(Attacker weapon)
	{
	}

	public virtual void UpdateLogic()
	{
	}

	public virtual void ChangeStep(EW_DEFENCE_ACTION eda)
	{
	}

	public virtual bool OnEnableDefense(bool df)
	{
		return false;
	}

	public virtual bool Onblock(ref Vector3 direction, bool isBullet)
	{
		return false;
	}

	public virtual void FireBullet()
	{
	}

	public virtual bool CanBlock()
	{
		return false;
	}

	public virtual void BlockTarget(Attacker weapon, EW_HIT_TYPE eht)
	{
	}

	public virtual void FireCapsuleDamage(Attacker attacker)
	{
	}

	public virtual void ForceFireParry(Vector3 pos)
	{
	}
}
