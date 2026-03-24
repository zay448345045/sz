using System;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace AMDaemon
{
	static class AimeHello
	{
		private enum AimeDBCommand
		{
			FeliCaLookupRequest     = 0x0001,
			FeliCaLookupResponse    = 0x0003,
			LookupRequest           = 0x0004,
			LookupResponse          = 0x0006,
			RegisterRequest         = 0x0005,
			RegisterResponse        = 0x0006,
			LogRequest              = 0x0009,
			LogResponse             = 0x000a,
			CampaignRequest         = 0x000b,
			CampaignResponse        = 0x000c,
			TouchRequest            = 0x000d,
			TouchResponse           = 0x000e,
			Lookup2Request          = 0x000f,
			Lookup2Response         = 0x0010,
			FeliCaLookup2Request    = 0x0011,
			FeliCaLookup2Response   = 0x0012,
			Touch2Request           = 0x0013,
			Touch2Response          = 0x0014,
			HelloRequest            = 0x0064,
			HelloResposne           = 0x0065,
			GoodbyeRequest          = 0x0066,
		}

		private static ushort buf_read16le(byte[] buf, int offset) {
			return (ushort) (((uint)buf[offset]) | (((uint)buf[offset+1]) << 8));
		}

		private static uint buf_read32le(byte[] buf, int offset) {
			return ((uint)buf[offset]) | (((uint)buf[offset+1]) << 8) | (((uint)buf[offset+2]) << 16) | (((uint)buf[offset+3]) << 24);
		}

		private static void buf_set16le(byte[] buf, int offset, ushort value) {
			buf[offset] = (byte)(value & 0xff);
			buf[offset+1] = (byte)(value >> 8);
		}

		private static void buf_copy(byte[] buf, int offset, byte[] src) {
			Array.Copy(src, 0, buf, offset, src.Length);
		}

		private static void buf_copy(byte[] buf, int offset, string str) {
			byte[] src = Encoding.UTF8.GetBytes(str.ToCharArray());
			Array.Copy(src, 0, buf, offset, src.Length);
		}

		private static byte[] buf_extract(byte[] buf, int offset, int len) {
			byte[] ret = new byte[len];
			Array.Copy(buf, offset, ret, 0, len);
			return ret;
		}

		private static readonly byte[] aimedb_key = Encoding.ASCII.GetBytes("Copyright(C)SEGA");
		private static readonly RijndaelManaged cipher = new RijndaelManaged()
		{
			Key = aimedb_key,
			Mode = CipherMode.ECB,
			Padding = PaddingMode.None,
			KeySize = 128,
			BlockSize = 128,
			IV = new byte[16]
		};

		public static string aimedb_host => STConfig.segatools.getValue("dns", "aimedb", STConfig.segatools.getValue("dns", "default", "localhost"));
		public static int aimedb_port = 22345;
		private static TcpClient Sock = null;
		private static void GetStream(Action<NetworkStream> then, Action<Exception> error)
		{
			if (Sock == null || !Sock.Connected)
			{
				try
				{
					Sock?.Close();
				} catch(Exception e)
				{
					UDebug.WriteLine("AimeHello: failed to close stale connection: " + e);
				}
				try
				{
					Sock = new TcpClient();
					Sock.SendTimeout = 5000;
					Sock.ReceiveTimeout = 5000;
					Sock.BeginConnect(aimedb_host, aimedb_port, (IAsyncResult ar) =>
					{
						Sock.EndConnect(ar);
						then(Sock.GetStream());
					}, null);
				} catch(Exception e)
				{
					error(e);
				}
			} else
			{
				then(Sock.GetStream());
			}
		}

		public static void ResetConnection() {
			Sock?.Dispose();
			Sock = null;
		}

		private static void MakeRequest(byte[] req, Action<byte[]> then, Action<Exception> error)
		{
			GetStream((NetworkStream stream) =>
			{
				try
				{
					stream.BeginWrite(EncryptPacket(req), 0, req.Length, (IAsyncResult ar) =>
					{
						stream.EndWrite(ar);
					}, null);
					byte[] rsp = new byte[0x200];
					stream.BeginRead(rsp, 0, 16, (IAsyncResult ar) =>
					{
						stream.EndRead(ar);
						byte[] hdr = DecryptPacket(rsp, 0, 16);
						int rsplen = buf_read16le(hdr, 6);
						if (buf_read16le(hdr, 0) != 0xa13e || (rsplen & 0xf) != 0)
						{
							error(new Exception("Malformed server response"));
							stream.Close();
							return;
						}
						try
						{
							stream.BeginRead(rsp, 16, rsplen - 16, (IAsyncResult ar2) =>
							{
								stream.EndRead(ar2);
								then(DecryptPacket(rsp));
							}, null);
						} catch(Exception e)
						{
							error(e);
						}
					}, null);
				} catch (Exception e)
				{
					error(e);
				}
			}, error);
		}

		internal static byte[] EncryptPacket(byte[] data, int offset = 0, int len = 0) {
			if (offset < 0)
				offset = data.Length + offset;
			if (len <= 0)
				len = data.Length - offset + len;

			var evp = cipher.CreateEncryptor(aimedb_key, null);
			var ctext = evp.TransformFinalBlock(data, offset, len);
			return ctext;
		}

		internal static byte[] DecryptPacket(byte[] data, int offset = 0, int len = 0) {
			if (offset < 0)
				offset = data.Length + offset;
			if (len <= 0)
				len = data.Length - offset + len;

			var evp = cipher.CreateDecryptor(aimedb_key, null);
			var ptext = evp.TransformFinalBlock(data, offset, len);
			return ptext;
		}

		public static void Lookup2(byte[] luid, byte[] uid, Action<uint> then, Action<Exception> error)
		{
			byte[] req = new byte[0x30];
			buf_set16le(req, 0, 0xa13e); // magic1
			buf_set16le(req, 2, 0x0103); // magic2
			buf_set16le(req, 4, (ushort)AimeDBCommand.Lookup2Request); // cmd
			buf_set16le(req, 6, 0x30); // length
			buf_copy   (req, 0x0a, System.GameId); // req2_gameId
			buf_copy   (req, 0x14, System.KeychipId.ShortValue); // req2_keychipId
			buf_copy   (req, 0x20, luid); // req2_luid
			buf_copy   (req, 0x2c, uid); // req2_uid
			MakeRequest(req, (byte[] rsp) =>
			{
				if (buf_read16le(rsp, 4) != (ushort)AimeDBCommand.Lookup2Response) {
					error(new Exception("Invalid lookup2 response"));
					return;
				}
				then(buf_read32le(rsp, 0x20));
			}, error);
		}

		public static void FeliCaLookup2(byte[] idmpmm, Action<byte[], uint> then, Action<Exception> error)
		{
			byte[] req = new byte[0x70];
			buf_set16le(req, 0, 0xa13e); // magic1
			buf_set16le(req, 2, 0x0103); // magic2
			buf_set16le(req, 4, (ushort)AimeDBCommand.FeliCaLookup2Request); // cmd
			buf_set16le(req, 6, 0x70); // length
			buf_copy   (req, 0x0a, System.GameId); // req2_gameId
			buf_copy   (req, 0x14, System.KeychipId.ShortValue); // req2_keychipId
			buf_copy   (req, 0x30, idmpmm); // req2_idm, req2_pmm
			MakeRequest(req, (byte[] rsp) =>
			{
				if (buf_read16le(rsp, 4) != (ushort)AimeDBCommand.FeliCaLookup2Response) {
					error(new Exception("Invalid felicalookup2 response"));
					return;
				}
				then(buf_extract(rsp, 0x2c, 10), buf_read32le(rsp, 0x20));
			}, error);
		}

		public static void Register(byte[] luid, Action<uint> then, Action<Exception> error)
		{
			byte[] req = new byte[0x30];
			buf_set16le(req, 0, 0xa13e); // magic1
			buf_set16le(req, 2, 0x0103); // magic2
			buf_set16le(req, 4, (ushort)AimeDBCommand.RegisterRequest); // cmd
			buf_set16le(req, 6, 0x30); // length
			buf_copy   (req, 0x0a, System.GameId); // req2_gameId
			buf_copy   (req, 0x14, System.KeychipId.ShortValue); // req2_keychipId
			buf_copy   (req, 0x20, luid); // req2_luid
			MakeRequest(req, (byte[] rsp) =>
			{
				if (buf_read16le(rsp, 4) != (ushort)AimeDBCommand.RegisterResponse) {
					error(new Exception("Invalid register response"));
					return;
				}
				then(buf_read32le(rsp, 0x20));
			}, error);
		}

		public static void GetCampaign(Action<byte[]> then, Action<Exception> error) {
			byte[] req = new byte[0x30];
			buf_set16le(req, 0, 0xa13e); // magic1
			buf_set16le(req, 2, 0x0103); // magic2
			buf_set16le(req, 4, (ushort)AimeDBCommand.CampaignRequest); // cmd
			buf_set16le(req, 6, 0x30); // length
			buf_copy   (req, 0x0a, System.GameId); // req2_gameId
			buf_copy   (req, 0x14, System.KeychipId.ShortValue); // req2_keychipId
			MakeRequest(req, (byte[] rsp) =>
			{
				if (buf_read16le(rsp, 4) != (ushort)AimeDBCommand.CampaignResponse) {
					error(new Exception("Invalid campaign response"));
					return;
				}
				then(rsp);
			}, error);
		}
	}
}
