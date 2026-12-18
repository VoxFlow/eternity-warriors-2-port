using System;
using System.Collections.Generic;
using System.Linq;
using Glu.Plugins.AMiscUtils;

namespace Glu.Plugins.AJavaTools_Private
{
	public class Licensing
	{
		private interface ILicensingImplementation
		{
			string GetApplicationName();

			string GetPluginsLicenses(string appName);
		}

		private class LicensingDummy : ILicensingImplementation
		{
			public string GetApplicationName()
			{
				return "dummy";
			}

			public string GetPluginsLicenses(string appName)
			{
				return null;
			}
		}

		private class LicensingAndroid : ILicensingImplementation
		{
			public string GetApplicationName()
			{
				return AJavaTools.UI.GetString("app_name");
			}

			public string GetPluginsLicenses(string appName)
			{
				IList<string> list = new string[10] { "aads", "ainapppurchase", "ajavatools", "amiscutils", "anotificationmanager", "asocial", "astats", "aunitybuilder", "aunityinstaller", "gwallethelper" };
				List<string> list2 = new List<string>();
				foreach (string item in list)
				{
					IList<string> stringArray = AJavaTools.UI.GetStringArray("{0}_licenses".Fmt(item), appName);
					list2.AddRange(stringArray);
				}
				return string.Join("\n\n", list2.Distinct().ToArray());
			}
		}

		private static ILicensingImplementation impl;

		private static ILicensingImplementation Implementation
		{
			get
			{
				if (impl == null)
				{
					impl = new LicensingAndroid();
				}
				return impl;
			}
		}

		public static string GetPluginsLicenses()
		{
			string applicationName = Implementation.GetApplicationName();
			return GetPluginsLicenses(applicationName);
		}

		public static string GetPluginsLicenses(string appName)
		{
			if (appName.IsEmpty())
			{
				throw new InvalidOperationException("Application name is empty");
			}
			string pluginsLicenses = Implementation.GetPluginsLicenses(appName);
			return pluginsLicenses ?? string.Empty;
		}
	}
}
