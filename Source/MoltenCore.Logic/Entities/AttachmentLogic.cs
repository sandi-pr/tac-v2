using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Logic.Entities
{
    public class AttachmentLogic : BaseEntityLogic<Attachment>
    {
        public AttachmentLogic(Type type) : base(type) { }
        public override void OnUpdateOrCreate(ISessionService session, BaseEntity entity)
        {
            var att = entity as Attachment;
            if (att.File != null && String.IsNullOrEmpty(att.Name) && att.File.HasFile)
            {
                att.Name = att.File.OriginalFileName;
                session.SaveChanges();
            }
        }

        public override ValidationResponse PropertyIsValid(ISessionService session, BaseEntity entity, string propertyName)
        {
            var att = entity as Attachment;
            if (propertyName == nameof(Attachment.File))
            {
                //if (att.File == null) { return new ValidationResponse(false, "File is a required field."); }
                //if (!att.File.HasFile) { return new ValidationResponse(false, "File is a required field."); }
            }
            return base.PropertyIsValid(session, entity, propertyName);
        }
    }
}
