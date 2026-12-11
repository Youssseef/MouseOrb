using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace MouseOrb.Core
{
    public sealed class SingleInstanceCoordinator : IDisposable
    {
        private const string MutexName = "Local\\MouseOrb_SingleInstance_Mutex";
        private const string EventName = "Local\\MouseOrb_ShowSettings_Event";

        private Mutex? _mutex;
        private EventWaitHandle? _showEvent;
        private Thread? _listenerThread;
        private volatile bool _isRunning = true;

        public bool TryAcquire(Action onShowRequested)
        {
            bool isNewInstance = false;
            try
            {
                _mutex = new Mutex(true, MutexName, out isNewInstance);
            }
            catch (AbandonedMutexException)
            {
                isNewInstance = true;
            }

            if (!isNewInstance)
            {
                App.Log("[SingleInstance] Secondary instance detected. Signaling existing instance...");
                bool signaled = false;
                try
                {
                    using var existingEvent = EventWaitHandle.OpenExisting(EventName);
                    existingEvent.Set();
                    signaled = true;
                    App.Log("[SingleInstance] Successfully signaled existing instance.");
                }
                catch (Exception ex)
                {
                    App.Log($"[SingleInstance] Signal error: {ex.Message}");
                }

                var currentPid = Process.GetCurrentProcess().Id;
                var others = Process.GetProcessesByName("MouseOrb").Where(p => p.Id != currentPid).ToList();
                if (others.Count > 0 && signaled)
                {
                    App.Log("[SingleInstance] Active instance acknowledged signal. Exiting secondary process.");
                    return false;
                }

                App.Log("[SingleInstance] No active responsive instance found. Recovering leadership.");
            }

            try
            {
                _showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, EventName);
                _listenerThread = new Thread(() =>
                {
                    while (_isRunning)
                    {
                        try
                        {
                            if (_showEvent.WaitOne(400))
                                onShowRequested();
                        }
                        catch { }
                    }
                })
                {
                    IsBackground = true,
                    Name = "MouseOrb_ShowSettings_Listener"
                };
                _listenerThread.Start();
            }
            catch (Exception ex)
            {
                App.Log($"[SingleInstance] Listener init error: {ex.Message}");
            }

            return true;
        }

        public void Dispose()
        {
            _isRunning = false;
            _showEvent?.Dispose();
            if (_mutex != null)
            {
                try { _mutex.ReleaseMutex(); } catch { }
                _mutex.Dispose();
                _mutex = null;
            }
        }
    }
}
