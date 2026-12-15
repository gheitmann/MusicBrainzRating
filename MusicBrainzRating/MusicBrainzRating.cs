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
using System.Threading;
using System.Windows.Forms;
using MediaPortal.Configuration;
using MediaPortal.GUI.Library;
using MediaPortal.Player;
using MusicBrainz;
using System.ComponentModel;
using Action = MediaPortal.GUI.Library.Action;

namespace MusicBrainzRating
{
  [PluginIcons("MusicBrainzRating.img.MusicBrainzRating_enabled.png", "MusicBrainzRating.img.MusicBrainzRating_disabled.png")]
  public class MusicBrainzRating : IPlugin, ISetupForm
  {
    Dictionary<string, Rating> _ratings = new Dictionary<string, Rating>();

    #region Action handlers

    private void GUIWindowManager_OnNewAction(Action action)
    {
      if (!g_Player.Playing) return;
      if (!g_Player.IsMusic) return;
      if (GUIWindowManager.ActiveWindow != (int)GUIWindow.Window.WINDOW_MUSIC_PLAYING_NOW) return;

      try
      {
        switch (action.wID)
        {
          case Action.ActionType.REMOTE_0:
            Log.Debug("REMOTE_0");
            SubmitRating(0);
            break;
          case Action.ActionType.REMOTE_1:
            SubmitRating(1);
            break;
          case Action.ActionType.REMOTE_2:
            SubmitRating(2);
            break;
          case Action.ActionType.REMOTE_3:
            SubmitRating(3);
            break;
          case Action.ActionType.REMOTE_4:
            SubmitRating(4);
            break;
          case Action.ActionType.REMOTE_5:
            SubmitRating(5);
            break;

          case Action.ActionType.ACTION_KEY_PRESSED:
            switch (action.m_key.KeyChar)
            {
              case (int)Keys.D0:
                Log.Debug("KeyChar0");
                SubmitRating(0);
                break;
              case (int)Keys.D1:
                SubmitRating(1);
                break;
              case (int)Keys.D2:
                SubmitRating(2);
                break;
              case (int)Keys.D3:
                SubmitRating(3);
                break;
              case (int)Keys.D4:
                SubmitRating(4);
                break;
              case (int)Keys.D5:
                SubmitRating(5);
                break;
            }
            break;
        }
      }
      catch (Exception ex)
      {
        Settings.VerboseLog(ex);
      }
    }

    void g_Player_PlayBackStarted(g_Player.MediaType type, string filename)
    {
      if (type != g_Player.MediaType.Music) return;

      GetRating(filename);
    }

    void g_Player_PlayBackEnded(g_Player.MediaType type, string filename)
    {
      if (type != g_Player.MediaType.Music) return;

      WriteRatingToFile(filename);
    }

    void g_Player_PlayBackStopped(g_Player.MediaType type, int stoptime, string filename)
    {
      if (type != g_Player.MediaType.Music) return;

      WriteRatingToFile(filename);
    }

    #endregion

    #region Get / Set rating

    #region GetRating

    private void GetRating(string filename)
    {
      if (String.IsNullOrEmpty(filename)) return;
      if (!Settings.WriteToDatabase && !Settings.WriteToFile) return;

      BackgroundWorker bgw = new BackgroundWorker();
      bgw.DoWork +=new DoWorkEventHandler(bgw_DoWork);
      bgw.RunWorkerCompleted +=new RunWorkerCompletedEventHandler(bgw_RunWorkerCompleted);
      bgw.RunWorkerAsync(filename);
    }

    void bgw_DoWork(object sender, DoWorkEventArgs e)
    {
      string filename = e.Argument as String;
      if (String.IsNullOrEmpty(filename)) return;

      string trackID = MusicBrainzHelper.GetTrackID(filename);
      if (String.IsNullOrEmpty(trackID)) return;


      // retrieve rating from webservice
      MusicBrainzService service = new MusicBrainzService(Settings.Username, Settings.Password);
      try
      {
        Rating rating = service.Get(new Rating("track", trackID, 0));
        if (rating == null) return;

        e.Result = new KeyValuePair<string, Rating>(filename, rating);
      }
      catch (Exception ex)
      {
        Settings.VerboseLog(ex);
      }
    }

    void bgw_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
    {
      if (e.Result == null) return;
      if (!(e.Result is KeyValuePair<string, Rating>)) return;

      var kvp = (KeyValuePair<string, Rating>)e.Result;
      string file = kvp.Key;
      Rating rating = kvp.Value;

      if (_ratings.ContainsKey(file))
        _ratings[file] = rating;
      else
        _ratings.Add(file, rating);

      WriteRatingToDatabase(file);
    }

    #endregion

    private void WriteRatingToDatabase(string filename)
    {
      if (String.IsNullOrEmpty(filename)) return;
      if (!_ratings.ContainsKey(filename)) return;

      if (!Settings.WriteToDatabase) return;

      int rating = _ratings[filename]._rating;
      MediaPortal.Music.Database.MusicDatabase.Instance.SetRating(filename, rating);
    }

    private void WriteRatingToFile(string filename)
    {
      if (String.IsNullOrEmpty(filename)) return;
      if (!_ratings.ContainsKey(filename)) return;

      if (!Settings.WriteToFile) return;
      if (g_Player.Playing && g_Player.CurrentFile.Equals(filename)) return;

      int rating = _ratings[filename]._rating;
      MusicBrainzHelper.WriteRatingToFile(filename, rating);
    }


    private void SubmitRating(int ratingValue)
    {
      string file = g_Player.CurrentFile;
      if (String.IsNullOrEmpty(file)) return;

      string trackID = MusicBrainzHelper.GetTrackID(file);
      if (String.IsNullOrEmpty(trackID)) return;

      Rating rating = new Rating("track", trackID, ratingValue);

      if (_ratings.ContainsKey(file))
        _ratings[file] = rating;
      else
        _ratings.Add(file, rating);
      
      ParameterizedThreadStart pts = new ParameterizedThreadStart(SubmitRating);
      Thread thread = new Thread(pts);
      thread.Start(rating);
    }

    private void SubmitRating(object arg)
    {
      if (!(arg is Rating)) return;
      Rating rating = (Rating)arg;

      MusicBrainzService service = new MusicBrainzService(Settings.Username, Settings.Password);
      try
      {
        service.Post(rating);
      }
      catch (Exception ex)
      {
        Settings.VerboseLog(ex);
      }
    }

    #endregion

    #region ISetupForm Members

    /// <summary>
    /// Gets the plugin name.
    /// </summary>
    /// <returns>The plugin name.</returns>
    public string PluginName()
    {
      return "MusicBrainzRating";
    }

    /// <summary>
    /// Gets the description of the plugin.
    /// </summary>
    /// <returns>The plugin description.</returns>
    public string Description()
    {
      return "Rate a track on MusicPlayingNow screen and submit rating to MusicBrainz.org.";
    }

    /// <summary>
    /// Gets the plugin author.
    /// </summary>
    /// <returns>The plugin author.</returns>
    public string Author()
    {
      return "chefkoch";
    }

    /// <summary>
    /// Shows the plugin configuration.
    /// </summary>
    public void ShowPlugin()
    {
      new MusicBrainzRatingConfig().ShowDialog();
    }

    /// <summary>
    /// Determines whether this plugin can be enabled.
    /// </summary>
    /// <returns>
    /// <c>true</c> if this plugin can be enabled; otherwise, <c>false</c>.
    /// </returns>
    public bool CanEnable()
    {
      return true;
    }

    /// <summary>
    /// Gets the window id.
    /// </summary>
    /// <returns>The window id.</returns>
    public int GetWindowId()
    {
      // WindowID of windowplugin belonging to this setup
      // enter your own unique code
      return -1;
    }

    /// <summary>
    /// Defaults enabled.
    /// </summary>
    /// <returns>true if this plugin is enabled by default, otherwise false.</returns>
    public bool DefaultEnabled()
    {
      return true;
    }

    /// <summary>
    /// Determines whether this plugin has setup.
    /// </summary>
    /// <returns>
    /// <c>true</c> if this plugin has setup; otherwise, <c>false</c>.
    /// </returns>
    public bool HasSetup()
    {
      return true;
    }

    /// <summary>
    /// If the plugin should have it's own button on the main menu of Mediaportal then it
    /// should return true to this method, otherwise if it should not be on home
    /// it should return false
    /// </summary>
    /// <param name="strButtonText">text the button should have</param>
    /// <param name="strButtonImage">image for the button, or empty for default</param>
    /// <param name="strButtonImageFocus">image for the button, or empty for default</param>
    /// <param name="strPictureImage">subpicture for the button or empty for none</param>
    /// <returns>true : plugin needs it's own button on home
    /// false : plugin does not need it's own button on home</returns>
    public bool GetHome(out string strButtonText, out string strButtonImage,
                        out string strButtonImageFocus, out string strPictureImage)
    {
      strButtonText = PluginName();
      strButtonImage = String.Empty;
      strButtonImageFocus = String.Empty;
      strPictureImage = String.Empty;
      return false;
    }

    #endregion

    #region IPlugin Member

    /// <summary>
    /// This method will be called by mediaportal to start your process plugin
    /// </summary>
    public void Start()
    {
      Settings.Load();

      GUIWindowManager.OnNewAction += new OnActionHandler(GUIWindowManager_OnNewAction);
      g_Player.PlayBackStarted += new g_Player.StartedHandler(g_Player_PlayBackStarted);
      g_Player.PlayBackEnded += new g_Player.EndedHandler(g_Player_PlayBackEnded);
      g_Player.PlayBackStopped += new g_Player.StoppedHandler(g_Player_PlayBackStopped);
    }

    /// <summary>
    /// This method will be called by mediaportal to stop your process plugin
    /// </summary>
    public void Stop()
    {
      GUIWindowManager.OnNewAction -= new OnActionHandler(GUIWindowManager_OnNewAction);
      g_Player.PlayBackStarted -= new g_Player.StartedHandler(g_Player_PlayBackStarted);
      g_Player.PlayBackEnded -= new g_Player.EndedHandler(g_Player_PlayBackEnded);
      g_Player.PlayBackStopped -= new g_Player.StoppedHandler(g_Player_PlayBackStopped);
    }

    #endregion
  }
}