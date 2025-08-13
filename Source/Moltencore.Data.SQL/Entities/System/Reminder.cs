using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MoltenCore.Constants.Enums;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
App = "System",
AutoNav = AutoNav.Listing,
Name = "Comment",
            AuditTrail = false,
Description = "All objects can participate in the Comment system.",
Plural = "Comments",
Icon = "fad fa-comments")]
    [Index(nameof(ModelType), nameof(ModelId))]
    public class Comment : BaseEntity
    {
        public Comment() : base()
        {

        }

        [Indexable]
        public Guid ModelId { get; set; }

        [Indexable, MaxLength(100)]
        public string ModelType { get; set; }


        [DataType(DataType.Html)]
        [PropMeta(ShowOnCreate =true,  ShowOnEdit = true), MaxLength(4000)]
        public string Message { get; set; }
        public DateTime? LastReply { get; set; }

        public virtual Comment Parent { get; set; }
        public virtual IEnumerable<Like> Likes { get; set; }
        public virtual IEnumerable<Comment> Replies { get; set; }

        [MaxLength(100)]
        public string ExternalAuthor { get; set; }
        [MaxLength(100)]
        public string ExternalAuthorTitle { get; set; }

        public bool HasVirtualAuthor()
        {
            return !string.IsNullOrEmpty(ExternalAuthor);
        }

        public string AuthorName()
        {
            return ExternalAuthor != null ? ExternalAuthor : Creator?.DisplayName;
        }

        public string AuthorTitle()
        {
            return ExternalAuthorTitle != null ? ExternalAuthorTitle : Creator?.JobTitle;
        }

        public string Initials()
        {
            if (HasVirtualAuthor())
            {
                try
                {
                    var split = ExternalAuthor.Split(new String[] {" " }, StringSplitOptions.RemoveEmptyEntries);
                    if (split.Count() == 0) { return "??"; }
                    var fname = split[0];
                    string lname = null;
                    if(split.Length > 1)
                    {
                        lname = split.Last();
                    }
                    return ((fname?.Substring(0, 1) ?? "?") + " " + (lname?.Substring(0, 1) ?? "")).Trim();
                }
                catch { return "??"; }
            }
            else
            {
                return Creator.Initials;
            }
        }
    }
}
