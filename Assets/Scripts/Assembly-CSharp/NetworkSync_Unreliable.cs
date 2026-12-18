using UnityEngine;

[AddComponentMenu("Network Sync/Sync Reliable Component")]
public class NetworkSync_Unreliable : NetworkSyncController
{
	protected struct SyncData_U
	{
		public float animSpeedScale;
	}

	protected SyncData_U _syncDataSend_U;

	protected SyncData_U _syncDataRecv_U;

	public override void Start()
	{
		base.Start();
		_syncDataRecv_U.animSpeedScale = 1f;
	}

	private void OnEnable()
	{
		base.enabled = true;
	}

	protected override void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		base.OnPhotonSerializeView(stream, info);
		if (stream.isWriting)
		{
			if ((bool)base._controller)
			{
				_syncDataSend_U.animSpeedScale = base._controller.AniViewer.AniSpeedScale;
				stream.Serialize(ref _syncDataSend_U.animSpeedScale);
			}
		}
		else if ((bool)base._controller && (bool)base._controller.AniViewer)
		{
			stream.Serialize(ref _syncDataRecv_U.animSpeedScale);
			base._controller.AniViewer.SetAniSpeed(_syncDataRecv_U.animSpeedScale);
		}
	}

	protected override void OnSerializeNetworkView(BitStream stream, NetworkMessageInfo info)
	{
		base.OnSerializeNetworkView(stream, info);
		if (!stream.isWriting)
		{
			base.IsSyncUpdateLerpEnabled = true;
		}
	}
}
