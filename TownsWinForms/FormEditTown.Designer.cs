namespace TownsWinForms
{
    partial class FormEditTown
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonCancel = new Button();
            buttonEditTown = new Button();
            label1 = new Label();
            textBoxTownName = new TextBox();
            SuspendLayout();
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(170, 89);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(119, 30);
            buttonCancel.TabIndex = 7;
            buttonCancel.Text = "Отказ";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonEditTown
            // 
            buttonEditTown.DialogResult = DialogResult.OK;
            buttonEditTown.Location = new Point(31, 89);
            buttonEditTown.Name = "buttonEditTown";
            buttonEditTown.Size = new Size(119, 30);
            buttonEditTown.TabIndex = 6;
            buttonEditTown.Text = "Редактирай";
            buttonEditTown.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 22);
            label1.Name = "label1";
            label1.Size = new Size(77, 15);
            label1.TabIndex = 5;
            label1.Text = "Име на град:";
            // 
            // textBoxTownName
            // 
            textBoxTownName.Location = new Point(31, 40);
            textBoxTownName.Name = "textBoxTownName";
            textBoxTownName.Size = new Size(258, 23);
            textBoxTownName.TabIndex = 4;
            // 
            // FormEditTown
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(331, 160);
            Controls.Add(buttonCancel);
            Controls.Add(buttonEditTown);
            Controls.Add(label1);
            Controls.Add(textBoxTownName);
            Name = "FormEditTown";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Редактиране на град";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonCancel;
        private Button buttonEditTown;
        private Label label1;
        private TextBox textBoxTownName;
    }
}