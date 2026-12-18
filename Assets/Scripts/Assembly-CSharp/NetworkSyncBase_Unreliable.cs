public class NetworkSyncBase_Unreliable : NetworkSyncController
{
	public override void Update()
	{
		if (!NetworkManager.Instance._isRealiableEnabled)
		{
		}
	}

	protected override void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (!NetworkManager.Instance._isRealiableEnabled)
		{
			base.OnPhotonSerializeView(stream, info);
		}
	}
}
