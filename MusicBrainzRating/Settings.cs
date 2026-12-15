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
using System.IO;
using System.Reflection;
using MediaPortal.Configuration;
using MediaPortal.GUI.Library;
using MediaPortal.Util;
using Log = MediaPortal.ServiceImplementations.Log;

namespace MusicBrainzRating
{
  internal static class Settings
  {
    #region Properties

    private const string PLUGIN_NAME = "MusicBrainzRating";

    internal static string Username { get; set; }
    internal static string Password { get; set; }

    internal static bool SubmitRatings { get; set; }
    internal static bool WriteToDatabase { get; set; }

    internal static bool WriteToFile
    {
      get { return WriteToFilePicard || WriteToFileFoobar; }
    }
    internal static bool WriteToFilePicard { get; set; }
    internal static bool WriteToFileFoobar { get; set; }

    internal static bool VerboseLogging { get; set; }

    #endregion

    public static void Load()
    {
      Log.Info("{0}: Settings.Load()", PLUGIN_NAME);

      using (
        MediaPortal.Profile.Settings xmlReader =
          new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml")))
      {
        Username = xmlReader.GetValueAsString(PLUGIN_NAME, "Username", string.Empty);
        Password = xmlReader.GetValueAsString(PLUGIN_NAME, "Password", string.Empty);

        SubmitRatings = xmlReader.GetValueAsBool(PLUGIN_NAME, "SubmitRatings", true);
        WriteToDatabase = xmlReader.GetValueAsBool(PLUGIN_NAME, "WriteToDatabase", true);

        WriteToFilePicard = xmlReader.GetValueAsBool(PLUGIN_NAME, "WriteToFilePicard", false);
        WriteToFileFoobar = xmlReader.GetValueAsBool(PLUGIN_NAME, "WriteToFileFoobar", false);

        VerboseLogging = xmlReader.GetValueAsBool(PLUGIN_NAME, "VerboseLogging", true);
      }
    }

    public static void Save()
    {
      Log.Info("{0}: Settings.Save()", PLUGIN_NAME);

      using (
        MediaPortal.Profile.Settings xmlWriter =
          new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml")))
      {
        xmlWriter.SetValue(PLUGIN_NAME, "Username", Username);
        xmlWriter.SetValue(PLUGIN_NAME, "Password", Password);

        xmlWriter.SetValueAsBool(PLUGIN_NAME, "SubmitRatings", SubmitRatings);
        xmlWriter.SetValueAsBool(PLUGIN_NAME, "WriteToDatabase", WriteToDatabase);

        xmlWriter.SetValueAsBool(PLUGIN_NAME, "WriteToFilePicard", WriteToFilePicard);
        xmlWriter.SetValueAsBool(PLUGIN_NAME, "WriteToFileFoobar", WriteToFileFoobar);

        xmlWriter.SetValueAsBool(PLUGIN_NAME, "VerboseLogging", VerboseLogging);
      }
    }

    public static void VerboseLog(string format, params object[] arg)
    {
      if (VerboseLogging)
        Log.Debug(PLUGIN_NAME + ": " + format, arg);
    }
    public static void VerboseLog(Exception ex)
    {
      if (VerboseLogging)
        Log.Error(ex);
      else
        Log.Error(PLUGIN_NAME + " ERROR: {0}", ex.Message);
    }
  }
}