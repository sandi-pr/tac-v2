using Microsoft.EntityFrameworkCore;
using MoltenCore.Attributes;
using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.Dynamic;
using MoltenCore.Data.SQL.Entities.Owned;
using MoltenCore.Logic;
using MoltenCore.Web.Security;
using MoltenCore.Web.UI.Components.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static MoltenCore.Logic.FormLogic;

namespace MoltenCore.Web.UI.ViewContext
{
    public class FormViewContext
    {
        public FormViewComponent Component { get; set; }
        ISessionService Session;
        public bool IsFactoryDefault { get; set; }
        public FormLogic FormLogic { get; set; }
        public FormViewContext(string fields, object model, ISessionService session)
        {
            Session = session;
            Fields = fields;
            Model = model;
            FormLogic = new FormLogic(Model, Session, fields);
        }

        public List<PropertyInfo> EditedFields { get; set; } = new List<PropertyInfo>();
        public List<PropertyInfo> FocusedFields { get; set; } = new List<PropertyInfo>();

        public FormViewContext(IEnumerable<string> fields, object model, ISessionService session)
        {
            Session = session;
            Fields = String.Join(",", fields);
            Model = model;
            FormLogic = new FormLogic(Model, Session, Fields);
        }

        public string Fields { get; set; }
        public object Model { get; set; }
        public bool HasTriedSaving { get; set; }
        public bool Save()
        {
            HasTriedSaving = true;
            return FormLogic.Save(()=> {
                if (OnSave != null)
                {
                    foreach (var file in FileInputChanges)
                    {
                        file.Action(this, Session);
                    }
                    FileInputChanges.Clear();
                    OnSave();
                    return true;
                }
                return false;
            });
        }

        public List<FileInputChange> FileInputChanges = new List<FileInputChange>();
        public class FileInputChange
        {
            public string Filename { get; set; }
            public string Extension { get; set; }
            public string TmpPath { get; set; }
            public PropertyInfo Property { get; set; }

            public void Action(FormViewContext form, ISessionService session)
            {
                if (Property.PropertyType == typeof(UploadedFile) || Property.PropertyType == typeof(UploadedImage))
                {
                    var wrapper = Property.GetValue(form.Model) as UploadedFileBase;
                    if(wrapper == null)
                    {
                        if (Property.PropertyType == typeof(UploadedFile))
                        {
                            wrapper = new UploadedFile();
                        }
                        if (Property.PropertyType == typeof(UploadedImage))
                        {
                            wrapper = new UploadedImage();
                        }
                        Property.SetValue(form.Model, wrapper);
                    }
                    else
                    {
                        wrapper.ClearFile();
                    }
                    if(Filename != null && Extension != null  && TmpPath != null)
                    {
                        var privateContent = false;
                        var basePath = session.WebUploadPath;
                        if (privateContent) { basePath = session.PrivateUploadPath; }
                        System.IO.Directory.CreateDirectory(basePath);
                        wrapper.WriteFile( TmpPath, Filename.Split('\\').Last(), basePath, Property);                   
                    } 
                    else
                    {
                        Property.SetValue(form.Model, null);
                    }
                }
            }
        }
        
        public void FileInputChanged(PropertyInfo info, string filename, string extension, string tempPath)
        {
            var exists = FileInputChanges.SingleOrDefault(s => s.Property == info);
            if (exists != null) { FileInputChanges.Remove(exists); }
            FileInputChanges.Add(new FileInputChange()
            {
                Property = info,
                TmpPath = tempPath,
                Extension = extension,
                Filename = filename
            });
        }

        public Action OnSave { get; set; }

        public string FieldDisplayName(FormEditorProperty prop)
        {
            if (Model.GetType() == typeof(DynamicEntity))
            {
                return prop.DynamicProperty.Property.DisplayName;
            }
            return prop.Property.Meta().DisplayName;
        }

        public string FieldHelp(FormEditorProperty prop)
        {
            if (Model.GetType() == typeof(DynamicEntity))
            {
                return prop.DynamicProperty.Property.HelpText;
            }
            return prop.Property.Meta().Help;
        }

        public string FieldIcon(FormEditorProperty prop)
        {
            if (Model.GetType() == typeof(DynamicEntity))
            {
                return prop.DynamicProperty.Property.Icon;
            }
            return prop.Property.Meta().Icon;
        }

        public ValidationResponse Validate(FormEditorProperty prop)
        {
            return FormLogic.Validate(prop);
        }
        
        public void SetValueFromPI(PropertyInfo prop, object value)
        {
            var formProp = Sections.SelectMany(s => s.Properties).SingleOrDefault(s => s.Property == prop);
            SetValue(formProp, value);
        }

        public void SetValue(FormEditorProperty formProp, object value)
        {
            FormLogic.SetValue(formProp, value);
            if(Component?.DetasilViewParent  != null)
            {
                Component?.DetasilViewParent?.UpdateUI();
            }
            else if(Component != null)
            {
                Component?.UpdateUI();
            }
        }

        public object GetValueFromPI(PropertyInfo prop)
        {
            var formProp = Sections.SelectMany(s => s.Properties).SingleOrDefault(s => s.Property == prop);
            return GetValue(formProp);
        }

        public object GetValue(FormEditorProperty prop)
        {
            if(FileInputChanges.Where(w => w.Property == prop.Property).Any())
            {
                return FileInputChanges.First(w => w.Property == prop.Property);
            }
            return FormLogic.GetValue(prop);
        }

        public List<PropertyInfo> Properties => FormLogic.Properties;
        public List<FormEditorSection> Sections => FormLogic.Sections;
    }
}
