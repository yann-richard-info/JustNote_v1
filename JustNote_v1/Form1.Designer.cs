namespace JustNote_v1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel3 = new Panel();
            pictureBox1 = new PictureBox();
            gMapControl1 = new GMap.NET.WindowsForms.GMapControl();
            txtDescription = new TextBox();
            LabelCoord = new Label();
            textTitre = new TextBox();
            BtnPublier = new Button();
            panel2 = new Panel();
            listBoxAnnonces = new ListBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel3
            // 
            panel3.Controls.Add(pictureBox1);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Margin = new Padding(3, 2, 3, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(1119, 45);
            panel3.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(109, 46);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // gMapControl1
            // 
            gMapControl1.Anchor = AnchorStyles.Left;
            gMapControl1.AutoSize = true;
            gMapControl1.Bearing = 0F;
            gMapControl1.CanDragMap = true;
            gMapControl1.EmptyTileColor = Color.Navy;
            gMapControl1.GrayScaleMode = true;
            gMapControl1.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            gMapControl1.LevelsKeepInMemory = 5;
            gMapControl1.Location = new Point(219, 45);
            gMapControl1.Margin = new Padding(3, 2, 3, 2);
            gMapControl1.MarkersEnabled = true;
            gMapControl1.MaxZoom = 2;
            gMapControl1.MinZoom = 2;
            gMapControl1.MouseWheelZoomEnabled = true;
            gMapControl1.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            gMapControl1.Name = "gMapControl1";
            gMapControl1.NegativeMode = false;
            gMapControl1.PolygonsEnabled = true;
            gMapControl1.RetryLoadTile = 0;
            gMapControl1.RoutesEnabled = true;
            gMapControl1.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            gMapControl1.SelectedAreaFillColor = Color.FromArgb(33, 65, 105, 225);
            gMapControl1.ShowTileGridLines = false;
            gMapControl1.Size = new Size(900, 354);
            gMapControl1.TabIndex = 3;
            gMapControl1.Zoom = 0D;
            gMapControl1.Load += gMapControl1_Load;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(-18, 0);
            txtDescription.Margin = new Padding(3, 2, 3, 2);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(238, 23);
            txtDescription.TabIndex = 1;
            txtDescription.TextChanged += txtDescription_TextChanged;
            // 
            // LabelCoord
            // 
            LabelCoord.AutoSize = true;
            LabelCoord.Location = new Point(269, 5);
            LabelCoord.Name = "LabelCoord";
            LabelCoord.Size = new Size(71, 15);
            LabelCoord.TabIndex = 0;
            LabelCoord.Text = "Coordonées";
            LabelCoord.Click += LabelCoord_Click;
            // 
            // textTitre
            // 
            textTitre.Location = new Point(612, -1);
            textTitre.Margin = new Padding(3, 2, 3, 2);
            textTitre.Name = "textTitre";
            textTitre.Size = new Size(357, 23);
            textTitre.TabIndex = 0;
            textTitre.TextChanged += textTitre_TextChanged;
            // 
            // BtnPublier
            // 
            BtnPublier.Location = new Point(975, 0);
            BtnPublier.Margin = new Padding(3, 2, 3, 2);
            BtnPublier.Name = "BtnPublier";
            BtnPublier.Size = new Size(144, 22);
            BtnPublier.TabIndex = 0;
            BtnPublier.Text = "Ajouter marqueur";
            BtnPublier.UseVisualStyleBackColor = true;
            BtnPublier.Click += BtnPublier_Click_1;
            // 
            // panel2
            // 
            panel2.Controls.Add(textTitre);
            panel2.Controls.Add(BtnPublier);
            panel2.Controls.Add(LabelCoord);
            panel2.Controls.Add(txtDescription);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 399);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(1119, 22);
            panel2.TabIndex = 1;
            // 
            // listBoxAnnonces
            // 
            listBoxAnnonces.FormattingEnabled = true;
            listBoxAnnonces.Location = new Point(3, 3);
            listBoxAnnonces.Name = "listBoxAnnonces";
            listBoxAnnonces.Size = new Size(217, 349);
            listBoxAnnonces.TabIndex = 0;
            listBoxAnnonces.Click += Form1_Load;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(listBoxAnnonces);
            flowLayoutPanel1.Dock = DockStyle.Left;
            flowLayoutPanel1.Location = new Point(0, 45);
            flowLayoutPanel1.Margin = new Padding(3, 2, 3, 2);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(219, 354);
            flowLayoutPanel1.TabIndex = 4;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint;
            // 
            // Form1
            // 
            AcceptButton = BtnPublier;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1119, 421);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(gMapControl1);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panel2;
        private Panel panel3;
        private GMap.NET.WindowsForms.GMapControl gMapControl1;
        private Button BtnPublier;
        private Label LabelCoord;
        private TextBox textTitre;
        private TextBox txtDescription;
        private PictureBox pictureBox1;
        private ListBox listBoxAnnonces;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}
