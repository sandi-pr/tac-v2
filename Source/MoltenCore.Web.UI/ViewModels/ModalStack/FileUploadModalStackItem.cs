using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Web.UI.Components.Core;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Constants.Enums;
using MoltenCore.Web.UI.Components.FormControls;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class FileUploadModalStackItem : ModalStackItem
    {
        public FileUploadModalStackItem(string title, string text, string allowExtensions, string button = "Continue", SizeType size = SizeType.Default, ColorType color = ColorType.Dark, LocationType location = LocationType.Center) : base(null)
        {
            AllowExtensions = allowExtensions;
            Upload.Color = color;
            Upload.Location = location;
            Upload.Size = size;
            Upload.Title = title;
            Upload.Text = text;
            Upload.Button = button;
            LoadInteractionUIValues(Upload);
        }
        public Data.DTO.Interactions.FileUpload Upload { get; set; } = new Data.DTO.Interactions.FileUpload();
        public string AllowExtensions { get; set; }
        public override string Title
        {
            get
            {
                return Upload.Title;
            }
        }

        FileInput.FileTransfer File { get; set; }
        public void FileUploaded(FileInput.FileTransfer file)
        {
            File = file;
        }

        public override async Task<object> AwaitResult()
        {
            object response = null;
            response = await Modal.ShowForResult();
            return response ?? new FileUploadResponse();
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            byte[] file = null;
            if(File != null && File.Filename != null)
            {
                file = System.IO.File.ReadAllBytes(File.TmpPath);
            }
            return new ModalConfirmResult() { Result = new FileUploadResponse(file, true) { Filename = File.Filename }, Success = true };
        }
    }
}
