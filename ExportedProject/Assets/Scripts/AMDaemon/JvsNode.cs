using System;

namespace AMDaemon
{
	public sealed class JvsNode
	{
		public JvsSwitchInput SwitchInput { get; private set; }

		public JvsAnalogInput AnalogInput { get; private set; }

		public JvsRotaryInput RotaryInput { get; private set; }

		public JvsGeneralOutput GeneralOutput { get; private set; }

		internal JvsNode(IntPtr pointer)
		{
			SwitchInput = new JvsSwitchInput(Api.dontcare_ptr());
			AnalogInput = new JvsAnalogInput(Api.dontcare_ptr());
			RotaryInput = new JvsRotaryInput(Api.dontcare_ptr());
			GeneralOutput = new JvsGeneralOutput(Api.dontcare_ptr());
		}
	}
}
