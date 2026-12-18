using UnityEngine;

public class ParticleListArray : MonoBehaviour
{
	public ParticleList[] _particleList;

	public void PlayParticle(string name)
	{
		ParticleList[] particleList = _particleList;
		foreach (ParticleList particleList2 in particleList)
		{
			if (!particleList2._name.Equals(name))
			{
				continue;
			}
			int pid = -1;
			particleList2.Pid = -1;
			if (!(particleList2._pos == null))
			{
				Vector3 pos = particleList2._pos.position;
				if (particleList2._followPlayerAll)
				{
					ParticleManager.Instance.PlayDirectly(particleList2._particle, -1f, ref pos, out pid, particleList2._pos);
					ParticleManager.Instance.SetFollowTransform(pid, true);
				}
				else if (particleList2._followPlayer)
				{
					ParticleManager.Instance.PlayDirectly(particleList2._particle, -1f, ref pos, out pid, particleList2._pos);
				}
				else
				{
					ParticleManager.Instance.PlayDirectly(particleList2._particle, -1f, ref pos);
				}
				particleList2.Pid = pid;
			}
			break;
		}
	}

	public bool IsParticlePlaying(string name)
	{
		ParticleList[] particleList = _particleList;
		foreach (ParticleList particleList2 in particleList)
		{
			if (particleList2._name.Equals(name))
			{
				return ParticleManager.Instance.IsElemPlaying(particleList2.Pid);
			}
		}
		return false;
	}

	public void StopParticle(string name)
	{
		ParticleList[] particleList = _particleList;
		foreach (ParticleList particleList2 in particleList)
		{
			if (particleList2._name.Equals(name))
			{
				ParticleManager.Instance.StopParticle(particleList2.Pid, 0f);
				particleList2.Pid = -1;
				break;
			}
		}
	}
}
