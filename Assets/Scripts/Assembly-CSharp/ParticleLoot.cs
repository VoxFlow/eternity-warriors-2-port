using System.Collections;
using UnityEngine;

public class ParticleLoot : MonoBehaviour
{
	public GameObject _particleEffect;

	public GameObject _lootObject;

	private int _moneyCount;

	private Vector3 _moveSpeed;

	private ParticlePlayer _player;

	public int MoneyCount
	{
		get
		{
			return _moneyCount;
		}
		set
		{
			_moneyCount = value;
		}
	}

	public Vector3 MoveSpeed
	{
		set
		{
			_moveSpeed = value;
		}
	}

	private void Start()
	{
		Vector3 pos = base.transform.position;
		int pid = 0;
		ParticleManager.Instance.InitPlayer(_particleEffect, -1f, ref pos, out _player, OnOver, out pid, null);
		ParticleManager.Instance.PlayDirectly(pid);
	}

	private void OnOver()
	{
		if (null != _lootObject)
		{
			GameObject gameObject = GameManager.Instance.InstanceObject(_lootObject, base.transform.position, Quaternion.identity);
			LootObject component = gameObject.GetComponent<LootObject>();
			if (null != component)
			{
				component.LootObjCount = _moneyCount;
			}
			Object.Destroy(base.gameObject);
		}
	}

	private void Update()
	{
		base.transform.position += Time.deltaTime * _moveSpeed;
		_player.ThisTransform.position += Time.deltaTime * _moveSpeed;
	}

	private IEnumerator Emit()
	{
		yield return null;
	}
}
