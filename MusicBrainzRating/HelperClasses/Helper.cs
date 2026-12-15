using System;
using MediaPortal.GUI.Library;
using TagLib;
using Tag = TagLib.Id3v2.Tag;

namespace MusicBrainzRating
{
  public static class MusicBrainzHelper
  {
    internal const string defaultPopmUser = "users@musicbrainz.org";
    internal const int defaultRatingValue5 = 255;
    internal const int defaultRatingValue4 = 204;
    internal const int defaultRatingValue3 = 153;
    internal const int defaultRatingValue2 = 102;
    internal const int defaultRatingValue1 = 51;
    internal const int defaultRatingValue0 = 0;

    public static string GetTrackID(string file)
    {
      if (String.IsNullOrEmpty(file)) return null;
      Settings.VerboseLog("GetMusicBrainzTrackID for {0}", file);

      try
      {
        // Set the flag to use the standard System Encoding set by the user
        // Otherwise Latin1 is used as default, which causes characters in various languages being displayed wrong
        TagLib.ByteVector.UseBrokenLatin1Behavior = true;
        TagLib.File tag = TagLib.File.Create(file);
        if (tag == null)
        {
          Log.Warn("GetMusicBrainzTrackID: No tag in file - {0}", file);
          return null;
        }

        string trackID = null;
        switch (tag.MimeType)
        {
          case "taglib/mp3":
            {
              TagLib.Id3v2.Tag id32_tag = tag.GetTag(TagTypes.Id3v2) as TagLib.Id3v2.Tag;
              if (id32_tag != null)
                trackID = id32_tag.MusicBrainzTrackId;
            }
            break;

          case "taglib/ape":
            {
              TagLib.Ape.Tag apetag = tag.GetTag(TagTypes.Ape, false) as TagLib.Ape.Tag;
              if (apetag != null)
                trackID = apetag.MusicBrainzTrackId;
            }
            break;
        }

        if (String.IsNullOrEmpty(trackID))
        {
          Log.Warn("GetMusicBrainzTrackID: No MusicBrainzTrackId found in file - {0}", file);
          return null;
        }

        Settings.VerboseLog("GetMusicBrainzTrackID: TrackID {0} found", trackID);
        return trackID;
      }
      catch (Exception ex)
      {
        Log.Error(ex);
        return null;
      }
    }

    public static void WriteRatingToFile(string file, int rating)
    {
      if (String.IsNullOrEmpty(file)) return;
      Settings.VerboseLog("WriteRatingToFile: rating={1}, file={0}", file, rating);

      try
      {
        // Set the flag to use the standard System Encoding set by the user
        // Otherwise Latin1 is used as default, which causes characters in various languages being displayed wrong
        TagLib.ByteVector.UseBrokenLatin1Behavior = true;
        TagLib.File tag = TagLib.File.Create(file);
        if (tag == null)
        {
          Log.Warn("WriteRatingToFile: No tag in file - {0}", file);
          return;
        }

        switch (tag.MimeType)
        {
          case "taglib/mp3":
            {
              TagLib.Id3v2.Tag id32_tag = tag.GetTag(TagTypes.Id3v2) as TagLib.Id3v2.Tag;
              if (id32_tag != null)
              {
                if (Settings.WriteToFilePicard)
                  WriteToFilePicard(id32_tag, rating);
                if (Settings.WriteToFileFoobar)
                  WriteToFileFoobar(id32_tag, rating);
                tag.Save();
              }
            }
            break;

          default:
            Log.Warn("Writing rating to other tag types than ID3v2 is not supported.");
            break;
        }
      }
      catch (Exception ex)
      {
        Log.Error(ex);
        return;
      }
    }

    private static void WriteToFilePicard(Tag id32Tag, int rating)
    {
      TagLib.Id3v2.PopularimeterFrame popm = TagLib.Id3v2.PopularimeterFrame.Get(id32Tag,
                                                                                 defaultPopmUser,
                                                                                 rating != 0);
      switch (rating)
      {
        case 5:
          popm.Rating = defaultRatingValue5;
          break;
        case 4:
          popm.Rating = defaultRatingValue4;
          break;
        case 3:
          popm.Rating = defaultRatingValue3;
          break;
        case 2:
          popm.Rating = defaultRatingValue2;
          break;
        case 1:
          popm.Rating = defaultRatingValue1;
          break;
        case 0:
          popm.Rating = defaultRatingValue0;
          break;
      }
    }

    private static void WriteToFileFoobar(Tag id32Tag, int rating)
    {
      TagLib.Id3v2.UserTextInformationFrame txxx_rating = TagLib.Id3v2.UserTextInformationFrame.Get(id32Tag, "RATING", true);

      txxx_rating.Text = new string[] {rating.ToString()};
    }
  }
}
