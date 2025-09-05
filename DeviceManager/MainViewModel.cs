// Wpf/MainViewModel.cs
using Device.Abstractions;
using Device.Core;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Device
{
    public sealed class DeviceStatusVm : INotifyPropertyChanged
    {
        private string _id = "";
        public string Id
        {
            get => _id;
            set => Set(ref _id, value);
        }

        private string _state = "";
        public string State
        {
            get => _state;
            set => Set(ref _state, value);
        }

        private string _detail = "";
        public string Detail
        {
            get => _detail;
            set => Set(ref _detail, value);
        }

        private string _Comm = "";
        public string Comm
        {
            get => _Comm;
            set => Set(ref _Comm, value);
        }

        private bool _isHealthy;
        public bool IsHealthy
        {
            get => _isHealthy;
            set => Set(ref _isHealthy, value);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void Raise([CallerMemberName] string? n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

        private bool Set<T>(ref T field, T value, [CallerMemberName] string? n = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            Raise(n);
            return true;
        }
    }

    public sealed class MainViewModel : INotifyPropertyChanged
    {
        private readonly DeviceManager _mgr;

        public ObservableCollection<DeviceStatusVm> Devices { get; } = new();

        public ICommand ReadWeightCmd { get; }
        public ICommand PrintTextCmd { get; }
        public ICommand PrintCutCmd { get; }
        public ICommand PrintQRCmd { get; }

        public MainViewModel(DeviceManager mgr)
        {
            _mgr = mgr;
            //_mgr.StatusUpdated += OnStatusUpdated;
            _mgr.StatusUpdated += (id, sn) =>
            {
                try
                {
                    App.Current.Dispatcher.BeginInvoke(() =>
                    {
                        var vm = Find(id);
                        if (vm == null)
                        {
                            vm = new DeviceStatusVm { Id = id };
                            Devices.Add(vm);
                        }
                        vm.State = sn.IsPortError ? "연결 오류" : "연결 정상";
                        vm.Comm = sn.IsCommError ? "통신 오류" : "통신 정상";
                        List<string> message = new List<string>();
                        foreach (var alarm in sn.Alarms ?? [])
                        {
                            if (alarm.Severity >= Severity.Warning)
                                message.Add(alarm.Message);
                        }

                        vm.Detail = string.Join(", ", message);
                        //vm.IsHealthy = sn.IsCommError == false;
                    });
                }
                catch { }
            };

            // QR 이벤트 구독 → UI 스레드로 안전하게 반영
            //_mgr.QrReceived += OnStatusUpdated;

            // 데모용 장치 등록
            _ = InitDemoAsync();

            ReadWeightCmd = new Relay(async _ =>
            {
                await _mgr.SendAsync("qr-1", new DeviceCommand("Scan.TriggerOn"));
                var res = await _mgr.SendAsync("qr-1", new DeviceCommand("Scan.Once"));
                await _mgr.SendAsync("qr-1", new DeviceCommand("Scan.TriggerOff"));
                // TODO: 결과를 UI에 표기 (메시지/로그)

                var code = res.Data!;
                Debug.WriteLine($"Scanned code: {(string)code}");
            });

            PrintTextCmd = new Relay(async _ =>
            {
                var res = await _mgr.SendAsync("prn-1", new DeviceCommand("PrintText", "\n\n\n\n\n\n\n"));
                Debug.WriteLine($"{res.Success} {res.Message}");
            });

            PrintQRCmd = new Relay(async _ =>
            {
                var res = await _mgr.SendAsync("prn-1", new DeviceCommand("QR", "한글 테스트\r\n"));
                Debug.WriteLine($"{res.Success} {res.Message}");
            });

            PrintCutCmd = new Relay(async _ =>
            {
                var res = await _mgr.SendAsync("prn-1", new DeviceCommand("Cut", new byte[] { 0x1B, 0x69 }));
                Debug.WriteLine($"{res.Success} {res.Message}");
            });
        }

        private Task InitDemoAsync()
        {
            _mgr.Connected += n => Debug.WriteLine($"[+] {n} connected");
            _mgr.Disconnected += n => Debug.WriteLine($"[-] {n} disconnected");
            _mgr.Faulted += (n, e) => Debug.WriteLine($"[!] {n} fault: {e.Message}");
            _mgr.StatusUpdated += (n, st) => Debug.WriteLine($"[**] {n} => {st.IsCommError == false}");

            _ = _mgr.AddAsync(new DeviceDescriptor("prn-1", "PRN-ABC", "SERIAL", "COM3@19200", "", 3000, true));
            _ = _mgr.AddAsync(new DeviceDescriptor("qr-1", "QR-ABC", "SERIAL", "COM4@9600", "", 3000, true)); // 폴링 불필요

            return Task.CompletedTask;
        }
        private DeviceStatusVm? Find(string id)
        {
            foreach (var x in Devices) if (x.Id == id) return x;
            return null;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void Raise([CallerMemberName] string? n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }

    public sealed class Relay : ICommand
    {
        private readonly System.Func<object?, Task> _exec;
        public Relay(System.Func<object?, Task> exec) => _exec = exec;
        public event System.EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => true;
        public async void Execute(object? parameter) => await _exec(parameter);
    }
}
