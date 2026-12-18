using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.XPath;

namespace Glu.Plugins.GWalletHelper_Private
{
	internal class Preferences
	{
		private ReaderWriterLockSlim _dictLock;

		private IDictionary<string, object> _dict;

		public Preferences()
		{
			_dictLock = new ReaderWriterLockSlim();
			_dict = new Dictionary<string, object>();
		}

		public static Preferences CreateFromXml(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			Preferences preferences = new Preferences();
			if (File.Exists(path))
			{
				using (FileStream stream = File.OpenRead(path))
				{
					preferences.ReadFromXml(stream);
				}
			}
			return preferences;
		}

		public static Preferences CreateFromXml(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			Preferences preferences = new Preferences();
			preferences.ReadFromXml(stream);
			return preferences;
		}

		private static IEnumerable<XPathNavigator> Traverse(XPathNodeIterator iter)
		{
			foreach (XPathNavigator item in iter)
			{
				yield return item;
			}
		}

		public string GetString(string key)
		{
			return GetString(key, null);
		}

		public string GetString(string key, string defaultValue)
		{
			_dictLock.EnterReadLock();
			try
			{
				object value;
				if (!_dict.TryGetValue(key, out value))
				{
					return defaultValue;
				}
				return (value == null) ? null : value.ToString();
			}
			finally
			{
				_dictLock.ExitReadLock();
			}
		}

		public int GetInt(string key)
		{
			return GetInt(key, 0);
		}

		public int GetInt(string key, int defaultValue)
		{
			_dictLock.EnterReadLock();
			try
			{
				object value;
				if (!_dict.TryGetValue(key, out value))
				{
					return defaultValue;
				}
				if (value == null)
				{
					return (int)value;
				}
				Type type = value.GetType();
				if (type == typeof(int))
				{
					return (int)value;
				}
				if (type == typeof(float))
				{
					return (int)(float)value;
				}
				if (type == typeof(string))
				{
					return int.Parse((string)value);
				}
				throw new NotSupportedException(string.Format("Unknown type {0}", value.GetType()));
			}
			finally
			{
				_dictLock.ExitReadLock();
			}
		}

		public float GetFloat(string key)
		{
			return GetFloat(key, 0f);
		}

		public float GetFloat(string key, float defaultValue)
		{
			_dictLock.EnterReadLock();
			try
			{
				object value;
				if (!_dict.TryGetValue(key, out value))
				{
					return defaultValue;
				}
				if (value == null)
				{
					return (float)value;
				}
				Type type = value.GetType();
				if (type == typeof(int))
				{
					return (int)value;
				}
				if (type == typeof(float))
				{
					return (float)value;
				}
				if (type == typeof(string))
				{
					return float.Parse((string)value);
				}
				throw new NotSupportedException(string.Format("Unknown type {0}", value.GetType()));
			}
			finally
			{
				_dictLock.ExitReadLock();
			}
		}

		public void SetString(string key, string value)
		{
			Set(key, value ?? string.Empty);
		}

		public void SetInt(string key, int value)
		{
			Set(key, value);
		}

		public void SetFloat(string key, float value)
		{
			Set(key, value);
		}

		public void DeleteKey(string key)
		{
			_dictLock.EnterWriteLock();
			try
			{
				_dict.Remove(key);
			}
			finally
			{
				_dictLock.ExitWriteLock();
			}
		}

		public void DeleteAll()
		{
			_dictLock.EnterWriteLock();
			try
			{
				_dict.Clear();
			}
			finally
			{
				_dictLock.ExitWriteLock();
			}
		}

		public bool HasKey(string key)
		{
			_dictLock.EnterReadLock();
			try
			{
				return _dict.ContainsKey(key);
			}
			finally
			{
				_dictLock.ExitReadLock();
			}
		}

		public void WriteAsXml(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			string text = path + ".tmp";
			try
			{
				using (FileStream stream = File.OpenWrite(text))
				{
					WriteAsXml(stream);
				}
				File.Delete(path);
				File.Move(text, path);
			}
			finally
			{
				File.Delete(text);
			}
		}

		public void WriteAsXml(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			_dictLock.EnterReadLock();
			try
			{
				XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
				xmlWriterSettings.Indent = true;
				xmlWriterSettings.Encoding = new UTF8Encoding(false);
				XmlWriterSettings settings = xmlWriterSettings;
				using (XmlWriter xmlWriter = XmlWriter.Create(stream, settings))
				{
					xmlWriter.WriteStartDocument(true);
					xmlWriter.WriteStartElement("map");
					xmlWriter.WriteAttributeString("version", "1");
					foreach (KeyValuePair<string, object> item in _dict)
					{
						string key = item.Key;
						object value = item.Value;
						Type type = ((value == null) ? typeof(string) : value.GetType());
						if (type == typeof(int))
						{
							xmlWriter.WriteStartElement("int");
							xmlWriter.WriteAttributeString("name", key);
							xmlWriter.WriteAttributeString("value", value.ToString());
							xmlWriter.WriteEndElement();
							continue;
						}
						if (type == typeof(float))
						{
							xmlWriter.WriteStartElement("float");
							xmlWriter.WriteAttributeString("name", key);
							xmlWriter.WriteAttributeString("value", value.ToString());
							xmlWriter.WriteEndElement();
							continue;
						}
						if (type == typeof(string))
						{
							xmlWriter.WriteStartElement("string");
							xmlWriter.WriteAttributeString("name", key);
							xmlWriter.WriteString(((string)value) ?? string.Empty);
							xmlWriter.WriteEndElement();
							continue;
						}
						throw new NotSupportedException(string.Format("Unknown type {0}", type));
					}
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndDocument();
				}
			}
			finally
			{
				_dictLock.ExitReadLock();
			}
		}

		private void ReadFromXml(Stream stream)
		{
			XPathDocument xPathDocument = new XPathDocument(stream);
			XPathNavigator xPathNavigator = xPathDocument.CreateNavigator();
			XPathNodeIterator iter = xPathNavigator.Select("/map/string|/map/int|/map/float");
			foreach (XPathNavigator item in Traverse(iter))
			{
				string attribute = item.GetAttribute("name", string.Empty);
				string attribute2 = item.GetAttribute("value", string.Empty);
				switch (item.Name)
				{
				case "string":
					_dict[attribute] = item.Value;
					break;
				case "int":
					_dict[attribute] = int.Parse(attribute2);
					break;
				case "float":
					_dict[attribute] = float.Parse(attribute2);
					break;
				default:
					throw new NotSupportedException(string.Format("Unknown node type {0}", item.Name));
				}
			}
		}

		private void Set<T>(string key, T value)
		{
			_dictLock.EnterWriteLock();
			try
			{
				_dict[key] = value;
			}
			finally
			{
				_dictLock.ExitWriteLock();
			}
		}
	}
}
