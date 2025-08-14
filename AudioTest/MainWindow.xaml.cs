using Microsoft.UI.Xaml;
using NAudio.CoreAudioApi;
using NAudio.Lame;
using System.Diagnostics;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AudioTest
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        private WasapiCapture? _wasapiCapture;
        private LameMP3FileWriter? _lameWriter;

        public MainWindow()
        {
            InitializeComponent();
            this.Activated += MainWindow_Activated;
            this.Closed += MainWindow_Closed;
        }

        private void MainWindow_Activated(object sender, WindowActivatedEventArgs args)
        {
            if (_wasapiCapture != null || _lameWriter != null)
            {
                return;
            }

            // 録音ファイルの保存先を指定
            string outputFilePath = "C:\\Users\\ygkiy\\Desktop\\audio\\microphone_recording.mp3";

            // WASAPIを使用するデバイスのリストを取得
            var enumerator = new MMDeviceEnumerator();

            // 録音デバイス（マイク）を選択する
            // ここでは、デフォルトのキャプチャデバイスを使用する例
            var captureDevice = enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Console);
            Debug.WriteLine($"選択されたデバイス: {captureDevice.FriendlyName}");

            // WASAPIでマイク入力をキャプチャするためのオブジェクトを作成
            _wasapiCapture = new WasapiCapture(captureDevice);
            _lameWriter = new LameMP3FileWriter(outputFilePath, _wasapiCapture.WaveFormat, 128);

            _wasapiCapture.DataAvailable += (s, a) =>
            {
                // 取得した音声データをファイルに書き込む
                Debug.WriteLine($"録音中: {a.BytesRecorded} bytes");
                _lameWriter.Write(a.Buffer, 0, a.BytesRecorded);
            };
            _wasapiCapture.StartRecording();
        }

        private void MainWindow_Closed(object sender, WindowEventArgs args)
        {
            Debug.WriteLine("ウィンドウが閉じられました。録音を停止します。");
            _wasapiCapture?.StopRecording();
            if (_wasapiCapture != null)
            {
                _wasapiCapture.Dispose();
                _wasapiCapture = null;

                if (_lameWriter != null)
                {
                    _lameWriter.Dispose();
                    _lameWriter = null;
                }
            }
        }
    }
}
