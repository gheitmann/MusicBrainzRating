#region Copyright (C) 2005-2010 Team MediaPortal

// Copyright (C) 2005-2010 Team MediaPortal
// http://www.team-mediaportal.com
// 
// MediaPortal is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 2 of the License, or
// (at your option) any later version.
// 
// MediaPortal is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with MediaPortal. If not, see <http://www.gnu.org/licenses/>.

#endregion

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using MediaPortal.GUI.Library;
using MediaPortal.Util;

namespace MusicBrainzRating
{
  public partial class MusicBrainzRatingConfig : Form
  {
    public MusicBrainzRatingConfig()
    {
      InitializeComponent();
      LoadSettings();
    }

    #region Settings

    private void LoadSettings()
    {
      try
      {
        Settings.Load();

        usernameTextBox.Text = Settings.Username;
        passwordTextBox.Text = Settings.Password;

        submitRatingsCheckBox.Checked = Settings.SubmitRatings;
        writeToDatabaseCheckBox.Checked = Settings.WriteToDatabase;
        writeToFilePicardCheckBox.Checked = Settings.WriteToFilePicard;
        writeToFileFoobarCheckBox.Checked = Settings.WriteToFileFoobar;

        verboseLoggingCheckBox.Checked = Settings.VerboseLogging;
      }
      catch (Exception ex)
      {
        Log.Error(ex);
      }
    }

    private void SaveSettings()
    {
      Settings.Username = usernameTextBox.Text;
      Settings.Password = passwordTextBox.Text;

      Settings.SubmitRatings = submitRatingsCheckBox.Checked;
      Settings.WriteToDatabase = writeToDatabaseCheckBox.Checked;
      Settings.WriteToFilePicard = writeToFilePicardCheckBox.Checked;
      Settings.WriteToFileFoobar = writeToFileFoobarCheckBox.Checked;

      Settings.VerboseLogging = verboseLoggingCheckBox.Checked;
      Settings.Save();
    }

    #endregion

    #region Windows Forms events

    private void okButton_Click(object sender, EventArgs e)
    {
      SaveSettings();
      Close();
    }

    private void cancelButton_Click(object sender, EventArgs e)
    {
      Close();
    }

    #endregion

    private void pictureBox_Click(object sender, EventArgs e)
    {
      try
      {
        Process.Start("http://musicbrainz.org/");
      }
      catch { }
    }
  }
}