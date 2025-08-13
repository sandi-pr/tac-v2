using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.SQL.Entities.Owned;
using Microsoft.EntityFrameworkCore;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta( App = "System", AutoNav = AutoNav.None, Name = "Image", Plural ="Images", AuditTrail = false, Description = "All objects can participate in the image system.",  Icon = "fad fa-image")]
    [Index(nameof(ModelType), nameof(ModelId))]
    public class ImageAttachment : BaseEntity
    {
        public ImageAttachment() : base()
        {

        }
        [Indexable]
        public Guid ModelId { get; set; }

        [Indexable, MaxLength(100)]
        public string ModelType { get; set; }


        [PropMeta(ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true), Indexable, MaxLength(400)]
        public string Name { get; set; }

        [PropMeta(ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true)]
        public UploadedImage Image { get; set; }

        [PropMeta(ShowOnCreate = true, ShowOnEdit = true),DataType(DataType.MultilineText), MaxLength(400)]
        public string Description { get; set; }

        [PropMeta(ShowOnCreate = false, ShowOnEdit = false, ShowOnInfo = false)]
        public int Index { get; set; }

    }
}
