using System;
using System.Collections.Concurrent;
using System.IO.Ports;
using System.Threading;

namespace InputVisualizer.RetroSpy
{
// warning: messy code. this is all very much a WIP. Still has some code for sharing a port which simply does not work and isn't really possible. At least not from my experience doing this or from research.
    public class ComPortForwarder : IDisposable
    {
        private readonly string _destPortName;
        private readonly int _baudRate;
        private readonly object _stateLock = new object();

        private SerialPort? _destPort;
        private BlockingCollection<byte[]>? _queue;
        private Thread? _worker;
        private volatile bool _running;

        public event EventHandler<byte[]>? DataForwarded;
        public event EventHandler? ConnectionChanged;

        public ComPortForwarder(string destPort, int baudRate = 115200)
        {
            _destPortName = destPort ?? string.Empty;
            _baudRate = baudRate;
        }

        public bool IsRunning => _running && _destPort != null && _destPort.IsOpen;

// start of data forwarding to new com port
        public bool Start(out string? error)
        {
            error = null;

            lock (_stateLock)
            {
                if (_running)
                {
                    return true;
                }

                if (string.IsNullOrWhiteSpace(_destPortName))
                {
                    error = "No forward COM port selected.";
                    return false;
                }

                try
                {
                    _destPort = new SerialPort(_destPortName, _baudRate)
                    {
                        Handshake = Handshake.None,
                        DtrEnable = true,
                        RtsEnable = true,
                        ReadTimeout = 50,
                        WriteTimeout = 500
                    };
                    _destPort.Open();
                }
                catch (Exception ex)
                {
                    try { _destPort?.Dispose(); } catch { }
                    _destPort = null;
                    error = ex.Message;
                    return false;
                }

                _queue = new BlockingCollection<byte[]>();
                _running = true;

                _worker = new Thread(WriterLoop)
                {
                    IsBackground = true,
                    Name = "ComPortForwarder:" + _destPortName
                };
                _worker.Start();
            }

            ConnectionChanged?.Invoke(this, EventArgs.Empty);
            return true;
        }

        public void Start()
        {
            Start(out _);
        }
        public void Forward(byte[]? data)
        {
            if (data == null || data.Length == 0)
            {
                return;
            }

            BlockingCollection<byte[]>? queue;
            lock (_stateLock)
            {
                queue = _queue;
                if (!_running || queue == null)
                {
                    return;
                }
            }

            try
            {
                queue.Add((byte[])data.Clone());
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void WriterLoop()
        {
            BlockingCollection<byte[]>? queue;
            SerialPort? port;
            lock (_stateLock)
            {
                queue = _queue;
                port = _destPort;
            }

            if (queue == null || port == null)
            {
                return;
            }

            try
            {
                while (true)
                {
                    byte[]? chunk;
                    try
                    {
                        if (!queue.TryTake(out chunk, 100))
                        {
                            if (queue.IsCompleted)
                            {
                                break;
                            }
                            continue;
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        break;
                    }

                    if (chunk == null || chunk.Length == 0)
                    {
                        continue;
                    }

                    try
                    {
                        port.Write(chunk, 0, chunk.Length);
                        DataForwarded?.Invoke(this, chunk);
                    }
                    catch (Exception)
                    {
                        // Drop this chunk and keep the forwarder alive.
                    }
                }
            }
            finally
            {
                lock (_stateLock)
                {
                    _running = false;
                }
            }
        }

        public void Stop()
        {
            BlockingCollection<byte[]>? queue;
            Thread? worker;
            SerialPort? port;

            lock (_stateLock)
            {
                _running = false;
                queue = _queue;
                worker = _worker;
                port = _destPort;
                _queue = null;
                _worker = null;
                _destPort = null;
            }

            if (queue != null)
            {
                try { queue.CompleteAdding(); } catch { }
            }

            if (worker != null && worker.IsAlive)
            {
                try { worker.Join(1500); } catch { }
            }

            try { port?.Close(); } catch { }
            try { port?.Dispose(); } catch { }

            ConnectionChanged?.Invoke(this, EventArgs.Empty);
        }

        public void Dispose()
        {
            Stop();
            GC.SuppressFinalize(this);
        }
    }
}
