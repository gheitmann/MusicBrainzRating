namespace MusicBrainzRating
{
  partial class MusicBrainzRatingConfig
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
      this.cancelButton = new System.Windows.Forms.Button();
      this.okButton = new System.Windows.Forms.Button();
      this.passwordTextBox = new System.Windows.Forms.TextBox();
      this.usernameTextBox = new System.Windows.Forms.TextBox();
      this.label1 = new System.Windows.Forms.Label();
      this.label2 = new System.Windows.Forms.Label();
      this.pictureBox = new System.Windows.Forms.PictureBox();
      this.verboseLoggingCheckBox = new System.Windows.Forms.CheckBox();
      this.groupBoxLogin = new System.Windows.Forms.GroupBox();
      this.groupBoxRatings = new System.Windows.Forms.GroupBox();
      this.writeToFilePicardCheckBox = new System.Windows.Forms.CheckBox();
      this.writeToDatabaseCheckBox = new System.Windows.Forms.CheckBox();
      this.submitRatingsCheckBox = new System.Windows.Forms.CheckBox();
      this.writeToFileFoobarCheckBox = new System.Windows.Forms.CheckBox();
      ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
      this.groupBoxLogin.SuspendLayout();
      this.groupBoxRatings.SuspendLayout();
      this.SuspendLayout();
      // 
      // cancelButton
      // 
      this.cancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.cancelButton.Location = new System.Drawing.Point(225, 251);
      this.cancelButton.Name = "cancelButton";
      this.cancelButton.Size = new System.Drawing.Size(75, 23);
      this.cancelButton.TabIndex = 58;
      this.cancelButton.Text = "Cancel";
      this.cancelButton.UseVisualStyleBackColor = true;
      this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
      // 
      // okButton
      // 
      this.okButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.okButton.Location = new System.Drawing.Point(144, 251);
      this.okButton.Name = "okButton";
      this.okButton.Size = new System.Drawing.Size(75, 23);
      this.okButton.TabIndex = 59;
      this.okButton.Text = "OK";
      this.okButton.UseVisualStyleBackColor = true;
      this.okButton.Click += new System.EventHandler(this.okButton_Click);
      // 
      // passwordTextBox
      // 
      this.passwordTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.passwordTextBox.Location = new System.Drawing.Point(70, 45);
      this.passwordTextBox.Name = "passwordTextBox";
      this.passwordTextBox.PasswordChar = '*';
      this.passwordTextBox.Size = new System.Drawing.Size(212, 20);
      this.passwordTextBox.TabIndex = 60;
      // 
      // usernameTextBox
      // 
      this.usernameTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.usernameTextBox.Location = new System.Drawing.Point(70, 19);
      this.usernameTextBox.Name = "usernameTextBox";
      this.usernameTextBox.Size = new System.Drawing.Size(212, 20);
      this.usernameTextBox.TabIndex = 61;
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(6, 22);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(58, 13);
      this.label1.TabIndex = 62;
      this.label1.Text = "Username:";
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(6, 48);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(56, 13);
      this.label2.TabIndex = 63;
      this.label2.Text = "Password:";
      // 
      // pictureBox
      // 
      this.pictureBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.pictureBox.Cursor = System.Windows.Forms.Cursors.Hand;
      this.pictureBox.Image = global::MusicBrainzRating.Properties.Resources.powered_by_musicbrainz;
      this.pictureBox.Location = new System.Drawing.Point(12, 243);
      this.pictureBox.Name = "pictureBox";
      this.pictureBox.Size = new System.Drawing.Size(88, 31);
      this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
      this.pictureBox.TabIndex = 64;
      this.pictureBox.TabStop = false;
      this.pictureBox.Click += new System.EventHandler(this.pictureBox_Click);
      // 
      // verboseLoggingCheckBox
      // 
      this.verboseLoggingCheckBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.verboseLoggingCheckBox.AutoSize = true;
      this.verboseLoggingCheckBox.Location = new System.Drawing.Point(12, 220);
      this.verboseLoggingCheckBox.Name = "verboseLoggingCheckBox";
      this.verboseLoggingCheckBox.Size = new System.Drawing.Size(106, 17);
      this.verboseLoggingCheckBox.TabIndex = 65;
      this.verboseLoggingCheckBox.Text = "Verbose Logging";
      this.verboseLoggingCheckBox.UseVisualStyleBackColor = true;
      // 
      // groupBoxLogin
      // 
      this.groupBoxLogin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.groupBoxLogin.Controls.Add(this.usernameTextBox);
      this.groupBoxLogin.Controls.Add(this.label1);
      this.groupBoxLogin.Controls.Add(this.passwordTextBox);
      this.groupBoxLogin.Controls.Add(this.label2);
      this.groupBoxLogin.Location = new System.Drawing.Point(12, 12);
      this.groupBoxLogin.Name = "groupBoxLogin";
      this.groupBoxLogin.Size = new System.Drawing.Size(288, 76);
      this.groupBoxLogin.TabIndex = 66;
      this.groupBoxLogin.TabStop = false;
      this.groupBoxLogin.Text = "MusicBrainz login";
      // 
      // groupBoxRatings
      // 
      this.groupBoxRatings.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.groupBoxRatings.Controls.Add(this.writeToFileFoobarCheckBox);
      this.groupBoxRatings.Controls.Add(this.writeToFilePicardCheckBox);
      this.groupBoxRatings.Controls.Add(this.writeToDatabaseCheckBox);
      this.groupBoxRatings.Controls.Add(this.submitRatingsCheckBox);
      this.groupBoxRatings.Location = new System.Drawing.Point(12, 94);
      this.groupBoxRatings.Name = "groupBoxRatings";
      this.groupBoxRatings.Size = new System.Drawing.Size(288, 120);
      this.groupBoxRatings.TabIndex = 67;
      this.groupBoxRatings.TabStop = false;
      this.groupBoxRatings.Text = "Rating settings";
      // 
      // writeToFilePicardCheckBox
      // 
      this.writeToFilePicardCheckBox.AutoSize = true;
      this.writeToFilePicardCheckBox.Location = new System.Drawing.Point(9, 65);
      this.writeToFilePicardCheckBox.Name = "writeToFilePicardCheckBox";
      this.writeToFilePicardCheckBox.Size = new System.Drawing.Size(260, 17);
      this.writeToFilePicardCheckBox.TabIndex = 3;
      this.writeToFilePicardCheckBox.Text = "Retrieve ratings and write to ID3v2 tag like Picard";
      this.writeToFilePicardCheckBox.UseVisualStyleBackColor = true;
      // 
      // writeToDatabaseCheckBox
      // 
      this.writeToDatabaseCheckBox.AutoSize = true;
      this.writeToDatabaseCheckBox.Location = new System.Drawing.Point(9, 42);
      this.writeToDatabaseCheckBox.Name = "writeToDatabaseCheckBox";
      this.writeToDatabaseCheckBox.Size = new System.Drawing.Size(254, 17);
      this.writeToDatabaseCheckBox.TabIndex = 2;
      this.writeToDatabaseCheckBox.Text = "Retrieve ratings and write to MP music database";
      this.writeToDatabaseCheckBox.UseVisualStyleBackColor = true;
      // 
      // submitRatingsCheckBox
      // 
      this.submitRatingsCheckBox.AutoSize = true;
      this.submitRatingsCheckBox.Location = new System.Drawing.Point(9, 19);
      this.submitRatingsCheckBox.Name = "submitRatingsCheckBox";
      this.submitRatingsCheckBox.Size = new System.Drawing.Size(164, 17);
      this.submitRatingsCheckBox.TabIndex = 0;
      this.submitRatingsCheckBox.Text = "Submit ratings to MusicBrainz";
      this.submitRatingsCheckBox.UseVisualStyleBackColor = true;
      // 
      // writeToFileFoobarCheckBox
      // 
      this.writeToFileFoobarCheckBox.AutoSize = true;
      this.writeToFileFoobarCheckBox.Location = new System.Drawing.Point(9, 88);
      this.writeToFileFoobarCheckBox.Name = "writeToFileFoobarCheckBox";
      this.writeToFileFoobarCheckBox.Size = new System.Drawing.Size(263, 17);
      this.writeToFileFoobarCheckBox.TabIndex = 4;
      this.writeToFileFoobarCheckBox.Text = "Retrieve ratings and write to ID3v2 tag like Foobar";
      this.writeToFileFoobarCheckBox.UseVisualStyleBackColor = true;
      // 
      // MusicBrainzRatingConfig
      // 
      this.AcceptButton = this.okButton;
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.cancelButton;
      this.ClientSize = new System.Drawing.Size(312, 282);
      this.Controls.Add(this.groupBoxRatings);
      this.Controls.Add(this.groupBoxLogin);
      this.Controls.Add(this.verboseLoggingCheckBox);
      this.Controls.Add(this.pictureBox);
      this.Controls.Add(this.okButton);
      this.Controls.Add(this.cancelButton);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "MusicBrainzRatingConfig";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "MusicBrainz configuration";
      ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
      this.groupBoxLogin.ResumeLayout(false);
      this.groupBoxLogin.PerformLayout();
      this.groupBoxRatings.ResumeLayout(false);
      this.groupBoxRatings.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Button cancelButton;
    private System.Windows.Forms.Button okButton;
    private System.Windows.Forms.TextBox passwordTextBox;
    private System.Windows.Forms.TextBox usernameTextBox;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.PictureBox pictureBox;
    private System.Windows.Forms.CheckBox verboseLoggingCheckBox;
    private System.Windows.Forms.GroupBox groupBoxLogin;
    private System.Windows.Forms.GroupBox groupBoxRatings;
    private System.Windows.Forms.CheckBox submitRatingsCheckBox;
    private System.Windows.Forms.CheckBox writeToFilePicardCheckBox;
    private System.Windows.Forms.CheckBox writeToDatabaseCheckBox;
    private System.Windows.Forms.CheckBox writeToFileFoobarCheckBox;
  }
}