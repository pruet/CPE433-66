using System;
using System.Collections.Generic;
using System.Text;

namespace DNWS
{
    /// <summary>
    /// Plugin that returns client connection information as an HTML page.
    /// Displays IP, port, browser, language, and encoding details.
    /// </summary>
    class ClientinfoPlugin : IPlugin
    {
        protected static Dictionary<String, int> statDictionary = null;

        public ClientinfoPlugin()
        {
        }

        /// <summary>
        /// Pre-processing hook (not used in this plugin).
        /// </summary>
        public void PreProcessing(HTTPRequest request)
        {
        }

        /// <summary>
        /// Builds and returns an HTML response containing client information.
        /// </summary>
        /// <param name="request">The incoming HTTP request</param>
        /// <returns>HTTP 200 response with client info HTML body</returns>
        public HTTPResponse GetResponse(HTTPRequest request)
        {
            // --- Extract client connection details ---
            string remoteEndPoint = request.getPropertyByKey("RemoteEndPoint");
            
string[] endPointParts = remoteEndPoint.Split(':'); // แก้ error

string clientIP   = endPointParts.Length > 0 ? endPointParts[0].Trim() : "Unknown";
string clientPort = endPointParts.Length > 1 ? endPointParts[1].Trim() : "Unknown";

            // --- Extract HTTP headers ---
            string userAgent      = request.getPropertyByKey("User-Agent");
            string acceptLanguage = request.getPropertyByKey("Accept-Language");
            string acceptEncoding = request.getPropertyByKey("Accept-Encoding");

            // --- Build and return HTML response ---
            string htmlBody = BuildHtmlResponse(clientIP, clientPort, userAgent, acceptLanguage, acceptEncoding);

            HTTPResponse response = new HTTPResponse(200);
            response.body = Encoding.UTF8.GetBytes(htmlBody);

            return response;
        }

        /// <summary>
        /// Constructs the HTML page displaying all client information.
        /// </summary>
        private string BuildHtmlResponse(
            string clientIP,
            string clientPort,
            string userAgent,
            string acceptLanguage,
            string acceptEncoding)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<!DOCTYPE html>");
            sb.Append("<html>");
            sb.Append("<head>");
            sb.Append("<meta charset='UTF-8'>");
            
            sb.Append("<title>Client Info</title>");
            sb.Append("<style>");
            sb.Append("body { background-color: #ebb1d5; font-family: Arial, sans-serif; padding: 20px; }");
            sb.Append("h1  { color: #333; }");
            sb.Append(".info-item { margin: 10px 0; font-size: 16px; }");
            sb.Append(".label { font-weight: bold; color: #7a3b5e; }");
            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<body>");

            sb.Append("<h1>Client Information</h1>");

            sb.AppendFormat("<div class='info-item'><span class='label'>Client IP:</span> {0}</div>",       clientIP);
            sb.AppendFormat("<div class='info-item'><span class='label'>Client Port:</span> {0}</div>",     clientPort);
            sb.AppendFormat("<div class='info-item'><span class='label'>Browser (User-Agent):</span> {0}</div>", userAgent);
            sb.AppendFormat("<div class='info-item'><span class='label'>Accept Language:</span> {0}</div>", acceptLanguage);
            sb.AppendFormat("<div class='info-item'><span class='label'>Accept Encoding:</span> {0}</div>", acceptEncoding);

            sb.Append("</body></html>");

            return sb.ToString();
        }

        /// <summary>
        /// Post-processing hook (not implemented in this plugin).
        /// </summary>
        public HTTPResponse PostProcessing(HTTPResponse response)
        {
            throw new NotImplementedException();
        }
    }
}