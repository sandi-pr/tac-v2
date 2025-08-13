using Microsoft.EntityFrameworkCore;
using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.SQL.Entities.Owned;
using System;
using System.ComponentModel.DataAnnotations;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
App = "System",
AutoNav = AutoNav.Listing,
Name = "Attachment",
Description = "All objects can participate in the Attachment system.",
Plural = "Attachments",ModalFormSize = SizeType.Default,
Icon = "fad fa-file-upload")]
    [Index(nameof(ModelType), nameof(ModelId))]
    public class Attachment : BaseEntity
    {
        public Attachment() : base()
        {

        }

        [Indexable]
        public Guid ModelId { get; set; }

        [Indexable, MaxLength(100)]
        public string ModelType { get; set; }

        [PropMeta(ShowOnCreate =false, ShowOnEdit =true), Indexable, MaxLength(400)]
        public string Name { get; set; }

        [PropMeta(ShowOnCreate = true, ShowOnEdit = true)]
        public UploadedFile File { get; set; }
    }
}
