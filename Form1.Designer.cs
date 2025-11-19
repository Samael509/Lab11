namespace Lab11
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
            labelWord = new Label();
            textBoxInput = new TextBox();
            labelCorrect = new Label();
            labelIncorrect = new Label();
            buttonRestart = new Button();
            SuspendLayout();
            // 
            // labelWord
            // 
            labelWord.AutoSize = true;
            labelWord.Location = new Point(274, 70);
            labelWord.Name = "labelWord";
            labelWord.Size = new Size(38, 15);
            labelWord.TabIndex = 0;
            labelWord.Text = "label1";
            // 
            // textBoxInput
            // 
            textBoxInput.Location = new Point(239, 169);
            textBoxInput.Name = "textBoxInput";
            textBoxInput.Size = new Size(100, 23);
            textBoxInput.TabIndex = 1;
            textBoxInput.KeyDown += textBoxInput_KeyDown_1;
            // 
            // labelCorrect
            // 
            labelCorrect.AutoSize = true;
            labelCorrect.Location = new Point(84, 70);
            labelCorrect.Name = "labelCorrect";
            labelCorrect.Size = new Size(67, 15);
            labelCorrect.TabIndex = 2;
            labelCorrect.Text = "правильно";
            // 
            // labelIncorrect
            // 
            labelIncorrect.AutoSize = true;
            labelIncorrect.Location = new Point(440, 70);
            labelIncorrect.Name = "labelIncorrect";
            labelIncorrect.Size = new Size(80, 15);
            labelIncorrect.TabIndex = 3;
            labelIncorrect.Text = "неправильно";
            // 
            // buttonRestart
            // 
            buttonRestart.Location = new Point(405, 169);
            buttonRestart.Name = "buttonRestart";
            buttonRestart.Size = new Size(75, 23);
            buttonRestart.TabIndex = 4;
            buttonRestart.Text = "Заново";
            buttonRestart.UseVisualStyleBackColor = true;
            buttonRestart.Click += buttonRestart_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(571, 287);
            Controls.Add(buttonRestart);
            Controls.Add(labelIncorrect);
            Controls.Add(labelCorrect);
            Controls.Add(textBoxInput);
            Controls.Add(labelWord);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelWord;
        private TextBox textBoxInput;
        private Label labelCorrect;
        private Label labelIncorrect;
        private Button buttonRestart;
    }
}
