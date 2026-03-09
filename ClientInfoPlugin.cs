using System;
using System.Text;
using System.Net;

namespace DNWS
{
    class ClientInfoPlugin : IPlugin
    {
        protected static System.Collections.Generic.Dictionary<string, int> statDictionary = null;

        public ClientInfoPlugin()
        {
            if (statDictionary == null)
                statDictionary = new System.Collections.Generic.Dictionary<string, int>();
        }

        public void PreProcessing(HTTPRequest request)
        {
            if (request?.Url == null) return;

            if (statDictionary.ContainsKey(request.Url))
                statDictionary[request.Url] = statDictionary[request.Url] + 1;
            else
                statDictionary[request.Url] = 1;
        }

        public HTTPResponse GetResponse(HTTPRequest request)
        {
            string remote = request.getPropertyByKey("remoteendpoint") ?? "";
            string userAgent = (request.getPropertyByKey("user-agent") ?? "").Trim();
            string acceptLang = (request.getPropertyByKey("accept-language") ?? "").Trim();
            string acceptEnc = (request.getPropertyByKey("accept-encoding") ?? "").Trim();

            if (!IPEndPoint.TryParse(remote, out IPEndPoint endpoint))
            {
                endpoint = new IPEndPoint(IPAddress.None, 0);
            }

            var sb = new StringBuilder();
            sb.Append("<html><body><pre>");
            sb.AppendFormat("Client IP: {0}<br/>\n", endpoint.Address);
            sb.AppendFormat("Client Port: {0}<br/>\n", endpoint.Port);
            sb.AppendFormat("Browser Information: {0}<br/>\n", WebUtility.HtmlEncode(userAgent));
            sb.AppendFormat("Accept-Language: {0}<br/>\n", WebUtility.HtmlEncode(acceptLang));
            sb.AppendFormat("Accept-Encoding: {0}<br/>\n", WebUtility.HtmlEncode(acceptEnc));
            sb.Append("</pre></body></html>");

            HTTPResponse response = new HTTPResponse(200);
            response.body = Encoding.UTF8.GetBytes(sb.ToString());
            return response;
        }

        public HTTPResponse PostProcessing(HTTPResponse response)
        {
            throw new NotImplementedException();
        }
    }
}