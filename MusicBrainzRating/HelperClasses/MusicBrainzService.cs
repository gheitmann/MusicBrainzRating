// MusicBrainzService.cs
//
// Copyright (c) 2008 Scott Peterson <lunchtimemama@gmail.com>
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in
// all copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
// THE SOFTWARE.

using System;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;

namespace MusicBrainz
{
  public class MusicBrainzService
  {
    string host = "musicbrainz.org";
    int port = 80;
    string pathPrefix = "/ws";
    string realm = "musicbrainz.org";

    private const string baseURL = "http://musicbrainz.org/ws/1/";

    private string ratingURL = baseURL + "rating/";

    readonly NetworkCredential _networkCredential;

    public MusicBrainzService(string user, string password)
    {
      _networkCredential = new NetworkCredential(user, password);
    }

    public void Post(Rating rating)
    {
      Uri address = new Uri(ratingURL);

      // Create the web request
      HttpWebRequest request = WebRequest.Create(address) as HttpWebRequest;

      // Add authentication to request
      request.Credentials = _networkCredential;

      // Set type to POST
      request.Method = "POST";
      request.ContentType = "application/x-www-form-urlencoded";

      StringBuilder data = new StringBuilder();
      data.Append("entity=");
      data.Append(rating._entity);
      data.Append("&id=");
      data.Append(rating._id);
      data.Append("&rating=");
      data.Append(rating._rating);

      // Create a byte array of the data we want to send  
      byte[] byteData = UTF8Encoding.UTF8.GetBytes(data.ToString());

      // Set the content length in the request headers  
      request.ContentLength = byteData.Length;

      // Write data  
      using (Stream postStream = request.GetRequestStream())
      {
        postStream.Write(byteData, 0, byteData.Length);
      }

      // Get response  
      using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
      {
        // Get the response stream  
        StreamReader reader = new StreamReader(response.GetResponseStream());

        // Console application output  
        Console.WriteLine(reader.ReadToEnd());
      }
    }

    public Rating Get(Rating rating)
    {
      if (rating == null) return null;

      StringBuilder data = new StringBuilder();
      data.Append("?entity=");
      data.Append(rating._entity);
      data.Append("&id=");
      data.Append(rating._id);
      data.Append("&type=xml");
      Uri address = new Uri(ratingURL + data);

      // Create the web request
      HttpWebRequest request = WebRequest.Create(address) as HttpWebRequest;

      // Add authentication to request
      request.Credentials = _networkCredential;

      // Get response
      HttpWebResponse response;
      try
      {
        response = request.GetResponse() as HttpWebResponse;
      }
      catch (WebException)
      {
        return null;
      }
      if (response == null) return null;

      // Get the response stream  
      StreamReader reader = new StreamReader(response.GetResponseStream());

      try
      {
        XmlDocument x = new XmlDocument();
        x.Load(reader);

        if (x.DocumentElement == null) return null;
        if (x.DocumentElement.Name != "metadata") return null;

        rating._rating = int.Parse(x.DocumentElement.InnerText);
      }
      catch
      {
        return null;
      }

      return rating;
    }
  }
}
