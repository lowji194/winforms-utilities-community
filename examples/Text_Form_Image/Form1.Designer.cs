namespace Text_Form_Image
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
            BoxFont = new ComboBox();
            NumY = new NumericUpDown();
            NumX = new NumericUpDown();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            groupBox1 = new GroupBox();
            button2 = new Button();
            FontSize = new NumericUpDown();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ImportDir = new TextBox();
            label5 = new Label();
            label6 = new Label();
            OutputDir = new TextBox();
            ImToBox = new RadioButton();
            ImToFile = new RadioButton();
            BoxTxt = new RichTextBox();
            label7 = new Label();
            Filetxt = new TextBox();
            colorDialog1 = new ColorDialog();
            ((System.ComponentModel.ISupportInitialize)NumY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NumX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)FontSize).BeginInit();
            SuspendLayout();
            // 
            // BoxFont
            // 
            BoxFont.FormattingEnabled = true;
            BoxFont.Location = new Point(55, 134);
            BoxFont.Name = "BoxFont";
            BoxFont.Size = new Size(167, 25);
            BoxFont.TabIndex = 10;
            BoxFont.SelectedIndexChanged += BoxFont_SelectedIndexChanged;
            // 
            // NumY
            // 
            NumY.Location = new Point(156, 51);
            NumY.Name = "NumY";
            NumY.Size = new Size(66, 25);
            NumY.TabIndex = 9;
            NumY.Value = new decimal(new int[] { 30, 0, 0, 0 });
            NumY.ValueChanged += NumY_ValueChanged;
            // 
            // NumX
            // 
            NumX.Location = new Point(155, 22);
            NumX.Name = "NumX";
            NumX.Size = new Size(67, 25);
            NumX.TabIndex = 8;
            NumX.Value = new decimal(new int[] { 30, 0, 0, 0 });
            NumX.ValueChanged += NumX_ValueChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(443, 426);
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            button1.Location = new Point(461, 12);
            button1.Name = "button1";
            button1.Size = new Size(228, 38);
            button1.TabIndex = 6;
            button1.Text = "Bắt Đầu";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(FontSize);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(NumX);
            groupBox1.Controls.Add(BoxFont);
            groupBox1.Controls.Add(NumY);
            groupBox1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox1.Location = new Point(461, 56);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(228, 165);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "Cài Đặt";
            // 
            // button2
            // 
            button2.Location = new Point(6, 105);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 16;
            button2.Text = "Màu";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // FontSize
            // 
            FontSize.Location = new Point(155, 103);
            FontSize.Name = "FontSize";
            FontSize.Size = new Size(66, 25);
            FontSize.TabIndex = 15;
            FontSize.Value = new decimal(new int[] { 12, 0, 0, 0 });
            FontSize.ValueChanged += FontSize_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(82, 109);
            label4.Name = "label4";
            label4.Size = new Size(67, 19);
            label4.TabIndex = 14;
            label4.Text = "Font Size";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(6, 53);
            label3.Name = "label3";
            label3.Size = new Size(72, 21);
            label3.TabIndex = 13;
            label3.Text = "Toạ độ Y";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(6, 24);
            label2.Name = "label2";
            label2.Size = new Size(73, 21);
            label2.TabIndex = 12;
            label2.Text = "Toạ độ X";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(6, 136);
            label1.Name = "label1";
            label1.Size = new Size(43, 21);
            label1.TabIndex = 11;
            label1.Text = "Font";
            // 
            // ImportDir
            // 
            ImportDir.Location = new Point(561, 386);
            ImportDir.Name = "ImportDir";
            ImportDir.Size = new Size(128, 23);
            ImportDir.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label5.Location = new Point(461, 388);
            label5.Name = "label5";
            label5.Size = new Size(94, 19);
            label5.TabIndex = 16;
            label5.Text = "Import Folder";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label6.Location = new Point(461, 417);
            label6.Name = "label6";
            label6.Size = new Size(97, 19);
            label6.TabIndex = 18;
            label6.Text = "Output Folder";
            // 
            // OutputDir
            // 
            OutputDir.Location = new Point(561, 415);
            OutputDir.Name = "OutputDir";
            OutputDir.Size = new Size(128, 23);
            OutputDir.TabIndex = 17;
            // 
            // ImToBox
            // 
            ImToBox.AutoSize = true;
            ImToBox.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            ImToBox.Location = new Point(461, 227);
            ImToBox.Name = "ImToBox";
            ImToBox.Size = new Size(105, 21);
            ImToBox.TabIndex = 19;
            ImToBox.TabStop = true;
            ImToBox.Text = "Nhập Từ Box";
            ImToBox.UseVisualStyleBackColor = true;
            ImToBox.CheckedChanged += ImToBox_CheckedChanged;
            // 
            // ImToFile
            // 
            ImToFile.AutoSize = true;
            ImToFile.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            ImToFile.Location = new Point(587, 227);
            ImToFile.Name = "ImToFile";
            ImToFile.Size = new Size(102, 21);
            ImToFile.TabIndex = 20;
            ImToFile.TabStop = true;
            ImToFile.Text = "Nhập Từ File";
            ImToFile.UseVisualStyleBackColor = true;
            ImToFile.CheckedChanged += ImToFile_CheckedChanged;
            // 
            // BoxTxt
            // 
            BoxTxt.Location = new Point(461, 284);
            BoxTxt.Name = "BoxTxt";
            BoxTxt.Size = new Size(228, 96);
            BoxTxt.TabIndex = 21;
            BoxTxt.Text = "";
            BoxTxt.TextChanged += BoxTxt_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label7.Location = new Point(458, 257);
            label7.Name = "label7";
            label7.Size = new Size(61, 19);
            label7.TabIndex = 23;
            label7.Text = "File Text";
            // 
            // Filetxt
            // 
            Filetxt.Location = new Point(558, 255);
            Filetxt.Name = "Filetxt";
            Filetxt.Size = new Size(131, 23);
            Filetxt.TabIndex = 22;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(701, 450);
            Controls.Add(label7);
            Controls.Add(Filetxt);
            Controls.Add(BoxTxt);
            Controls.Add(ImToFile);
            Controls.Add(ImToBox);
            Controls.Add(label6);
            Controls.Add(OutputDir);
            Controls.Add(label5);
            Controls.Add(ImportDir);
            Controls.Add(groupBox1);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)NumY).EndInit();
            ((System.ComponentModel.ISupportInitialize)NumX).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)FontSize).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox BoxFont;
        private NumericUpDown NumY;
        private NumericUpDown NumX;
        private PictureBox pictureBox1;
        private Button button1;
        private GroupBox groupBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private NumericUpDown FontSize;
        private TextBox ImportDir;
        private Label label5;
        private Label label6;
        private TextBox OutputDir;
        private RadioButton ImToBox;
        private RadioButton ImToFile;
        private RichTextBox BoxTxt;
        private Label label7;
        private TextBox Filetxt;
        private ColorDialog colorDialog1;
        private Button button2;
    }
}