using System.Collections.Generic;
using UnityEngine;

public class AssetBundlesDatabaseCacher : MonoBehaviour
{
	public AssetBundlesDatabase _database;

	public string _bundlesDirectory;

	private IEnumerator<AssetBundlesDatabase.BundleData> _enumerator;

	private float _startTime;
}
