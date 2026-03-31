namespace FakeInfoVideoTool
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tabMain = new TabControl();
            tabBasic = new TabPage();
            grpInput = new GroupBox();
            lblInput = new Label();
            txtInput = new TextBox();
            btnBrowseInput = new Button();
            lblOutput = new Label();
            txtOutput = new TextBox();
            btnBrowseOutput = new Button();
            grpMeta = new GroupBox();
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblArtist = new Label();
            txtArtist = new TextBox();
            lblComment = new Label();
            txtComment = new TextBox();
            lblAlbum = new Label();
            txtAlbum = new TextBox();
            lblYear = new Label();
            txtYear = new TextBox();
            grpDuration = new GroupBox();
            lblDuration = new Label();
            nudH = new NumericUpDown();
            lblH = new Label();
            nudM = new NumericUpDown();
            lblM = new Label();
            nudS = new NumericUpDown();
            lblS = new Label();
            lblThreads = new Label();
            nudThreads = new NumericUpDown();
            grpDate = new GroupBox();
            lblCreated = new Label();
            dtCreated = new DateTimePicker();
            lblModified = new Label();
            dtModified = new DateTimePicker();
            btnRandomDate = new Button();
            tabAdvanced = new TabPage();
            grpReencode = new GroupBox();
            chkReencode = new CheckBox();
            lblCodec = new Label();
            cmbVideoCodec = new ComboBox();
            lblAudioCodec = new Label();
            cmbAudioCodec = new ComboBox();
            lblCrf = new Label();
            nudCrf = new NumericUpDown();
            lblPreset = new Label();
            cmbPreset = new ComboBox();
            grpWatermark = new GroupBox();
            chkWatermark = new CheckBox();
            txtWatermark = new TextBox();
            lblWmX = new Label();
            nudWmX = new NumericUpDown();
            lblWmY = new Label();
            nudWmY = new NumericUpDown();
            lblWmSize = new Label();
            nudWmSize = new NumericUpDown();
            grpTrim = new GroupBox();
            chkTrim = new CheckBox();
            lblTrimStart = new Label();
            txtTrimStart = new TextBox();
            lblTrimEnd = new Label();
            txtTrimEnd = new TextBox();
            grpResolution = new GroupBox();
            chkResize = new CheckBox();
            cmbResolution = new ComboBox();
            chkRemoveAudio = new CheckBox();
            chkFastStart = new CheckBox();
            chkUniqueHash = new CheckBox();
            tabConvert = new TabPage();
            grpConvert = new GroupBox();
            lblConvInput = new Label();
            txtConvInput = new TextBox();
            btnConvBrowse = new Button();
            lblConvFormat = new Label();
            cmbConvFormat = new ComboBox();
            lblConvOutput = new Label();
            txtConvOutput = new TextBox();
            btnConvOutBrowse = new Button();
            btnConvert = new Button();
            grpExtract = new GroupBox();
            btnExtractAudio = new Button();
            btnExtractFrame = new Button();
            lblFrameTime = new Label();
            txtFrameTime = new TextBox();
            btnGetInfo = new Button();
            pnlBottom = new Panel();
            btnProcess = new Button();
            btnSaveConfig = new Button();
            btnLoadConfig = new Button();
            btnOpenApp = new Button();
            btnOpenOut = new Button();
            progressBar = new ProgressBar();
            lblStatus = new Label();
            txtLog = new RichTextBox();
            toolTip1 = new ToolTip(components);
            tabMain.SuspendLayout();
            tabBasic.SuspendLayout();
            grpInput.SuspendLayout();
            grpMeta.SuspendLayout();
            grpDuration.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudH).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudM).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudThreads).BeginInit();
            grpDate.SuspendLayout();
            tabAdvanced.SuspendLayout();
            grpReencode.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCrf).BeginInit();
            grpWatermark.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudWmX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWmY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWmSize).BeginInit();
            grpTrim.SuspendLayout();
            grpResolution.SuspendLayout();
            tabConvert.SuspendLayout();
            grpConvert.SuspendLayout();
            grpExtract.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            
            
            
            tabMain.Controls.Add(tabBasic);
            tabMain.Controls.Add(tabAdvanced);
            tabMain.Controls.Add(tabConvert);
            tabMain.Location = new Point(7, 8);
            tabMain.Margin = new Padding(3, 4, 3, 4);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(768, 468);
            tabMain.TabIndex = 0;
            
            
            
            tabBasic.Controls.Add(grpInput);
            tabBasic.Controls.Add(grpMeta);
            tabBasic.Controls.Add(grpDuration);
            tabBasic.Controls.Add(grpDate);
            tabBasic.Location = new Point(4, 29);
            tabBasic.Margin = new Padding(3, 4, 3, 4);
            tabBasic.Name = "tabBasic";
            tabBasic.Size = new Size(760, 435);
            tabBasic.TabIndex = 0;
            tabBasic.Text = "  Cơ bản  ";
            tabBasic.UseVisualStyleBackColor = true;
            
            
            
            grpInput.Controls.Add(lblInput);
            grpInput.Controls.Add(txtInput);
            grpInput.Controls.Add(btnBrowseInput);
            grpInput.Controls.Add(lblOutput);
            grpInput.Controls.Add(txtOutput);
            grpInput.Controls.Add(btnBrowseOutput);
            grpInput.Location = new Point(7, 11);
            grpInput.Margin = new Padding(3, 4, 3, 4);
            grpInput.Name = "grpInput";
            grpInput.Padding = new Padding(3, 4, 3, 4);
            grpInput.Size = new Size(745, 128);
            grpInput.TabIndex = 0;
            grpInput.TabStop = false;
            grpInput.Text = "File nguồn & Đầu ra";
            
            
            
            lblInput.AutoSize = true;
            lblInput.Location = new Point(9, 29);
            lblInput.Name = "lblInput";
            lblInput.Size = new Size(200, 20);
            lblInput.TabIndex = 0;
            lblInput.Text = "File MP4 nguồn (chọn nhiều):";
            
            
            
            txtInput.Location = new Point(9, 53);
            txtInput.Margin = new Padding(3, 4, 3, 4);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(674, 27);
            txtInput.TabIndex = 0;
            
            
            
            btnBrowseInput.Location = new Point(690, 52);
            btnBrowseInput.Margin = new Padding(3, 4, 3, 4);
            btnBrowseInput.Name = "btnBrowseInput";
            btnBrowseInput.Size = new Size(46, 33);
            btnBrowseInput.TabIndex = 1;
            btnBrowseInput.Text = "...";
            btnBrowseInput.UseVisualStyleBackColor = true;
            btnBrowseInput.Click += btnBrowseInput_Click;
            
            
            
            lblOutput.AutoSize = true;
            lblOutput.Location = new Point(9, 91);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(115, 20);
            lblOutput.TabIndex = 2;
            lblOutput.Text = "Thư mục đầu ra:";
            
            
            
            txtOutput.Location = new Point(130, 87);
            txtOutput.Margin = new Padding(3, 4, 3, 4);
            txtOutput.Name = "txtOutput";
            txtOutput.Size = new Size(553, 27);
            txtOutput.TabIndex = 1;
            
            
            
            btnBrowseOutput.Location = new Point(690, 85);
            btnBrowseOutput.Margin = new Padding(3, 4, 3, 4);
            btnBrowseOutput.Name = "btnBrowseOutput";
            btnBrowseOutput.Size = new Size(46, 33);
            btnBrowseOutput.TabIndex = 3;
            btnBrowseOutput.Text = "...";
            btnBrowseOutput.UseVisualStyleBackColor = true;
            btnBrowseOutput.Click += btnBrowseOutput_Click;
            
            
            
            grpMeta.Controls.Add(lblTitle);
            grpMeta.Controls.Add(txtTitle);
            grpMeta.Controls.Add(lblArtist);
            grpMeta.Controls.Add(txtArtist);
            grpMeta.Controls.Add(lblComment);
            grpMeta.Controls.Add(txtComment);
            grpMeta.Controls.Add(lblAlbum);
            grpMeta.Controls.Add(txtAlbum);
            grpMeta.Controls.Add(lblYear);
            grpMeta.Controls.Add(txtYear);
            grpMeta.Location = new Point(7, 147);
            grpMeta.Margin = new Padding(3, 4, 3, 4);
            grpMeta.Name = "grpMeta";
            grpMeta.Padding = new Padding(3, 4, 3, 4);
            grpMeta.Size = new Size(745, 112);
            grpMeta.TabIndex = 1;
            grpMeta.TabStop = false;
            grpMeta.Text = "Metadata video";
            
            
            
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(9, 29);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(61, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Tiêu đề:";
            
            
            
            txtTitle.Location = new Point(9, 51);
            txtTitle.Margin = new Padding(3, 4, 3, 4);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(177, 27);
            txtTitle.TabIndex = 2;
            txtTitle.Text = "Faked Video";
            
            
            
            lblArtist.AutoSize = true;
            lblArtist.Location = new Point(197, 29);
            lblArtist.Name = "lblArtist";
            lblArtist.Size = new Size(62, 20);
            lblArtist.TabIndex = 3;
            lblArtist.Text = "Nghệ sĩ:";
            
            
            
            txtArtist.Location = new Point(197, 51);
            txtArtist.Margin = new Padding(3, 4, 3, 4);
            txtArtist.Name = "txtArtist";
            txtArtist.Size = new Size(177, 27);
            txtArtist.TabIndex = 3;
            txtArtist.Text = "cuongle";
            
            
            
            lblComment.AutoSize = true;
            lblComment.Location = new Point(384, 29);
            lblComment.Name = "lblComment";
            lblComment.Size = new Size(73, 20);
            lblComment.TabIndex = 4;
            lblComment.Text = "Bình luận:";
            
            
            
            txtComment.Location = new Point(384, 51);
            txtComment.Margin = new Padding(3, 4, 3, 4);
            txtComment.Name = "txtComment";
            txtComment.Size = new Size(169, 27);
            txtComment.TabIndex = 4;
            txtComment.Text = "Tool Fake Video Info";
            
            
            
            lblAlbum.AutoSize = true;
            lblAlbum.Location = new Point(562, 29);
            lblAlbum.Name = "lblAlbum";
            lblAlbum.Size = new Size(56, 20);
            lblAlbum.TabIndex = 5;
            lblAlbum.Text = "Album:";
            
            
            
            txtAlbum.Location = new Point(562, 51);
            txtAlbum.Margin = new Padding(3, 4, 3, 4);
            txtAlbum.Name = "txtAlbum";
            txtAlbum.Size = new Size(114, 27);
            txtAlbum.TabIndex = 5;
            
            
            
            lblYear.AutoSize = true;
            lblYear.Location = new Point(686, 29);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(44, 20);
            lblYear.TabIndex = 6;
            lblYear.Text = "Năm:";
            
            
            
            txtYear.Location = new Point(686, 51);
            txtYear.Margin = new Padding(3, 4, 3, 4);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(50, 27);
            txtYear.TabIndex = 6;
            txtYear.Text = "2026";
            
            
            
            grpDuration.Controls.Add(lblDuration);
            grpDuration.Controls.Add(nudH);
            grpDuration.Controls.Add(lblH);
            grpDuration.Controls.Add(nudM);
            grpDuration.Controls.Add(lblM);
            grpDuration.Controls.Add(nudS);
            grpDuration.Controls.Add(lblS);
            grpDuration.Controls.Add(lblThreads);
            grpDuration.Controls.Add(nudThreads);
            grpDuration.Location = new Point(7, 267);
            grpDuration.Margin = new Padding(3, 4, 3, 4);
            grpDuration.Name = "grpDuration";
            grpDuration.Padding = new Padding(3, 4, 3, 4);
            grpDuration.Size = new Size(745, 73);
            grpDuration.TabIndex = 2;
            grpDuration.TabStop = false;
            grpDuration.Text = "Thời lượng giả & Số luồng";
            
            
            
            lblDuration.AutoSize = true;
            lblDuration.Location = new Point(9, 29);
            lblDuration.Name = "lblDuration";
            lblDuration.Size = new Size(70, 20);
            lblDuration.TabIndex = 0;
            lblDuration.Text = "Duration:";
            
            
            
            nudH.Location = new Point(90, 25);
            nudH.Margin = new Padding(3, 4, 3, 4);
            nudH.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudH.Name = "nudH";
            nudH.Size = new Size(70, 27);
            nudH.TabIndex = 7;
            nudH.TextAlign = HorizontalAlignment.Center;
            
            
            
            lblH.AutoSize = true;
            lblH.Location = new Point(181, 29);
            lblH.Name = "lblH";
            lblH.Size = new Size(17, 20);
            lblH.TabIndex = 8;
            lblH.Text = "h";
            
            
            
            nudM.Location = new Point(215, 27);
            nudM.Margin = new Padding(3, 4, 3, 4);
            nudM.Maximum = new decimal(new int[] { 59, 0, 0, 0 });
            nudM.Name = "nudM";
            nudM.Size = new Size(83, 27);
            nudM.TabIndex = 8;
            nudM.TextAlign = HorizontalAlignment.Center;
            nudM.Value = new decimal(new int[] { 1, 0, 0, 0 });
            
            
            
            lblM.AutoSize = true;
            lblM.Location = new Point(304, 32);
            lblM.Name = "lblM";
            lblM.Size = new Size(22, 20);
            lblM.TabIndex = 9;
            lblM.Text = "m";
            
            
            
            nudS.Location = new Point(342, 28);
            nudS.Margin = new Padding(3, 4, 3, 4);
            nudS.Maximum = new decimal(new int[] { 59, 0, 0, 0 });
            nudS.Name = "nudS";
            nudS.Size = new Size(75, 27);
            nudS.TabIndex = 9;
            nudS.TextAlign = HorizontalAlignment.Center;
            nudS.Value = new decimal(new int[] { 20, 0, 0, 0 });
            
            
            
            lblS.AutoSize = true;
            lblS.Location = new Point(423, 32);
            lblS.Name = "lblS";
            lblS.Size = new Size(15, 20);
            lblS.TabIndex = 10;
            lblS.Text = "s";
            
            
            
            lblThreads.AutoSize = true;
            lblThreads.Location = new Point(561, 32);
            lblThreads.Name = "lblThreads";
            lblThreads.Size = new Size(88, 20);
            lblThreads.TabIndex = 11;
            lblThreads.Text = "Luồng xử lý:";
            
            
            
            nudThreads.Location = new Point(655, 28);
            nudThreads.Margin = new Padding(3, 4, 3, 4);
            nudThreads.Maximum = new decimal(new int[] { 16, 0, 0, 0 });
            nudThreads.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudThreads.Name = "nudThreads";
            nudThreads.Size = new Size(80, 27);
            nudThreads.TabIndex = 10;
            nudThreads.TextAlign = HorizontalAlignment.Center;
            nudThreads.Value = new decimal(new int[] { 4, 0, 0, 0 });
            
            
            
            grpDate.Controls.Add(lblCreated);
            grpDate.Controls.Add(dtCreated);
            grpDate.Controls.Add(lblModified);
            grpDate.Controls.Add(dtModified);
            grpDate.Controls.Add(btnRandomDate);
            grpDate.Location = new Point(7, 349);
            grpDate.Margin = new Padding(3, 4, 3, 4);
            grpDate.Name = "grpDate";
            grpDate.Padding = new Padding(3, 4, 3, 4);
            grpDate.Size = new Size(745, 73);
            grpDate.TabIndex = 3;
            grpDate.TabStop = false;
            grpDate.Text = "Ngày tạo / Ngày sửa file đầu ra";
            
            
            
            lblCreated.AutoSize = true;
            lblCreated.Location = new Point(9, 29);
            lblCreated.Name = "lblCreated";
            lblCreated.Size = new Size(73, 20);
            lblCreated.TabIndex = 0;
            lblCreated.Text = "Ngày tạo:";
            
            
            
            dtCreated.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            dtCreated.Format = DateTimePickerFormat.Custom;
            dtCreated.Location = new Point(82, 25);
            dtCreated.Margin = new Padding(3, 4, 3, 4);
            dtCreated.Name = "dtCreated";
            dtCreated.Size = new Size(194, 27);
            dtCreated.TabIndex = 11;
            
            
            
            lblModified.AutoSize = true;
            lblModified.Location = new Point(293, 29);
            lblModified.Name = "lblModified";
            lblModified.Size = new Size(74, 20);
            lblModified.TabIndex = 12;
            lblModified.Text = "Ngày sửa:";
            
            
            
            dtModified.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            dtModified.Format = DateTimePickerFormat.Custom;
            dtModified.Location = new Point(368, 25);
            dtModified.Margin = new Padding(3, 4, 3, 4);
            dtModified.Name = "dtModified";
            dtModified.Size = new Size(194, 27);
            dtModified.TabIndex = 12;
            
            
            
            btnRandomDate.Location = new Point(576, 24);
            btnRandomDate.Margin = new Padding(3, 4, 3, 4);
            btnRandomDate.Name = "btnRandomDate";
            btnRandomDate.Size = new Size(160, 33);
            btnRandomDate.TabIndex = 13;
            btnRandomDate.Text = "Ngẫu nhiên ngày";
            toolTip1.SetToolTip(btnRandomDate, "Chọn ngẫu nhiên ngày trong 1 năm gần nhất");
            btnRandomDate.UseVisualStyleBackColor = true;
            btnRandomDate.Click += btnRandomDate_Click;
            
            
            
            tabAdvanced.Controls.Add(grpReencode);
            tabAdvanced.Controls.Add(grpWatermark);
            tabAdvanced.Controls.Add(grpTrim);
            tabAdvanced.Controls.Add(grpResolution);
            tabAdvanced.Location = new Point(4, 29);
            tabAdvanced.Margin = new Padding(3, 4, 3, 4);
            tabAdvanced.Name = "tabAdvanced";
            tabAdvanced.Size = new Size(760, 435);
            tabAdvanced.TabIndex = 1;
            tabAdvanced.Text = "  Nâng cao  ";
            tabAdvanced.UseVisualStyleBackColor = true;
            
            
            
            grpReencode.Controls.Add(chkReencode);
            grpReencode.Controls.Add(lblCodec);
            grpReencode.Controls.Add(cmbVideoCodec);
            grpReencode.Controls.Add(lblAudioCodec);
            grpReencode.Controls.Add(cmbAudioCodec);
            grpReencode.Controls.Add(lblCrf);
            grpReencode.Controls.Add(nudCrf);
            grpReencode.Controls.Add(lblPreset);
            grpReencode.Controls.Add(cmbPreset);
            grpReencode.Location = new Point(11, 11);
            grpReencode.Margin = new Padding(3, 4, 3, 4);
            grpReencode.Name = "grpReencode";
            grpReencode.Padding = new Padding(3, 4, 3, 4);
            grpReencode.Size = new Size(745, 107);
            grpReencode.TabIndex = 0;
            grpReencode.TabStop = false;
            grpReencode.Text = "Re-encode (thay đổi codec)";
            
            
            
            chkReencode.AutoSize = true;
            chkReencode.Location = new Point(11, 27);
            chkReencode.Margin = new Padding(3, 4, 3, 4);
            chkReencode.Name = "chkReencode";
            chkReencode.Size = new Size(125, 24);
            chkReencode.TabIndex = 0;
            chkReencode.Text = "Bật re-encode";
            
            
            
            lblCodec.AutoSize = true;
            lblCodec.Location = new Point(287, 29);
            lblCodec.Name = "lblCodec";
            lblCodec.Size = new Size(95, 20);
            lblCodec.TabIndex = 1;
            lblCodec.Text = "Video codec:";
            
            
            
            cmbVideoCodec.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVideoCodec.Items.AddRange(new object[] { "libx264", "libx265", "copy" });
            cmbVideoCodec.Location = new Point(394, 25);
            cmbVideoCodec.Margin = new Padding(3, 4, 3, 4);
            cmbVideoCodec.Name = "cmbVideoCodec";
            cmbVideoCodec.Size = new Size(114, 28);
            cmbVideoCodec.TabIndex = 2;
            
            
            
            lblAudioCodec.AutoSize = true;
            lblAudioCodec.Location = new Point(525, 28);
            lblAudioCodec.Name = "lblAudioCodec";
            lblAudioCodec.Size = new Size(96, 20);
            lblAudioCodec.TabIndex = 3;
            lblAudioCodec.Text = "Audio codec:";
            
            
            
            cmbAudioCodec.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAudioCodec.Items.AddRange(new object[] { "aac", "mp3", "copy" });
            cmbAudioCodec.Location = new Point(637, 21);
            cmbAudioCodec.Margin = new Padding(3, 4, 3, 4);
            cmbAudioCodec.Name = "cmbAudioCodec";
            cmbAudioCodec.Size = new Size(102, 28);
            cmbAudioCodec.TabIndex = 4;
            
            
            
            lblCrf.AutoSize = true;
            lblCrf.Location = new Point(11, 67);
            lblCrf.Name = "lblCrf";
            lblCrf.Size = new Size(122, 20);
            lblCrf.TabIndex = 5;
            lblCrf.Text = "CRF (chất lượng):";
            
            
            
            nudCrf.Location = new Point(149, 62);
            nudCrf.Margin = new Padding(3, 4, 3, 4);
            nudCrf.Maximum = new decimal(new int[] { 51, 0, 0, 0 });
            nudCrf.Name = "nudCrf";
            nudCrf.Size = new Size(57, 27);
            nudCrf.TabIndex = 6;
            nudCrf.Value = new decimal(new int[] { 23, 0, 0, 0 });
            
            
            
            lblPreset.AutoSize = true;
            lblPreset.Location = new Point(330, 69);
            lblPreset.Name = "lblPreset";
            lblPreset.Size = new Size(52, 20);
            lblPreset.TabIndex = 7;
            lblPreset.Text = "Preset:";
            
            
            
            cmbPreset.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPreset.Items.AddRange(new object[] { "ultrafast", "superfast", "veryfast", "faster", "fast", "medium", "slow", "slower", "veryslow" });
            cmbPreset.Location = new Point(394, 64);
            cmbPreset.Margin = new Padding(3, 4, 3, 4);
            cmbPreset.Name = "cmbPreset";
            cmbPreset.Size = new Size(114, 28);
            cmbPreset.TabIndex = 8;
            
            
            
            grpWatermark.Controls.Add(chkWatermark);
            grpWatermark.Controls.Add(txtWatermark);
            grpWatermark.Controls.Add(lblWmX);
            grpWatermark.Controls.Add(nudWmX);
            grpWatermark.Controls.Add(lblWmY);
            grpWatermark.Controls.Add(nudWmY);
            grpWatermark.Controls.Add(lblWmSize);
            grpWatermark.Controls.Add(nudWmSize);
            grpWatermark.Location = new Point(11, 128);
            grpWatermark.Margin = new Padding(3, 4, 3, 4);
            grpWatermark.Name = "grpWatermark";
            grpWatermark.Padding = new Padding(3, 4, 3, 4);
            grpWatermark.Size = new Size(745, 80);
            grpWatermark.TabIndex = 1;
            grpWatermark.TabStop = false;
            grpWatermark.Text = "Watermark chữ (drawtext)";
            
            
            
            chkWatermark.AutoSize = true;
            chkWatermark.Location = new Point(11, 29);
            chkWatermark.Margin = new Padding(3, 4, 3, 4);
            chkWatermark.Name = "chkWatermark";
            chkWatermark.Size = new Size(53, 24);
            chkWatermark.TabIndex = 0;
            chkWatermark.Text = "Bật";
            
            
            
            txtWatermark.Location = new Point(69, 25);
            txtWatermark.Margin = new Padding(3, 4, 3, 4);
            txtWatermark.Name = "txtWatermark";
            txtWatermark.Size = new Size(205, 27);
            txtWatermark.TabIndex = 1;
            txtWatermark.Text = "cuongle";
            
            
            
            lblWmX.AutoSize = true;
            lblWmX.Location = new Point(291, 31);
            lblWmX.Name = "lblWmX";
            lblWmX.Size = new Size(21, 20);
            lblWmX.TabIndex = 2;
            lblWmX.Text = "X:";
            
            
            
            nudWmX.Location = new Point(314, 25);
            nudWmX.Margin = new Padding(3, 4, 3, 4);
            nudWmX.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudWmX.Name = "nudWmX";
            nudWmX.Size = new Size(69, 27);
            nudWmX.TabIndex = 3;
            nudWmX.Value = new decimal(new int[] { 10, 0, 0, 0 });
            
            
            
            lblWmY.AutoSize = true;
            lblWmY.Location = new Point(400, 31);
            lblWmY.Name = "lblWmY";
            lblWmY.Size = new Size(20, 20);
            lblWmY.TabIndex = 4;
            lblWmY.Text = "Y:";
            
            
            
            nudWmY.Location = new Point(423, 25);
            nudWmY.Margin = new Padding(3, 4, 3, 4);
            nudWmY.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudWmY.Name = "nudWmY";
            nudWmY.Size = new Size(69, 27);
            nudWmY.TabIndex = 5;
            nudWmY.Value = new decimal(new int[] { 10, 0, 0, 0 });
            
            
            
            lblWmSize.AutoSize = true;
            lblWmSize.Location = new Point(509, 31);
            lblWmSize.Name = "lblWmSize";
            lblWmSize.Size = new Size(58, 20);
            lblWmSize.TabIndex = 6;
            lblWmSize.Text = "Cỡ chữ:";
            
            
            
            nudWmSize.Location = new Point(573, 25);
            nudWmSize.Margin = new Padding(3, 4, 3, 4);
            nudWmSize.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            nudWmSize.Minimum = new decimal(new int[] { 8, 0, 0, 0 });
            nudWmSize.Name = "nudWmSize";
            nudWmSize.Size = new Size(63, 27);
            nudWmSize.TabIndex = 7;
            nudWmSize.Value = new decimal(new int[] { 24, 0, 0, 0 });
            
            
            
            grpTrim.Controls.Add(chkTrim);
            grpTrim.Controls.Add(lblTrimStart);
            grpTrim.Controls.Add(txtTrimStart);
            grpTrim.Controls.Add(lblTrimEnd);
            grpTrim.Controls.Add(txtTrimEnd);
            grpTrim.Location = new Point(11, 219);
            grpTrim.Margin = new Padding(3, 4, 3, 4);
            grpTrim.Name = "grpTrim";
            grpTrim.Padding = new Padding(3, 4, 3, 4);
            grpTrim.Size = new Size(745, 73);
            grpTrim.TabIndex = 2;
            grpTrim.TabStop = false;
            grpTrim.Text = "Cắt video (Trim)";
            
            
            
            chkTrim.AutoSize = true;
            chkTrim.Location = new Point(11, 29);
            chkTrim.Margin = new Padding(3, 4, 3, 4);
            chkTrim.Name = "chkTrim";
            chkTrim.Size = new Size(77, 24);
            chkTrim.TabIndex = 0;
            chkTrim.Text = "Bật cắt";
            
            
            
            lblTrimStart.AutoSize = true;
            lblTrimStart.Location = new Point(91, 31);
            lblTrimStart.Name = "lblTrimStart";
            lblTrimStart.Size = new Size(155, 20);
            lblTrimStart.TabIndex = 1;
            lblTrimStart.Text = "Từ (ss hoặc hh:mm:ss):";
            
            
            
            txtTrimStart.Location = new Point(251, 25);
            txtTrimStart.Margin = new Padding(3, 4, 3, 4);
            txtTrimStart.Name = "txtTrimStart";
            txtTrimStart.Size = new Size(91, 27);
            txtTrimStart.TabIndex = 2;
            txtTrimStart.Text = "00:00:00";
            
            
            
            lblTrimEnd.AutoSize = true;
            lblTrimEnd.Location = new Point(360, 31);
            lblTrimEnd.Name = "lblTrimEnd";
            lblTrimEnd.Size = new Size(39, 20);
            lblTrimEnd.TabIndex = 3;
            lblTrimEnd.Text = "Đến:";
            
            
            
            txtTrimEnd.Location = new Point(417, 25);
            txtTrimEnd.Margin = new Padding(3, 4, 3, 4);
            txtTrimEnd.Name = "txtTrimEnd";
            txtTrimEnd.Size = new Size(91, 27);
            txtTrimEnd.TabIndex = 4;
            txtTrimEnd.Text = "00:01:00";
            
            
            
            grpResolution.Controls.Add(chkResize);
            grpResolution.Controls.Add(cmbResolution);
            grpResolution.Controls.Add(chkRemoveAudio);
            grpResolution.Controls.Add(chkFastStart);
            grpResolution.Controls.Add(chkUniqueHash);
            grpResolution.Location = new Point(11, 301);
            grpResolution.Margin = new Padding(3, 4, 3, 4);
            grpResolution.Name = "grpResolution";
            grpResolution.Padding = new Padding(3, 4, 3, 4);
            grpResolution.Size = new Size(745, 120);
            grpResolution.TabIndex = 3;
            grpResolution.TabStop = false;
            grpResolution.Text = "Tùy chọn khác";
            
            
            
            chkResize.AutoSize = true;
            chkResize.Location = new Point(11, 29);
            chkResize.Margin = new Padding(3, 4, 3, 4);
            chkResize.Name = "chkResize";
            chkResize.Size = new Size(146, 24);
            chkResize.TabIndex = 0;
            chkResize.Text = "Đổi độ phân giải:";
            
            
            
            cmbResolution.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbResolution.Items.AddRange(new object[] { "3840x2160", "1920x1080", "1280x720", "854x480", "640x360" });
            cmbResolution.Location = new Point(160, 25);
            cmbResolution.Margin = new Padding(3, 4, 3, 4);
            cmbResolution.Name = "cmbResolution";
            cmbResolution.Size = new Size(125, 28);
            cmbResolution.TabIndex = 1;
            
            
            
            chkRemoveAudio.AutoSize = true;
            chkRemoveAudio.Location = new Point(320, 29);
            chkRemoveAudio.Margin = new Padding(3, 4, 3, 4);
            chkRemoveAudio.Name = "chkRemoveAudio";
            chkRemoveAudio.Size = new Size(99, 24);
            chkRemoveAudio.TabIndex = 2;
            chkRemoveAudio.Text = "Xóa audio";
            
            
            
            chkFastStart.AutoSize = true;
            chkFastStart.Checked = true;
            chkFastStart.CheckState = CheckState.Checked;
            chkFastStart.Location = new Point(11, 69);
            chkFastStart.Margin = new Padding(3, 4, 3, 4);
            chkFastStart.Name = "chkFastStart";
            chkFastStart.Size = new Size(294, 24);
            chkFastStart.TabIndex = 3;
            chkFastStart.Text = "FastStart (moov lên đầu — tốt cho web)";
            
            
            
            chkUniqueHash.AutoSize = true;
            chkUniqueHash.Checked = true;
            chkUniqueHash.CheckState = CheckState.Checked;
            chkUniqueHash.Location = new Point(366, 69);
            chkUniqueHash.Margin = new Padding(3, 4, 3, 4);
            chkUniqueHash.Name = "chkUniqueHash";
            chkUniqueHash.Size = new Size(361, 24);
            chkUniqueHash.TabIndex = 4;
            chkUniqueHash.Text = "Thêm unique salt vào metadata (tránh trùng hash)";
            toolTip1.SetToolTip(chkUniqueHash, "Thêm 1 metadata ẩn với GUID ngẫu nhiên để mỗi file output có hash khác nhau");
            
            
            
            tabConvert.Controls.Add(grpConvert);
            tabConvert.Controls.Add(grpExtract);
            tabConvert.Location = new Point(4, 29);
            tabConvert.Margin = new Padding(3, 4, 3, 4);
            tabConvert.Name = "tabConvert";
            tabConvert.Size = new Size(760, 435);
            tabConvert.TabIndex = 2;
            tabConvert.Text = "  Chuyển đổi & Trích xuất  ";
            tabConvert.UseVisualStyleBackColor = true;
            
            
            
            grpConvert.Controls.Add(lblConvInput);
            grpConvert.Controls.Add(txtConvInput);
            grpConvert.Controls.Add(btnConvBrowse);
            grpConvert.Controls.Add(lblConvFormat);
            grpConvert.Controls.Add(cmbConvFormat);
            grpConvert.Controls.Add(lblConvOutput);
            grpConvert.Controls.Add(txtConvOutput);
            grpConvert.Controls.Add(btnConvOutBrowse);
            grpConvert.Controls.Add(btnConvert);
            grpConvert.Location = new Point(7, 11);
            grpConvert.Margin = new Padding(3, 4, 3, 4);
            grpConvert.Name = "grpConvert";
            grpConvert.Padding = new Padding(3, 4, 3, 4);
            grpConvert.Size = new Size(745, 160);
            grpConvert.TabIndex = 0;
            grpConvert.TabStop = false;
            grpConvert.Text = "Chuyển đổi định dạng";
            
            
            
            lblConvInput.AutoSize = true;
            lblConvInput.Location = new Point(9, 29);
            lblConvInput.Name = "lblConvInput";
            lblConvInput.Size = new Size(81, 20);
            lblConvInput.TabIndex = 0;
            lblConvInput.Text = "File nguồn:";
            
            
            
            txtConvInput.Location = new Point(91, 25);
            txtConvInput.Margin = new Padding(3, 4, 3, 4);
            txtConvInput.Name = "txtConvInput";
            txtConvInput.Size = new Size(594, 27);
            txtConvInput.TabIndex = 0;
            
            
            
            btnConvBrowse.Location = new Point(693, 24);
            btnConvBrowse.Margin = new Padding(3, 4, 3, 4);
            btnConvBrowse.Name = "btnConvBrowse";
            btnConvBrowse.Size = new Size(43, 33);
            btnConvBrowse.TabIndex = 1;
            btnConvBrowse.Text = "...";
            btnConvBrowse.Click += btnConvBrowse_Click;
            
            
            
            lblConvFormat.AutoSize = true;
            lblConvFormat.Location = new Point(9, 69);
            lblConvFormat.Name = "lblConvFormat";
            lblConvFormat.Size = new Size(59, 20);
            lblConvFormat.TabIndex = 2;
            lblConvFormat.Text = "Xuất ra:";
            
            
            
            cmbConvFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbConvFormat.Items.AddRange(new object[] { "mp4", "mkv", "avi", "mov", "webm", "gif", "mp3", "aac", "wav", "flac" });
            cmbConvFormat.Location = new Point(91, 66);
            cmbConvFormat.Margin = new Padding(3, 4, 3, 4);
            cmbConvFormat.Name = "cmbConvFormat";
            cmbConvFormat.Size = new Size(594, 28);
            cmbConvFormat.TabIndex = 3;
            
            
            
            lblConvOutput.AutoSize = true;
            lblConvOutput.Location = new Point(9, 109);
            lblConvOutput.Name = "lblConvOutput";
            lblConvOutput.Size = new Size(64, 20);
            lblConvOutput.TabIndex = 4;
            lblConvOutput.Text = "Lưu vào:";
            
            
            
            txtConvOutput.Location = new Point(91, 105);
            txtConvOutput.Margin = new Padding(3, 4, 3, 4);
            txtConvOutput.Name = "txtConvOutput";
            txtConvOutput.Size = new Size(537, 27);
            txtConvOutput.TabIndex = 1;
            
            
            
            btnConvOutBrowse.Location = new Point(635, 104);
            btnConvOutBrowse.Margin = new Padding(3, 4, 3, 4);
            btnConvOutBrowse.Name = "btnConvOutBrowse";
            btnConvOutBrowse.Size = new Size(43, 33);
            btnConvOutBrowse.TabIndex = 5;
            btnConvOutBrowse.Text = "...";
            btnConvOutBrowse.Click += btnConvOutBrowse_Click;
            
            
            
            btnConvert.Location = new Point(686, 104);
            btnConvert.Margin = new Padding(3, 4, 3, 4);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(50, 33);
            btnConvert.TabIndex = 6;
            btnConvert.Text = "Chạy";
            btnConvert.Click += btnConvert_Click;
            
            
            
            grpExtract.Controls.Add(btnExtractAudio);
            grpExtract.Controls.Add(btnExtractFrame);
            grpExtract.Controls.Add(lblFrameTime);
            grpExtract.Controls.Add(txtFrameTime);
            grpExtract.Controls.Add(btnGetInfo);
            grpExtract.Location = new Point(7, 181);
            grpExtract.Margin = new Padding(3, 4, 3, 4);
            grpExtract.Name = "grpExtract";
            grpExtract.Padding = new Padding(3, 4, 3, 4);
            grpExtract.Size = new Size(745, 93);
            grpExtract.TabIndex = 1;
            grpExtract.TabStop = false;
            grpExtract.Text = "Trích xuất & Thông tin";
            
            
            
            btnExtractAudio.Location = new Point(9, 29);
            btnExtractAudio.Margin = new Padding(3, 4, 3, 4);
            btnExtractAudio.Name = "btnExtractAudio";
            btnExtractAudio.Size = new Size(149, 40);
            btnExtractAudio.TabIndex = 0;
            btnExtractAudio.Text = "Tách Audio";
            toolTip1.SetToolTip(btnExtractAudio, "Tách audio từ file nguồn (Tab Cơ bản)");
            btnExtractAudio.Click += btnExtractAudio_Click;
            
            
            
            btnExtractFrame.Location = new Point(354, 29);
            btnExtractFrame.Margin = new Padding(3, 4, 3, 4);
            btnExtractFrame.Name = "btnExtractFrame";
            btnExtractFrame.Size = new Size(149, 40);
            btnExtractFrame.TabIndex = 1;
            btnExtractFrame.Text = "Chụp Frame (PNG)";
            btnExtractFrame.Click += btnExtractFrame_Click;
            
            
            
            lblFrameTime.AutoSize = true;
            lblFrameTime.Location = new Point(171, 40);
            lblFrameTime.Name = "lblFrameTime";
            lblFrameTime.Size = new Size(99, 20);
            lblFrameTime.TabIndex = 2;
            lblFrameTime.Text = "Thời điểm (s):";
            
            
            
            txtFrameTime.Location = new Point(274, 36);
            txtFrameTime.Margin = new Padding(3, 4, 3, 4);
            txtFrameTime.Name = "txtFrameTime";
            txtFrameTime.Size = new Size(68, 27);
            txtFrameTime.TabIndex = 3;
            txtFrameTime.Text = "0";
            
            
            
            btnGetInfo.Location = new Point(528, 29);
            btnGetInfo.Margin = new Padding(3, 4, 3, 4);
            btnGetInfo.Name = "btnGetInfo";
            btnGetInfo.Size = new Size(196, 40);
            btnGetInfo.TabIndex = 4;
            btnGetInfo.Text = "Xem thông tin video";
            btnGetInfo.Click += btnGetInfo_Click;
            
            
            
            pnlBottom.Controls.Add(btnProcess);
            pnlBottom.Controls.Add(btnSaveConfig);
            pnlBottom.Controls.Add(btnLoadConfig);
            pnlBottom.Controls.Add(btnOpenApp);
            pnlBottom.Controls.Add(btnOpenOut);
            pnlBottom.Controls.Add(progressBar);
            pnlBottom.Controls.Add(lblStatus);
            pnlBottom.Location = new Point(7, 484);
            pnlBottom.Margin = new Padding(3, 4, 3, 4);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(768, 93);
            pnlBottom.TabIndex = 1;
            
            
            
            btnProcess.BackColor = Color.FromArgb(192, 0, 0);
            btnProcess.FlatStyle = FlatStyle.Flat;
            btnProcess.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnProcess.ForeColor = Color.White;
            btnProcess.Location = new Point(0, 5);
            btnProcess.Margin = new Padding(3, 4, 3, 4);
            btnProcess.Name = "btnProcess";
            btnProcess.Size = new Size(171, 45);
            btnProcess.TabIndex = 0;
            btnProcess.Text = "▶  BẮT ĐẦU FAKE";
            btnProcess.UseVisualStyleBackColor = false;
            btnProcess.Click += btnProcess_Click;
            
            
            
            btnSaveConfig.Location = new Point(181, 5);
            btnSaveConfig.Margin = new Padding(3, 4, 3, 4);
            btnSaveConfig.Name = "btnSaveConfig";
            btnSaveConfig.Size = new Size(114, 45);
            btnSaveConfig.TabIndex = 1;
            btnSaveConfig.Text = "💾 Lưu config";
            toolTip1.SetToolTip(btnSaveConfig, "Lưu cấu hình hiện tại vào Lib\\Data\\config.json");
            btnSaveConfig.UseVisualStyleBackColor = true;
            btnSaveConfig.Click += btnSaveConfig_Click;
            
            
            
            btnLoadConfig.Location = new Point(302, 5);
            btnLoadConfig.Margin = new Padding(3, 4, 3, 4);
            btnLoadConfig.Name = "btnLoadConfig";
            btnLoadConfig.Size = new Size(163, 45);
            btnLoadConfig.TabIndex = 2;
            btnLoadConfig.Text = "📂 Load config";
            toolTip1.SetToolTip(btnLoadConfig, "Tải lại cấu hình đã lưu từ Lib\\Data\\config.json");
            btnLoadConfig.UseVisualStyleBackColor = true;
            btnLoadConfig.Click += btnLoadConfig_Click;
            
            
            
            btnOpenApp.Location = new Point(466, 5);
            btnOpenApp.Margin = new Padding(3, 4, 3, 4);
            btnOpenApp.Name = "btnOpenApp";
            btnOpenApp.Size = new Size(143, 45);
            btnOpenApp.TabIndex = 3;
            btnOpenApp.Text = "📁 Thư mục App";
            btnOpenApp.UseVisualStyleBackColor = true;
            btnOpenApp.Click += btnOpenApp_Click;
            
            
            
            btnOpenOut.Location = new Point(615, 5);
            btnOpenOut.Margin = new Padding(3, 4, 3, 4);
            btnOpenOut.Name = "btnOpenOut";
            btnOpenOut.Size = new Size(148, 45);
            btnOpenOut.TabIndex = 4;
            btnOpenOut.Text = "📂 Thư mục Out";
            btnOpenOut.UseVisualStyleBackColor = true;
            btnOpenOut.Click += btnOpenOut_Click;
            
            
            
            progressBar.Location = new Point(0, 59);
            progressBar.Margin = new Padding(3, 4, 3, 4);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(609, 21);
            progressBar.TabIndex = 6;
            
            
            
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.Gray;
            lblStatus.Location = new Point(615, 60);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(68, 20);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Sẵn sàng";
            
            
            
            txtLog.BackColor = Color.FromArgb(15, 15, 15);
            txtLog.BorderStyle = BorderStyle.FixedSingle;
            txtLog.Font = new Font("Consolas", 9F);
            txtLog.ForeColor = Color.LightGreen;
            txtLog.Location = new Point(3, 585);
            txtLog.Margin = new Padding(3, 4, 3, 4);
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.Size = new Size(767, 239);
            txtLog.TabIndex = 2;
            txtLog.Text = "";
            
            
            
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 835);
            Controls.Add(tabMain);
            Controls.Add(pnlBottom);
            Controls.Add(txtLog);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tool Fake Video Info  v3.0";
            tabMain.ResumeLayout(false);
            tabBasic.ResumeLayout(false);
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            grpMeta.ResumeLayout(false);
            grpMeta.PerformLayout();
            grpDuration.ResumeLayout(false);
            grpDuration.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudH).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudM).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudS).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudThreads).EndInit();
            grpDate.ResumeLayout(false);
            grpDate.PerformLayout();
            tabAdvanced.ResumeLayout(false);
            grpReencode.ResumeLayout(false);
            grpReencode.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCrf).EndInit();
            grpWatermark.ResumeLayout(false);
            grpWatermark.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudWmX).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWmY).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWmSize).EndInit();
            grpTrim.ResumeLayout(false);
            grpTrim.PerformLayout();
            grpResolution.ResumeLayout(false);
            grpResolution.PerformLayout();
            tabConvert.ResumeLayout(false);
            grpConvert.ResumeLayout(false);
            grpConvert.PerformLayout();
            grpExtract.ResumeLayout(false);
            grpExtract.PerformLayout();
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            ResumeLayout(false);
        }

        
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabBasic, tabAdvanced, tabConvert;
        private System.Windows.Forms.GroupBox grpInput, grpMeta, grpDuration, grpDate;
        private System.Windows.Forms.GroupBox grpReencode, grpWatermark, grpTrim, grpResolution;
        private System.Windows.Forms.GroupBox grpConvert, grpExtract;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.TextBox txtInput, txtOutput;
        private System.Windows.Forms.Button btnBrowseInput, btnBrowseOutput;
        private System.Windows.Forms.Label lblInput, lblOutput;
        private System.Windows.Forms.TextBox txtTitle, txtArtist, txtComment, txtAlbum, txtYear;
        private System.Windows.Forms.Label lblTitle, lblArtist, lblComment, lblAlbum, lblYear;
        private System.Windows.Forms.NumericUpDown nudH, nudM, nudS, nudThreads;
        private System.Windows.Forms.Label lblDuration, lblH, lblM, lblS, lblThreads;
        private System.Windows.Forms.DateTimePicker dtCreated, dtModified;
        private System.Windows.Forms.Label lblCreated, lblModified;
        private System.Windows.Forms.Button btnRandomDate;
        private System.Windows.Forms.CheckBox chkReencode, chkWatermark, chkTrim, chkResize;
        private System.Windows.Forms.CheckBox chkRemoveAudio, chkFastStart, chkUniqueHash;
        private System.Windows.Forms.ComboBox cmbVideoCodec, cmbAudioCodec, cmbPreset, cmbResolution;
        private System.Windows.Forms.NumericUpDown nudCrf, nudWmX, nudWmY, nudWmSize;
        private System.Windows.Forms.Label lblCodec, lblAudioCodec, lblCrf, lblPreset;
        private System.Windows.Forms.TextBox txtWatermark;
        private System.Windows.Forms.Label lblWmX, lblWmY, lblWmSize;
        private System.Windows.Forms.TextBox txtTrimStart, txtTrimEnd;
        private System.Windows.Forms.Label lblTrimStart, lblTrimEnd;
        private System.Windows.Forms.TextBox txtConvInput, txtConvOutput;
        private System.Windows.Forms.Button btnConvBrowse, btnConvOutBrowse, btnConvert;
        private System.Windows.Forms.ComboBox cmbConvFormat;
        private System.Windows.Forms.Label lblConvInput, lblConvFormat, lblConvOutput;
        private System.Windows.Forms.Button btnExtractAudio, btnExtractFrame, btnGetInfo;
        private System.Windows.Forms.Label lblFrameTime;
        private System.Windows.Forms.TextBox txtFrameTime;
        private System.Windows.Forms.Button btnProcess, btnSaveConfig, btnLoadConfig;
        private System.Windows.Forms.Button btnOpenApp, btnOpenOut;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.RichTextBox txtLog;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}