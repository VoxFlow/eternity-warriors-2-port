using System;
using System.Collections.Generic;
using UnityEngine;

public class AssetBundlesDatabase : ScriptableObject
{
	[Serializable]
	public class BundleData
	{
		public string _name;

		public string _filename;

		public byte[] _hash;

		public int _size;

		public string[] _sceneNames;

		public List<string> _assetsIds;

		public string _cacheName;

		public List<string> AssetsIds
		{
			get
			{
				return _assetsIds;
			}
			set
			{
				_assetsIds = value;
			}
		}

		public string[] SceneNames
		{
			get
			{
				return _sceneNames;
			}
			set
			{
				_sceneNames = value;
			}
		}

		public byte[] Hash
		{
			get
			{
				return _hash;
			}
			set
			{
				_hash = value;
			}
		}

		public int Size
		{
			get
			{
				return _size;
			}
			set
			{
				_size = value;
			}
		}

		public string Name
		{
			get
			{
				return _name;
			}
			set
			{
				_name = value;
			}
		}

		public string CacheName
		{
			get
			{
				return _cacheName;
			}
			set
			{
				_cacheName = value;
			}
		}

		public string Filename
		{
			get
			{
				return _filename;
			}
			set
			{
				_filename = value;
			}
		}

		public bool IsScene
		{
			get
			{
				return _sceneNames != null && _sceneNames.Length > 0;
			}
		}

		public void copyFrom(BundleData bd)
		{
			_name = bd._name;
			_filename = bd._filename;
			int num = 0;
			if (bd._hash != null)
			{
				_hash = new byte[bd._hash.Length];
				byte[] hash = bd._hash;
				foreach (byte b in hash)
				{
					_hash[num] = b;
					num++;
				}
			}
			_size = bd._size;
			if (bd._sceneNames != null)
			{
				_sceneNames = new string[bd._sceneNames.Length];
				num = 0;
				string[] sceneNames = bd._sceneNames;
				foreach (string text in sceneNames)
				{
					_sceneNames[num] = text;
					num++;
				}
			}
			if (bd._assetsIds == null)
			{
				return;
			}
			_assetsIds = new List<string>();
			foreach (string assetsId in bd._assetsIds)
			{
				_assetsIds.Add(assetsId);
			}
		}
	}

	public string _id;

	public byte[] _hash;

	public int _size;

	public List<BundleData> _bundles;

	private Dictionary<string, BundleData> _bundlesMap;

	public string Id
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
		}
	}

	public byte[] Hash
	{
		get
		{
			return _hash;
		}
		set
		{
			_hash = value;
		}
	}

	public int Size
	{
		get
		{
			return _size;
		}
		set
		{
			_size = value;
		}
	}

	public List<BundleData> Bundles
	{
		get
		{
			if (_bundles == null)
			{
				_bundles = new List<BundleData>();
			}
			return _bundles;
		}
	}

	public Dictionary<string, BundleData> BundlesMap
	{
		get
		{
			if (_bundlesMap == null)
			{
				_bundlesMap = new Dictionary<string, BundleData>();
				foreach (BundleData bundle in Bundles)
				{
					_bundlesMap.Add(bundle.Name, bundle);
				}
			}
			return _bundlesMap;
		}
	}

	public BundleData this[string name]
	{
		get
		{
			BundleData value;
			if (BundlesMap.TryGetValue(name, out value))
			{
				return value;
			}
			return null;
		}
	}

	public void copyFrom(AssetBundlesDatabase abd)
	{
		_id = abd._id;
		if (abd.Hash != null)
		{
			_hash = new byte[abd.Hash.Length];
			for (int i = 0; i < abd._hash.Length; i++)
			{
				_hash[i] = abd.Hash[i];
			}
		}
		_size = abd._size;
		if (abd._bundles == null)
		{
			return;
		}
		_bundles = new List<BundleData>();
		foreach (BundleData bundle in abd._bundles)
		{
			BundleData bundleData = new BundleData();
			bundleData.copyFrom(bundle);
			_bundles.Add(bundleData);
		}
	}
}
