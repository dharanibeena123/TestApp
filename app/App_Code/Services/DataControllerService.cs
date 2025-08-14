using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.Script.Services;
using Newtonsoft.Json.Linq;
using MyCompany.Data;

namespace MyCompany.Services
{
    [WebService(Namespace="http://www.codeontime.com/productsdaf.aspx")]
    [WebServiceBinding(ConformsTo=WsiProfiles.BasicProfile1_1)]
    [ScriptService]
    public class DataControllerService : System.Web.Services.WebService
    {

        public DataControllerService()
        {
        }

        protected List<string[]> Permalinks
        {
            get
            {
                var links = ((List<string[]>)(HttpContext.Current.Session["Permalinks"]));
                if (links == null)
                {
                    links = new List<string[]>();
                    HttpContext.Current.Session["Permalinks"] = links;
                }
                return links;
            }
        }

        [WebMethod(EnableSession=true)]
        [ScriptMethod]
        public ViewPage GetPage(string controller, string view, PageRequest request)
        {
            return ControllerFactory.CreateDataController().GetPage(controller, view, request);
        }

        [WebMethod(EnableSession=true)]
        [ScriptMethod]
        public ActionResult[] ExecuteList(ActionArgs[] requests)
        {
            return ((DataControllerBase)(ControllerFactory.CreateDataController())).ExecuteList(requests);
        }

        [WebMethod(EnableSession=true)]
        [ScriptMethod]
        public ViewPage[] GetPageList(PageRequest[] requests)
        {
            return ((DataControllerBase)(ControllerFactory.CreateDataController())).GetPageList(requests);
        }

        [WebMethod(EnableSession=true)]
        [ScriptMethod]
        public object[] GetListOfValues(string controller, string view, DistinctValueRequest request)
        {
            return ControllerFactory.CreateDataController().GetListOfValues(controller, view, request);
        }

        [WebMethod(EnableSession=true)]
        [ScriptMethod]
        public ActionResult Execute(string controller, string view, ActionArgs args)
        {
            return ControllerFactory.CreateDataController().Execute(controller, view, args);
        }

        [WebMethod(EnableSession=true)]
        [ScriptMethod]
        public string[] GetCompletionList(string prefixText, int count, string contextKey)
        {
            return ControllerFactory.CreateAutoCompleteManager().GetCompletionList(prefixText, count, contextKey);
        }

        protected string[] FindPermalink(string link)
        {
            foreach (var entry in Permalinks)
                if (entry[0] == link)
                    return entry;
            return null;
        }

        [WebMethod(EnableSession=true)]
        [ScriptMethod]
        public void SavePermalink(string link, string html)
        {
            var permalink = FindPermalink(link);
            if (Permalinks.Contains(permalink))
                Permalinks.Remove(permalink);
            if (!(string.IsNullOrEmpty(html)))
                Permalinks.Insert(0, new string[] {
                            link,
                            html});
            else
            {
                if (Permalinks.Count > 0)
                    Permalinks.RemoveAt(0);
            }
            while (Permalinks.Count > 10)
                Permalinks.RemoveAt((Permalinks.Count - 1));
        }

        [WebMethod]
        [ScriptMethod]
        public string EncodePermalink(string link, bool rooted)
        {
            var request = HttpContext.Current.Request;
            if (rooted)
            {
                var appPath = request.ApplicationPath;
                if (appPath.Equals("/"))
                    appPath = string.Empty;
                return string.Format("{0}://{1}{2}/default.aspx?_link={3}", request.Url.Scheme, request.Url.Authority, appPath, HttpUtility.UrlEncode(StringEncryptor.ToString(link)));
            }
            else
            {
                var linkSegments = link.Split('?');
                var arguments = string.Empty;
                if (linkSegments.Length > 1)
                    arguments = linkSegments[1];
                return string.Format("{0}?_link={1}", linkSegments[0], HttpUtility.UrlEncode(StringEncryptor.ToString(arguments)));
            }
        }

        [WebMethod(EnableSession=true)]
        [ScriptMethod]
        public string[][] ListAllPermalinks()
        {
            return Permalinks.ToArray();
        }

        [WebMethod(EnableSession=true)]
        [ScriptMethod]
        public string GetSurvey(string survey)
        {
            return ControllerFactory.GetSurvey(survey);
        }

        [WebMethod(EnableSession=true)]
        [ScriptMethod]
        public object Login(string username, string password, bool createPersistentCookie)
        {
            return ApplicationServices.Login(username, password, createPersistentCookie);
        }

        [WebMethod(EnableSession=true)]
        [ScriptMethod]
        public void Logout()
        {
            ApplicationServices.Logout();
        }

        [WebMethod(EnableSession=true)]
        [ScriptMethod]
        public string[] Roles()
        {
            return ApplicationServices.Roles();
        }

        [WebMethod(EnableSession=true)]
        [ScriptMethod]
        public object Themes()
        {
            return ApplicationServices.Themes().ToString();
        }

        public virtual object Invoke(string method, JObject args)
        {
            ServiceRequestHandler handler = null;
            object result = null;
            if (ApplicationServices.RequestHandlers.TryGetValue(method.ToLower(), out handler))
                result = handler.HandleRequest(this, args);
            return result;
        }
    }
}
