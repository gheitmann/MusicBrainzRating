using System;
using System.Text;
using System.Xml;

namespace MusicBrainz
{
  public class Rating
  {
    public string _entity = "track";
    public string _id = "26f1ffc7-491b-46e4-b682-21e7bcafebfe";
    public int _rating = 4;

    public Rating(string entity, string id, int rating)
    {
      _entity = entity;
      _id = id;
      _rating = rating;
    }
  }
}
