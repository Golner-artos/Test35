namespace WinFormsApp13
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            grpCalculation = new GroupBox();
            lblResult = new Label();
            lblNumber2 = new Label();
            lblNumber1 = new Label();
            btnNewExample = new Button();
            pnlContainer = new Panel();
            flowLayoutPanel3 = new FlowLayoutPanel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            tlpGroups = new TableLayoutPanel();
            imageList = new ImageList(components);
            grpCalculation.SuspendLayout();
            pnlContainer.SuspendLayout();
            SuspendLayout();
            // 
            // grpCalculation
            // 
            grpCalculation.Controls.Add(lblResult);
            grpCalculation.Controls.Add(lblNumber2);
            grpCalculation.Controls.Add(lblNumber1);
            grpCalculation.Location = new Point(33, 23);
            grpCalculation.Name = "grpCalculation";
            grpCalculation.Size = new Size(544, 140);
            grpCalculation.TabIndex = 0;
            grpCalculation.TabStop = false;
            grpCalculation.Text = "Расчёт";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(200, 85);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(60, 15);
            lblResult.TabIndex = 2;
            lblResult.Text = "Результат";
            // 
            // lblNumber2
            // 
            lblNumber2.AutoSize = true;
            lblNumber2.Location = new Point(299, 33);
            lblNumber2.Name = "lblNumber2";
            lblNumber2.Size = new Size(54, 15);
            lblNumber2.TabIndex = 1;
            lblNumber2.Text = "Число 2:";
            // 
            // lblNumber1
            // 
            lblNumber1.AutoSize = true;
            lblNumber1.Location = new Point(63, 33);
            lblNumber1.Name = "lblNumber1";
            lblNumber1.Size = new Size(54, 15);
            lblNumber1.TabIndex = 0;
            lblNumber1.Text = "Число 1:";
            // 
            // btnNewExample
            // 
            btnNewExample.Location = new Point(583, 32);
            btnNewExample.Name = "btnNewExample";
            btnNewExample.Size = new Size(194, 131);
            btnNewExample.TabIndex = 1;
            btnNewExample.Text = "Новый пример";
            btnNewExample.UseVisualStyleBackColor = true;
            btnNewExample.Click += btnNewExample_Click;
            // 
            // pnlContainer
            // 
            pnlContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlContainer.AutoScroll = true;
            pnlContainer.BorderStyle = BorderStyle.FixedSingle;
            pnlContainer.Controls.Add(flowLayoutPanel3);
            pnlContainer.Controls.Add(flowLayoutPanel2);
            pnlContainer.Controls.Add(flowLayoutPanel1);
            pnlContainer.Controls.Add(tlpGroups);
            pnlContainer.Location = new Point(5, 169);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(783, 269);
            pnlContainer.TabIndex = 2;
            // 
            // flowLayoutPanel3
            // 
            flowLayoutPanel3.AutoSize = true;
            flowLayoutPanel3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel3.Location = new Point(227, 175);
            flowLayoutPanel3.Margin = new Padding(20);
            flowLayoutPanel3.MaximumSize = new Size(550, 0);
            flowLayoutPanel3.Name = "flowLayoutPanel3";
            flowLayoutPanel3.Size = new Size(0, 0);
            flowLayoutPanel3.TabIndex = 2;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.AutoSize = true;
            flowLayoutPanel2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel2.Location = new Point(469, 20);
            flowLayoutPanel2.Margin = new Padding(20);
            flowLayoutPanel2.MaximumSize = new Size(550, 0);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(0, 0);
            flowLayoutPanel2.TabIndex = 2;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel1.Location = new Point(40, 17);
            flowLayoutPanel1.Margin = new Padding(20);
            flowLayoutPanel1.MaximumSize = new Size(550, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(0, 0);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // tlpGroups
            // 
            tlpGroups.AutoSize = true;
            tlpGroups.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpGroups.ColumnCount = 2;
            tlpGroups.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpGroups.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpGroups.Location = new Point(0, 0);
            tlpGroups.Name = "tlpGroups";
            tlpGroups.RowCount = 2;
            tlpGroups.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpGroups.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpGroups.Size = new Size(0, 0);
            tlpGroups.TabIndex = 0;
            // 
            // imageList
            // 
            imageList.ColorDepth = ColorDepth.Depth32Bit;
            imageList.ImageStream = (ImageListStreamer)resources.GetObject("imageList.ImageStream");
            imageList.TransparentColor = Color.Transparent;
            imageList.Images.SetKeyName(0, "бабочка.png");
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlContainer);
            Controls.Add(btnNewExample);
            Controls.Add(grpCalculation);
            Name = "MainForm";
            Text = "Иллюстрация умножения";
            grpCalculation.ResumeLayout(false);
            grpCalculation.PerformLayout();
            pnlContainer.ResumeLayout(false);
            pnlContainer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpCalculation;
        private Label lblResult;
        private Label lblNumber2;
        private Label lblNumber1;
        private Button btnNewExample;
        private Panel pnlContainer;
        private FlowLayoutPanel flowLayoutPanel1;
        private TableLayoutPanel tlpGroups;
        private FlowLayoutPanel flowLayoutPanel3;
        private FlowLayoutPanel flowLayoutPanel2;
        private ImageList imageList;
    }
}
