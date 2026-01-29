using System;
using System.Collections.Generic;
using System.Text;

namespace DNWS
{
  class ClientinfoPlugin : IPlugin
  {
    protected static Dictionary<String, int> statDictionary = null;
    public ClientinfoPlugin()
    {
      
    }

    public void PreProcessing(HTTPRequest request)
    {
      
    }
    public HTTPResponse GetResponse(HTTPRequest request)
    {
      HTTPResponse response = null;
      StringBuilder sb = new StringBuilder();

      string clientInfo = request.getPropertyByKey("RemoteEndPoint");
      string clientIP = clientInfo.Split(',')[0].Trim(); // Extract IP from RemoteEndPoint string
      string clientPort = clientInfo.Split(',')[1].Trim(); // Extract Port from RemoteEndPoint string
      string browserInfo = request.getPropertyByKey("User-Agent");
      string acceptLanguage = request.getPropertyByKey("Accept-Language");
      string acceptEncoding = request.getPropertyByKey("Accept-Encoding");
      

      sb.Append("<html><head><style>body { background-color: #ebb1d5; }</style></head>");
      sb.Append("<html><body><h1>Client Info:</h1>");
      sb.Append("Client IP: " + clientIP + "<br/>");
      sb.Append("Client Port: " + clientPort + "<br/>");
      sb.Append("Browser Info: " + browserInfo + "<br/>");
      sb.Append("Accept Language: " + acceptLanguage + "<br/>");
      sb.Append("Accept Encoding: " + acceptEncoding + "<br/>");
      sb.Append("</body></html>");
      response = new HTTPResponse(200);
      response.body = Encoding.UTF8.GetBytes(sb.ToString());
      return response;
    }

    public HTTPResponse PostProcessing(HTTPResponse response)
    {
      throw new NotImplementedException();
    }
  }
}