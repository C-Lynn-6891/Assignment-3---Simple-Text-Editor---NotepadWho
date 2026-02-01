namespace Assignment_3_Simple_Text_Editor
{
    partial class FormNotepadWho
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
            txtMain = new TextBox();
            txtFileName = new TextBox();
            label1 = new Label();
            btnOpenFile = new Button();
            btnSaveFile = new Button();
            SuspendLayout();
            // 
            // txtMain
            // 
            txtMain.BackColor = Color.Black;
            txtMain.BorderStyle = BorderStyle.FixedSingle;
            txtMain.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMain.ForeColor = Color.Lime;
            txtMain.Location = new Point(134, 34);
            txtMain.Multiline = true;
            txtMain.Name = "txtMain";
            txtMain.ScrollBars = ScrollBars.Both;
            txtMain.Size = new Size(654, 404);
            txtMain.TabIndex = 0;
            // 
            // txtFileName
            // 
            txtFileName.Location = new Point(134, 7);
            txtFileName.Name = "txtFileName";
            txtFileName.Size = new Size(654, 27);
            txtFileName.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(38, 11);
            label1.Name = "label1";
            label1.Size = new Size(90, 23);
            label1.TabIndex = 2;
            label1.Text = "File Name";
            // 
            // btnOpenFile
            // 
            btnOpenFile.Location = new Point(9, 61);
            btnOpenFile.Name = "btnOpenFile";
            btnOpenFile.Size = new Size(94, 29);
            btnOpenFile.TabIndex = 3;
            btnOpenFile.Text = "Open File ";
            btnOpenFile.UseVisualStyleBackColor = true;
            btnOpenFile.Click += btnOpenFile_Click;
            // 
            // btnSaveFile
            // 
            btnSaveFile.Location = new Point(9, 96);
            btnSaveFile.Name = "btnSaveFile";
            btnSaveFile.Size = new Size(94, 29);
            btnSaveFile.TabIndex = 4;
            btnSaveFile.Text = "Save File ";
            btnSaveFile.UseVisualStyleBackColor = true;
            btnSaveFile.Click += btnSaveFile_Click;
            // 
            // FormNotepadWho
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSaveFile);
            Controls.Add(btnOpenFile);
            Controls.Add(label1);
            Controls.Add(txtFileName);
            Controls.Add(txtMain);
            Name = "FormNotepadWho";
            Text = "NotepadWho";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMain;
        private TextBox txtFileName;
        private Label label1;
        private Button btnOpenFile;
        private Button btnSaveFile;
    }
}
