namespace WordInformation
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
            okBtn = new Button();
            resultLbl = new Label();
            inputBox = new TextBox();
            resultBox = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // okBtn
            // 
            okBtn.Location = new Point(91, 99);
            okBtn.Name = "okBtn";
            okBtn.Size = new Size(49, 23);
            okBtn.TabIndex = 0;
            okBtn.Text = "Ok";
            okBtn.UseVisualStyleBackColor = true;
            okBtn.Click += ok_Click;
            // 
            // resultLbl
            // 
            resultLbl.AutoSize = true;
            resultLbl.Location = new Point(66, 140);
            resultLbl.Name = "resultLbl";
            resultLbl.Size = new Size(42, 15);
            resultLbl.TabIndex = 1;
            resultLbl.Text = "Result:";
            // 
            // inputBox
            // 
            inputBox.Location = new Point(66, 56);
            inputBox.Name = "inputBox";
            inputBox.Size = new Size(148, 23);
            inputBox.TabIndex = 1;
            // 
            // resultBox
            // 
            resultBox.Location = new Point(66, 169);
            resultBox.Name = "resultBox";
            resultBox.ReadOnly = true;
            resultBox.Size = new Size(148, 23);
            resultBox.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(71, 29);
            label1.Name = "label1";
            label1.Size = new Size(69, 15);
            label1.TabIndex = 4;
            label1.Text = "Enter Word:";
            // 
            // Form1
            // 
            AcceptButton = okBtn;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(289, 233);
            Controls.Add(label1);
            Controls.Add(resultBox);
            Controls.Add(inputBox);
            Controls.Add(resultLbl);
            Controls.Add(okBtn);
            Name = "Form1";
            Text = "Verb, Noun, or Adjective?";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button okBtn;
        private Label resultLbl;
        private TextBox inputBox;
        private TextBox resultBox;
        private Label label1;
    }
}
