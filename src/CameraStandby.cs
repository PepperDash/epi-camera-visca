#nullable disable

using System;

namespace ViscaCameraPlugin
{
	/// <summary>
	/// Decides whether a camera should be awake, for a camera whose power command is its privacy
	/// mode: asleep it turns away, stops its picture and refuses every other command.
	/// </summary>
	/// <remarks>
	/// Privacy and power are two reasons for the camera to be asleep, and it is awake only when
	/// neither applies. So powering a room on does not wake a camera that is private, and ending
	/// privacy does not wake one that was powered off. Nothing here refers to Crestron types, so
	/// it can be tested off a processor.
	/// </remarks>
	public class CameraStandby
	{
		/// <summary>How many times in a row a camera that has not woken is told again</summary>
		public const int WakeRetries = 3;

		private readonly Action<bool> _sendPower;
		private readonly Action<int> _sendPreset;
		private readonly Action<string> _warn;

		private readonly object _lock = new object();
		private bool _isPrivate;
		private bool? _powerWanted;
		private bool? _reportedAwake;
		private bool _waking;
		private int _wakeRetries;
		private int? _heldPreset;

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="sendPower">sends the camera's power command, and asks for its state shortly after</param>
		/// <param name="sendPreset">recalls a preset</param>
		/// <param name="warn">reports a camera that is not doing as it is told</param>
		public CameraStandby(Action<bool> sendPower, Action<int> sendPreset, Action<string> warn)
		{
			_sendPower = sendPower;
			_sendPreset = sendPreset;
			_warn = warn;
		}

		private bool ShouldSleep { get { return _isPrivate || _powerWanted == false; } }

		/// <summary>
		/// Turns privacy on or off
		/// </summary>
		public void SetPrivacy(bool on)
		{
			lock (_lock)
			{
				// Asleep before anything here told it to be, as after a program restart: that is
				// how privacy should leave it.
				if (on && _powerWanted == null && _reportedAwake == false) _powerWanted = false;

				_isPrivate = on;
				Send();
			}
		}

		/// <summary>
		/// Powers the camera on or off, for any reason other than privacy
		/// </summary>
		public void SetPower(bool on)
		{
			lock (_lock)
			{
				_powerWanted = on;
				Send();
			}
		}

		/// <summary>
		/// Recalls a preset, once the camera is awake to hear it
		/// </summary>
		/// <returns>false if the camera is asleep, so the preset was dropped</returns>
		public bool RecallPreset(int preset)
		{
			lock (_lock)
			{
				if (ShouldSleep) return false;

				if (_waking) _heldPreset = preset;
				else _sendPreset(preset);
				return true;
			}
		}

		/// <summary>
		/// Takes the camera's answer to a power inquiry. While it is changing it does not answer
		/// until it has finished.
		/// </summary>
		public void Reported(bool awake)
		{
			lock (_lock)
			{
				_reportedAwake = awake;

				if (ShouldSleep)
				{
					// Every time, for as long as it lasts: a camera that restarts comes back awake.
					if (!awake) return;
					_warn("The camera is awake but should be private or off; sending it again");
					_sendPower(false);
					return;
				}

				if (awake)
				{
					_waking = false;
					_wakeRetries = 0;
					if (_heldPreset == null) return;
					var preset = _heldPreset.Value;
					_heldPreset = null;
					_sendPreset(preset);
					return;
				}

				// Only one this told to wake. Anything else may have been put to sleep on purpose.
				if (!_waking || _wakeRetries >= WakeRetries) return;
				_wakeRetries++;
				_warn("The camera has not woken; sending it again");
				_sendPower(true);
			}
		}

		private void Send()
		{
			_heldPreset = null;
			_wakeRetries = 0;
			_waking = !ShouldSleep;
			_sendPower(!ShouldSleep);
		}
	}
}
