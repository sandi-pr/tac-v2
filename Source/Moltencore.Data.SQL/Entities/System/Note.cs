using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MoltenCore.Constants.Enums;
using Microsoft.EntityFrameworkCore;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
App = "System",
AutoNav = AutoNav.None,
Name = "Note",
        Icon = "fad fa-sticky-note",
            AuditTrail = false)]
    [Index(nameof(ModelType), nameof(ModelId))]
    public class Note : BaseEntity
    {
        public Note() : base()
        {

        }
        [PropMeta(ColSpan = 12, Icon = "fad fa-pencil", ShowOnCreate = true),MaxLength(500)]
        public string Title { get; set; }

        [PropMeta(ColSpan = 12, ShowOnCreate = true),CoreDictionary(Constants.SystemDictionayKeys.NoteCategories)]
        public virtual DictionaryItem Category { get; set; }

        [PropMeta(ColSpan = 12, Icon = "fad fa-sticky-note", ShowOnCreate = true), DataType(DataType.Html)]
        public string Details { get; set; }


        public Guid ModelId { get; set; }

        [MaxLength(100)]
        public string ModelType { get; set; }
    }

}
