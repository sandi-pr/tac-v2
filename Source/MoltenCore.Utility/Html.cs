using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HtmlAgilityPack;

namespace MoltenCore.Utility
{
    public class Html
    {
        public static List<string> GetAttributeValues(string attributeName, string html)
        {
            var ret = new List<string>();
            var doc = new HtmlAgilityPack.HtmlDocument();
            doc.LoadHtml(html);
            foreach(var item in doc.DocumentNode.SelectNodes("//*[@" + attributeName + "]"))
            {
                var val = item.Attributes[attributeName].Value;
                ret.Add(val);
            }
            return ret;
        }

        public static string Css = @"
body{ font-family:verdana; }
table {width:100%;border-collapse:collapse;} 
tr {} 
th{color: white; background: black; } 
th,td {border: 1px solid black;padding: 8px;}
        ";
        public static string RenderToTable(List<object> items, List<PropertyInfo> props, string title)
        {
            var table = "<html><head><title>" + title + "</title></head>";
            table += "<body><style>"+Css+"</style><table><tr>";
            foreach (var prop in props)
            {
                table += "<th>" + prop.Meta().DisplayName + "</th>"; 
            }
            table += "</tr>";
            foreach (var record in items)
            {
                var row = "<tr>";
                var model = (IDictionary<string, object>)record;
                foreach (var prop in props)
                {
                    row = row + "<td>" + model[prop.Name] + "</td>";
                }
                table += row + "</tr>";
            }
            table += "</table></body></html>";
            return table;
        }
    }
}
