using System;
using System.Net;
using System.Net.Sockets;
using System.Net.NetworkInformation;

namespace AMDaemon {
	public class AimeLAN {
		private int _port = 50121;
		private Socket _socket = null;

		public string luid = null;
		public byte[] idmpmm = null;
		private byte[] _buf = new byte[512];
		private uint _color = 0;

		public AimeLAN(int port) {
			_port = port;
		}

		private static IPAddress makeBroadcastAddress(IPAddress address, IPAddress subnetMask)
		{
			byte[] addr = address.GetAddressBytes();
			byte[] mask = subnetMask.GetAddressBytes();
			byte[] bcaddr = new byte[addr.Length];
			for (int i = 0; i < bcaddr.Length; i++)
			{
				bcaddr[i] = (byte)(addr[i] | (mask[i] ^ 0xFFu));
			}
			return new IPAddress(bcaddr);
		}

		public void Bind() {
			luid = null;
			idmpmm = null;
			try {
				_socket?.Dispose();
				_socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
				_socket.Bind(new IPEndPoint(IPAddress.Any, _port));
			} catch (Exception) {
				_socket.Dispose();
				_socket = null;
			}
		}

		public void Unbind() {
			if (_socket != null) {
				_socket.Close();
				_socket.Dispose();
				_socket = null;
			}
		}

		public bool TryRead() {
			try {
				if (_socket == null || !_socket.Poll(0, SelectMode.SelectRead)) {
					return false;
				}
				EndPoint peer = new IPEndPoint(0L, 0);
				int nread = _socket.ReceiveFrom(_buf, ref peer);
				if (nread <= 0) {
					return false;
				}
				if ((char)_buf[0] == 'H') {
					// Reader hello
					SendSetColor(_color);
					return false;
				}
				if ((char)_buf[0] == 'F' && nread == 17) {
					// Felica Found
					idmpmm = new byte[16];
					Array.Copy(_buf, 1, idmpmm, 0, 16);
					return true;
				}
				if ((char)_buf[0] == 'A' && nread == 11) {
					// Mifare AiMe Found
					byte[] luiddata = new byte[10];
					Array.Copy(_buf, 1, luiddata, 0, 10);
					luid = Utils.bin2hex(luiddata);
					return true;
				}
				return false;
			} catch (Exception) {
				return false;
			}
		}

		public void SendSetColor(uint rgba) {
			_color = rgba;
			byte[] payload = new byte[5];
			payload[0] = (byte) 'C';
			payload[1] = (byte)((rgba >> 24) & 0xff);
			payload[2] = (byte)((rgba >> 16) & 0xff);
			payload[3] = (byte)((rgba >> 8) & 0xff);
			payload[4] = (byte)((rgba >> 0) & 0xff);
			SendPacket(payload);
		}

		private void SendPacket(byte[] payload) {
			try {
				Socket sock = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
				sock.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.Broadcast, 1);
				IPEndPoint addrTo = new IPEndPoint(0L, _port);

				foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces()) {
					if (adapter.NetworkInterfaceType == NetworkInterfaceType.Loopback)
						continue;
					if (!adapter.Supports(NetworkInterfaceComponent.IPv4))
						continue;
					if (adapter.OperationalStatus != OperationalStatus.Up)
						continue;
					var ifprops = adapter.GetIPProperties();
					foreach (var addr in ifprops.UnicastAddresses) {
						if (addr.Address.AddressFamily != AddressFamily.InterNetwork)
							continue;
						var comps = addr.Address.GetAddressBytes();
						if (comps[0] == 169 && comps[1] == 254)
							continue;

						addrTo.Address = makeBroadcastAddress(addr.Address, addr.IPv4Mask);
						sock.SendTo(payload, addrTo);
					}
				}
			} catch (Exception) { }
		}
	}
}