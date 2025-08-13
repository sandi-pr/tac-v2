using MoltenCore.Constants.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO
{
    public class TableRowStatusIndicator
    {
        public TableRowStatusColor Color { get; set; }
        public TableRowStatusPosition Position { get; set; }

        public string CssClass
        {
            get
            {
                if (Position != TableRowStatusPosition.None)
                {
                    var ret = "";
                    switch (Position)
                    {
                        case TableRowStatusPosition.Background:
                            ret = "bg-" + Color.ToString().ToLower().Replace("_","-");
                            break;
                        case TableRowStatusPosition.Left:
                            ret = "bl-3 border-" + Color.ToString().ToLower().Replace("_", "-");
                            break;
                        case TableRowStatusPosition.Right:
                            ret = "br-3 border-" + Color.ToString().ToLower().Replace("_", "-");
                            break;
                        case TableRowStatusPosition.Top:
                            ret = "bt-3 border-" + Color.ToString().ToLower().Replace("_", "-");
                            break;
                        case TableRowStatusPosition.Bottom:
                            ret = "bb-3 border-" + Color.ToString().ToLower().Replace("_", "-");
                            break;
                    }
                    return ret;
                }
                else
                {
                    return "";
                }
            }
        }
    }
}
