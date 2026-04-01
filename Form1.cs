using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FakeInfoVideoTool
{
    public partial class Form1 : Form
    {
        private static readonly string BaseDir = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly string LibDir = Path.Combine(BaseDir, "Lib");
        private static readonly string DataDir = Path.Combine(BaseDir, "Lib", "Data");
        private static readonly string ConfigFile = Path.Combine(BaseDir, "Lib", "Data", "config.json");
        private static readonly string FfmpegPath = Path.Combine(BaseDir, "Lib", "ffmpeg.exe");
        private static readonly string FfprobePath = Path.Combine(BaseDir, "Lib", "ffprobe.exe");

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            InitializeFolders();
            LoadConfig();
        }

        
        private void InitializeFolders()
        {
            try
            {
                Directory.CreateDirectory(LibDir);
                Directory.CreateDirectory(DataDir);
                string outPath = Path.Combine(BaseDir, "Output");
                Directory.CreateDirectory(outPath);
                if (string.IsNullOrWhiteSpace(txtOutput.Text))
                    txtOutput.Text = outPath;
                if (string.IsNullOrWhiteSpace(txtConvOutput.Text))
                    txtConvOutput.Text = outPath;
            }
            catch { }
        }

        
        private void Log(string msg, System.Drawing.Color? color = null)
        {
            if (txtLog.InvokeRequired) { txtLog.BeginInvoke(new Action(() => Log(msg, color))); return; }
            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.SelectionLength = 0;
            txtLog.SelectionColor = color ?? System.Drawing.Color.LightGreen;
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}\r\n");
            txtLog.ScrollToCaret();
        }

        private void SetStatus(string s, bool busy = false)
        {
            if (lblStatus.InvokeRequired) { lblStatus.BeginInvoke(new Action(() => SetStatus(s, busy))); return; }
            lblStatus.Text = s;
            lblStatus.ForeColor = busy ? System.Drawing.Color.OrangeRed : System.Drawing.Color.Gray;
        }

        private void SetProgress(int v)
        {
            if (progressBar.InvokeRequired) { progressBar.BeginInvoke(new Action(() => SetProgress(v))); return; }
            progressBar.Value = Math.Clamp(v, 0, 100);
        }

        
        private string FindFfmpeg()
        {
            if (File.Exists(FfmpegPath)) return FfmpegPath;
            return "ffmpeg.exe";
        }
        private string FindFfprobe()
        {
            if (File.Exists(FfprobePath)) return FfprobePath;
            return "ffprobe.exe";
        }

        private async void Form1_Load(object? sender, EventArgs e)
        {
            SetStatus("Đang kiểm tra môi trường...");

            // Khởi tạo giá trị mặc định cho các ComboBox nếu chưa chọn
            if (cmbVideoCodec.SelectedIndex < 0) cmbVideoCodec.Text = "libx264";
            if (cmbAudioCodec.SelectedIndex < 0) cmbAudioCodec.Text = "copy";
            if (cmbPreset.SelectedIndex < 0) cmbPreset.Text = "medium";
            if (cmbResolution.SelectedIndex < 0) cmbResolution.Text = "1920x1080";
            if (cmbConvFormat.SelectedIndex < 0) cmbConvFormat.Text = "mp4";

            bool hasFfmpeg = File.Exists(FfmpegPath);
            if (!hasFfmpeg)
            {
                var (exit, _) = await RunFfmpegAsync("-version");
                if (exit != 0)
                {
                    Log(" CẢNH BÁO: Không tìm thấy ffmpeg.exe!", System.Drawing.Color.Yellow);
                    MessageBox.Show("Không tìm thấy ffmpeg.exe!\nHãy copy ffmpeg.exe vào thư mục 'Lib' để tool hoạt động tốt nhất.", "Thiếu FFmpeg", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            SetStatus("Sẵn sàng.");
        }

        
        private async Task<(int exit, string output)> RunFfmpegAsync(string args)
        {
            var psi = new ProcessStartInfo(FindFfmpeg(), args)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                StandardErrorEncoding = Encoding.UTF8,
                StandardOutputEncoding = Encoding.UTF8,
            };
            var sb = new StringBuilder();
            try
            {
                using var p = new Process { StartInfo = psi, EnableRaisingEvents = true };
                p.ErrorDataReceived += (_, e) => { if (e.Data != null) sb.AppendLine(e.Data); };
                p.OutputDataReceived += (_, e) => { if (e.Data != null) sb.AppendLine(e.Data); };
                p.Start();
                p.BeginErrorReadLine();
                p.BeginOutputReadLine();
                await p.WaitForExitAsync();
                return (p.ExitCode, sb.ToString());
            }
            catch (Exception ex)
            {
                return (-1, "Lỗi khởi chạy ffmpeg: " + ex.Message);
            }
        }

        
        private void btnBrowseInput_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog 
            { 
                Filter = "Video Files|*.mp4;*.mkv;*.avi;*.mov;*.wmv;*.flv;*.webm;*.ts;*.m4v|All Files|*.*", 
                Multiselect = true 
            };
            if (ofd.ShowDialog() == DialogResult.OK)
                txtInput.Text = string.Join("; ", ofd.FileNames);
        }

        private void btnBrowseOutput_Click(object sender, EventArgs e)
        {
            using var fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK) txtOutput.Text = fbd.SelectedPath;
        }

        private void btnOpenApp_Click(object sender, EventArgs e)
        {
            try { Process.Start("explorer.exe", BaseDir); } catch { }
        }

        private void btnOpenOut_Click(object sender, EventArgs e)
        {
            try { if (Directory.Exists(txtOutput.Text)) Process.Start("explorer.exe", txtOutput.Text); } catch { }
        }

        private void btnRandomDate_Click(object sender, EventArgs e)
        {
            var rng = new Random();
            var dt = DateTime.Now.AddDays(-rng.Next(1, 365)).AddHours(-rng.Next(0, 23)).AddMinutes(-rng.Next(0, 59));
            dtCreated.Value = dt;
            dtModified.Value = dt.AddMinutes(rng.Next(1, 120));
            Log("Đã tạo ngày ngẫu nhiên.");
        }

        
        private string BuildArgs(string inputFile, string outputFile)
        {
            var sb = new StringBuilder();
            if (chkTrim.Checked)
            {
                string ss = string.IsNullOrWhiteSpace(txtTrimStart.Text) ? "00:00:00" : txtTrimStart.Text;
                string to = string.IsNullOrWhiteSpace(txtTrimEnd.Text) ? "00:01:00" : txtTrimEnd.Text;
                sb.Append($"-ss {ss} -to {to} ");
            }
            sb.Append($"-i \"{inputFile}\" ");

            var vf = new System.Collections.Generic.List<string>();
            if (chkResize.Checked)
            {
                string res = string.IsNullOrWhiteSpace(cmbResolution.Text) ? "1920x1080" : cmbResolution.Text;
                vf.Add($"scale={res}");
            }
            if (chkWatermark.Checked && !string.IsNullOrWhiteSpace(txtWatermark.Text))
            {
                // Sử dụng font Arial hệ thống và thêm đổ bóng cho dễ nhìn trên mọi nền
                // Lưu ý: Trên Windows, FFmpeg drawtext cần thoát dấu : ở ổ đĩa C thành C\:
                vf.Add($"drawtext=fontfile='C\\:/Windows/Fonts/arial.ttf':text='{EscapeDrawtext(txtWatermark.Text)}':x={nudWmX.Value}:y={nudWmY.Value}:fontsize={nudWmSize.Value}:fontcolor=white:shadowcolor=black@0.6:shadowx=2:shadowy=2");
            }
            if (vf.Count > 0) sb.Append($"-vf \"{string.Join(",", vf)}\" ");

            if (chkReencode.Checked)
            {
                string vcodec = string.IsNullOrWhiteSpace(cmbVideoCodec.Text) ? "libx264" : cmbVideoCodec.Text;
                string acodec = string.IsNullOrWhiteSpace(cmbAudioCodec.Text) ? "copy" : cmbAudioCodec.Text;
                string preset = string.IsNullOrWhiteSpace(cmbPreset.Text) ? "medium" : cmbPreset.Text;

                sb.Append($"-c:v {vcodec} ");
                if (vcodec != "copy")
                    sb.Append($"-crf {nudCrf.Value} -preset {preset} ");
                sb.Append($"-c:a {acodec} ");
            }
            else
            {
                sb.Append(vf.Count > 0 ? "-c:v libx264 -preset veryfast -crf 23 " : "-c:v copy ");
                sb.Append("-c:a copy ");
            }

            if (chkRemoveAudio.Checked) sb.Append("-an ");
            if (chkFastStart.Checked) sb.Append("-movflags +faststart ");

            sb.Append($"-metadata title=\"{EscapeMeta(txtTitle.Text)}\" ");
            sb.Append($"-metadata artist=\"{EscapeMeta(txtArtist.Text)}\" ");
            sb.Append($"-metadata comment=\"{EscapeMeta(txtComment.Text)}\" ");
            sb.Append($"-metadata album=\"{EscapeMeta(txtAlbum.Text)}\" ");
            sb.Append($"-metadata date=\"{EscapeMeta(txtYear.Text)}\" ");
            if (chkUniqueHash.Checked) sb.Append($"-metadata encoded_by=\"{Guid.NewGuid():N}\" ");

            sb.Append($"-y \"{outputFile}\"");
            return sb.ToString();
        }

        private string GetLastLines(string text, int count = 3)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            var lines = text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" | ", lines.TakeLast(count));
        }

        private static string EscapeMeta(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            // Windows command line treats \" as a literal quote. 
            // If the string ends with \, we must double it to leave the closing quote alone.
            string escaped = s.Replace("\"", "\\\"");
            if (escaped.EndsWith("\\")) escaped += "\\";
            return escaped;
        }
        private static string EscapeDrawtext(string s) => s.Replace("\\", "\\\\").Replace("'", "\\'").Replace(":", "\\:");

        
        private async void btnProcess_Click(object sender, EventArgs e)
        {
            // Tách danh sách file bằng cả "; " và ";" để linh hoạt hơn
            string[] items = txtInput.Text.Split(new[] { "; ", ";" }, StringSplitOptions.RemoveEmptyEntries)
                                     .Select(f => f.Trim())
                                     .Where(f => File.Exists(f))
                                     .ToArray();
            if (items.Length == 0) { MessageBox.Show("Hãy chọn file hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            string outDir = txtOutput.Text.Trim();
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);

            double fakeSeconds = (double)(nudH.Value * 3600 + nudM.Value * 60 + nudS.Value);
            btnProcess.Enabled = false;
            txtLog.Clear();
            progressBar.Value = 0;
            Log($"[START] Xử lý {items.Length} file...", System.Drawing.Color.Cyan);

            int done = 0;
            using var sem = new SemaphoreSlim((int)nudThreads.Value);
            var tasks = items.Select(async raw =>
            {
                string f = raw.Trim();
                await sem.WaitAsync();
                try
                {
                    string ext = Path.GetExtension(f);
                    string name = Path.GetFileNameWithoutExtension(f);
                    string tmp = Path.Combine(outDir, $"_tmp_{Guid.NewGuid():n}{ext}");
                    string final = Path.Combine(outDir, name + "_faked" + ext);

                    string args = BuildArgs(f, tmp);
                    Log($"▶ {Path.GetFileName(f)}");
                    var (exit, output) = await RunFfmpegAsync(args);

                    if (exit == 0 && File.Exists(tmp))
                    {
                        bool patched = false;
                        if (ext.Equals(".mp4", StringComparison.OrdinalIgnoreCase) || 
                            ext.Equals(".mov", StringComparison.OrdinalIgnoreCase) ||
                            ext.Equals(".m4v", StringComparison.OrdinalIgnoreCase) ||
                            ext.Equals(".3gp", StringComparison.OrdinalIgnoreCase))
                        {
                            patched = fakeSeconds > 0 && Patcher.Run(tmp, fakeSeconds);
                        }

                        if (File.Exists(final)) File.Delete(final);
                        File.Move(tmp, final);
                        File.SetCreationTime(final, dtCreated.Value);
                        File.SetLastWriteTime(final, dtModified.Value);
                        Log($"  ✓ {Path.GetFileName(final)}{(patched ? " [patched]" : " [metadata]")}", System.Drawing.Color.LightGreen);
                    }
                    else
                    {
                        string err = GetLastLines(output);
                        Log($"  ✗ {Path.GetFileName(f)} — exit {exit}", System.Drawing.Color.OrangeRed);
                        if (!string.IsNullOrEmpty(err)) Log($"    Error: {err}", System.Drawing.Color.Yellow);
                        if (File.Exists(tmp)) File.Delete(tmp);
                    }
                    int n = Interlocked.Increment(ref done);
                    SetProgress(n * 100 / items.Length);
                }
                finally { sem.Release(); }
            });

            await Task.WhenAll(tasks);
            SetProgress(100);
            Log("[FINISH] Xong!", System.Drawing.Color.Cyan);
            btnProcess.Enabled = true;
            MessageBox.Show("Hoàn tất xử lý!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        
        private void btnConvBrowse_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = "All files|*.*", Multiselect = false };
            if (ofd.ShowDialog() == DialogResult.OK) txtConvInput.Text = ofd.FileName;
        }

        private void btnConvOutBrowse_Click(object sender, EventArgs e)
        {
            using var fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK) txtConvOutput.Text = fbd.SelectedPath;
        }

        private async void btnConvert_Click(object sender, EventArgs e)
        {
            if (!File.Exists(txtConvInput.Text)) { MessageBox.Show("Chọn file nguồn!"); return; }
            string ext = cmbConvFormat.Text;
            string outDir = txtConvOutput.Text;
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);
            string outFile = Path.Combine(outDir, Path.GetFileNameWithoutExtension(txtConvInput.Text) + "_converted." + ext);
            
            string args = ext == "gif" ? $"-i \"{txtConvInput.Text}\" -vf \"fps=15,scale=480:-1:flags=lanczos\" -loop 0 -y \"{outFile}\"" :
                         (ext is "mp3" or "aac" or "wav" or "flac" ? $"-i \"{txtConvInput.Text}\" -vn -y \"{outFile}\"" :
                         $"-i \"{txtConvInput.Text}\" -c copy -y \"{outFile}\"");

            btnConvert.Enabled = false;
            Log($"[CONVERT] → .{ext}");
            var (exit, output) = await RunFfmpegAsync(args);
            if (exit == 0) Log($"  ✓ Đã lưu: {outFile}", System.Drawing.Color.LightGreen);
            else Log($"  ✗ Thất bại: {GetLastLines(output)}", System.Drawing.Color.OrangeRed);
            btnConvert.Enabled = true;
        }

        private async void btnExtractAudio_Click(object sender, EventArgs e)
        {
            string[] items = txtInput.Text.Split(new[] { "; ", ";" }, StringSplitOptions.RemoveEmptyEntries).Where(f => File.Exists(f.Trim())).ToArray();
            if (items.Length == 0) { MessageBox.Show("Chọn file nguồn!"); return; }
            string outDir = txtOutput.Text;
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);

            foreach (string raw in items)
            {
                string f = raw.Trim();
                // Dùng .m4a thay vì .aac để tương thích tốt hơn với các trình phát
                string out_ = Path.Combine(outDir, Path.GetFileNameWithoutExtension(f) + "_audio.m4a");
                Log($"[AUDIO] {Path.GetFileName(f)}");
                // Ép kiểu sang aac để đảm bảo file m4a luôn hợp lệ
                var (exit, output) = await RunFfmpegAsync($"-i \"{f}\" -vn -c:a aac -b:a 192k -y \"{out_}\"");
                if (exit == 0) Log($"  ✓ {out_}", System.Drawing.Color.LightGreen);
                else Log($"  ✗ Thất bại: {GetLastLines(output)}", System.Drawing.Color.OrangeRed);
            }
        }

        private async void btnExtractFrame_Click(object sender, EventArgs e)
        {
            string[] items = txtInput.Text.Split(new[] { "; ", ";" }, StringSplitOptions.RemoveEmptyEntries).Where(f => File.Exists(f.Trim())).ToArray();
            if (items.Length == 0) { MessageBox.Show("Chọn file nguồn!"); return; }
            if (!double.TryParse(txtFrameTime.Text, out double t)) t = 0;
            string outDir = txtOutput.Text;
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);

            foreach (string raw in items)
            {
                string f = raw.Trim();
                string out_ = Path.Combine(outDir, Path.GetFileNameWithoutExtension(f) + $"_frame_{t}s.png");
                Log($"[FRAME] {Path.GetFileName(f)} @ {t}s");
                var (exit, output) = await RunFfmpegAsync($"-ss {t} -i \"{f}\" -frames:v 1 -y \"{out_}\"");
                if (exit == 0) Log($"  ✓ {out_}", System.Drawing.Color.LightGreen);
                else Log($"  ✗ Thất bại: {GetLastLines(output)}", System.Drawing.Color.OrangeRed);
            }
        }

        private async void btnGetInfo_Click(object sender, EventArgs e)
        {
            string[] items = txtInput.Text.Split(new[] { "; ", ";" }, StringSplitOptions.RemoveEmptyEntries).Where(f => File.Exists(f.Trim())).ToArray();
            if (items.Length == 0) { MessageBox.Show("Chọn file nguồn!"); return; }

            string ffprobe = FindFfprobe();
            foreach (string raw in items)
            {
                string f = raw.Trim();
                Log($"[INFO] {Path.GetFileName(f)}", System.Drawing.Color.Cyan);
                var psi = new ProcessStartInfo(ffprobe, $"-v quiet -print_format json -show_streams -show_format \"{f}\"")
                {
                    CreateNoWindow = true, UseShellExecute = false, RedirectStandardOutput = true
                };
                try
                {
                    using var p = Process.Start(psi);
                    if (p == null) continue;
                    string json = await p.StandardOutput.ReadToEndAsync();
                    await p.WaitForExitAsync();
                    if (string.IsNullOrWhiteSpace(json)) continue;

                    var doc = JsonDocument.Parse(json);
                    if (doc.RootElement.TryGetProperty("format", out var fmt))
                    {
                        if (fmt.TryGetProperty("duration", out var dur)) Log($"  Duration  : {dur.GetString()}s");
                        if (fmt.TryGetProperty("size", out var sz)) Log($"  Size      : {long.Parse(sz.GetString()!) / 1024} KB");
                    }
                }
                catch { }
            }
        }

        
        private AppConfig CollectConfig() => new()
        {
            OutputDir = txtOutput.Text, Title = txtTitle.Text, Artist = txtArtist.Text, Comment = txtComment.Text, Album = txtAlbum.Text, Year = txtYear.Text,
            DurationH = (int)nudH.Value, DurationM = (int)nudM.Value, DurationS = (int)nudS.Value, Threads = (int)nudThreads.Value,
            FastStart = chkFastStart.Checked, UniqueHash = chkUniqueHash.Checked, Reencode = chkReencode.Checked,
            VideoCodec = cmbVideoCodec.Text, AudioCodec = cmbAudioCodec.Text, Crf = (int)nudCrf.Value, Preset = cmbPreset.Text,
            RemoveAudio = chkRemoveAudio.Checked, Watermark = chkWatermark.Checked, WatermarkText = txtWatermark.Text,
            WmX = (int)nudWmX.Value, WmY = (int)nudWmY.Value, WmSize = (int)nudWmSize.Value,
            Trim = chkTrim.Checked, TrimStart = txtTrimStart.Text, TrimEnd = txtTrimEnd.Text,
            Resize = chkResize.Checked, Resolution = cmbResolution.Text,
        };

        private void ApplyConfig(AppConfig c)
        {
            txtOutput.Text = c.OutputDir ?? txtOutput.Text;
            txtTitle.Text = c.Title ?? txtTitle.Text;
            txtArtist.Text = c.Artist ?? txtArtist.Text;
            txtComment.Text = c.Comment ?? txtComment.Text;
            txtAlbum.Text = c.Album ?? txtAlbum.Text;
            txtYear.Text = c.Year ?? txtYear.Text;
            nudH.Value = Math.Clamp(c.DurationH, 0, 99);
            nudM.Value = Math.Clamp(c.DurationM, 0, 59);
            nudS.Value = Math.Clamp(c.DurationS, 0, 59);
            nudThreads.Value = Math.Clamp(c.Threads, 1, 16);
            chkFastStart.Checked = c.FastStart;
            chkUniqueHash.Checked = c.UniqueHash;
            chkReencode.Checked = c.Reencode;
            cmbVideoCodec.Text = c.VideoCodec ?? cmbVideoCodec.Text;
            cmbAudioCodec.Text = c.AudioCodec ?? cmbAudioCodec.Text;
            nudCrf.Value = Math.Clamp(c.Crf, 0, 51);
            cmbPreset.Text = c.Preset ?? cmbPreset.Text;
            chkRemoveAudio.Checked = c.RemoveAudio;
            chkWatermark.Checked = c.Watermark;
            txtWatermark.Text = c.WatermarkText ?? txtWatermark.Text;
            nudWmX.Value = Math.Clamp(c.WmX, 0, 9999);
            nudWmY.Value = Math.Clamp(c.WmY, 0, 9999);
            nudWmSize.Value = Math.Clamp(c.WmSize, 8, 200);
            chkTrim.Checked = c.Trim;
            txtTrimStart.Text = c.TrimStart ?? txtTrimStart.Text;
            txtTrimEnd.Text = c.TrimEnd ?? txtTrimEnd.Text;
            chkResize.Checked = c.Resize;
            cmbResolution.Text = c.Resolution ?? cmbResolution.Text;
        }

        private void btnSaveConfig_Click(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(DataDir);
                string json = JsonSerializer.Serialize(CollectConfig(), AppJsonContext.Default.AppConfig);
                File.WriteAllText(ConfigFile, json, Encoding.UTF8);
                Log("[CONFIG] Đã lưu.", System.Drawing.Color.Cyan);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnLoadConfig_Click(object sender, EventArgs e) => LoadConfig(true);

        private void LoadConfig(bool notify = false)
        {
            try
            {
                if (!File.Exists(ConfigFile)) return;
                string json = File.ReadAllText(ConfigFile, Encoding.UTF8);
                var cfg = JsonSerializer.Deserialize(json, AppJsonContext.Default.AppConfig);
                if (cfg != null) ApplyConfig(cfg);
            }
            catch { }
        }
    }

    [JsonSerializable(typeof(AppConfig))]
    internal partial class AppJsonContext : JsonSerializerContext { }

    public class AppConfig
    {
        public string? OutputDir { get; set; }
        public string? Title { get; set; }
        public string? Artist { get; set; }
        public string? Comment { get; set; }
        public string? Album { get; set; }
        public string? Year { get; set; }
        public int DurationH { get; set; }
        public int DurationM { get; set; } = 1;
        public int DurationS { get; set; } = 20;
        public int Threads { get; set; } = 4;
        public bool FastStart { get; set; } = true;
        public bool UniqueHash { get; set; } = true;
        public bool Reencode { get; set; }
        public string? VideoCodec { get; set; } = "libx264";
        public string? AudioCodec { get; set; } = "copy";
        public int Crf { get; set; } = 23;
        public string? Preset { get; set; } = "medium";
        public bool RemoveAudio { get; set; }
        public bool Watermark { get; set; }
        public string? WatermarkText { get; set; } = "cuongle";
        public int WmX { get; set; } = 10;
        public int WmY { get; set; } = 10;
        public int WmSize { get; set; } = 24;
        public bool Trim { get; set; }
        public string? TrimStart { get; set; } = "00:00:00";
        public string? TrimEnd { get; set; } = "00:01:00";
        public bool Resize { get; set; }
        public string? Resolution { get; set; } = "1920x1080";
}
}