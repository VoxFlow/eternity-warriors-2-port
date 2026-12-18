// CD-022 (COMPAT_DEBT.md), PLATFORM_ADAPTER (user decision 2026-11-05, "Move it off-thread"; B35): the Photon region ping
// (PingCloudRegions.PingRegion, shipped PUN 1.x code) resolved each region host with a synchronous Dns.GetHostAddresses on the
// main thread: 120-191 ms frozen per region on the first launch of a profile (Reports/Hitch/README.md). This runs the same lookup
// on a worker thread; the coroutine waits for it frame by frame. Result rule unchanged from PingCloudRegions.ResolveHost: the
// first IPv4 address as text, string.Empty when there is none or the lookup throws (same log line).
using System;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

public static class EW2AsyncDns
{
	public sealed class Lookup
	{
		volatile bool m_Done;
		string m_Result = string.Empty;
		string m_Error;

		public bool Done { get { return m_Done; } }

		// read once Done; logs a failure on the main thread as ResolveHost did
		public string Result
		{
			get
			{
				if (m_Error != null)
				{
					Debug.Log(m_Error);
					m_Error = null;
				}
				return m_Result;
			}
		}

		internal void Finish(IAsyncResult ar)
		{
			try
			{
				IPAddress[] hostAddresses = Dns.EndGetHostAddresses(ar);
				foreach (IPAddress iPAddress in hostAddresses)
				{
					if (iPAddress != null && iPAddress.AddressFamily == AddressFamily.InterNetwork)
					{
						m_Result = iPAddress.ToString();
						break;
					}
				}
			}
			catch (Exception ex)
			{
				m_Error = "Exception caught! " + ex.Source + " Message: " + ex.Message;
			}
			m_Done = true;
		}

		internal void Fail(Exception ex)
		{
			m_Error = "Exception caught! " + ex.Source + " Message: " + ex.Message;
			m_Done = true;
		}
	}

	public static Lookup Begin(string hostString)
	{
		Lookup l = new Lookup();
		try
		{
			Dns.BeginGetHostAddresses(hostString, l.Finish, null);
		}
		catch (Exception ex)
		{
			l.Fail(ex);
		}
		return l;
	}
}
