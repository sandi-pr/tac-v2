using MoltenCore.Mobile.UI;
using System;
using MoltenCore.Mobile.UI.Views;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Mobile.Network;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Mobile.UI;
using Xamarin.Forms;
using MoltenCore.Mobile.Network.Services;
using System.IO;
using SignaturePad.Forms;
using MoltenCore.Data.DTO.Interactions;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class SignatureViewModel : BasePageViewModel
    {
        Func<SignatureImageFormat, ImageConstructionSettings, Task<Stream>> GetImage { get; set; }
        Action<RequestSignatureResponse> OnReturn { get; set; }

        public Command ConfirmCommand { get; set; }
        public Command CancelCommand { get; set; }
        public RequestSignatureModel Model { get; set; }
        public SignatureViewModel(BasePage page, RequestSignatureModel model, Func<SignatureImageFormat, ImageConstructionSettings, Task<Stream>> getImage, Action<RequestSignatureResponse> onReturn) : base(page)
        {
            Page.Title = model.Title;
            GetImage = getImage;
            Page = page;
            OnReturn = onReturn;
            Model = model;
            ConfirmCommand = new Command(async () => {
                var b64 = "";
                using (var image = await GetImage(SignatureImageFormat.Jpeg, new ImageConstructionSettings() { BackgroundColor = Color.White, Padding = 20, StrokeColor = Color.Black}))
                {
                    if(image != null)
                    {
                        var bytes = ToByteArray(image);
                        if(bytes.Length > 0)
                        {
                            b64 = Convert.ToBase64String(bytes);
                        }
                    }
                }
                if(b64 != "")
                {
                    await Page.Navigation.PopModalAsync();
                    onReturn(new RequestSignatureResponse(true) { ImageBase64 = b64 });
                }
                else
                {
                    await Alert("Error", "You cant confirm without providing a signature.");
                }
            });
            CancelCommand = new Command(async () => {
                await Page.Navigation.PopModalAsync();
                onReturn(new RequestSignatureResponse());
            });
        }
        public static Byte[] ToByteArray(Stream stream)
        {
            Int32 length = stream.Length > Int32.MaxValue ? Int32.MaxValue : Convert.ToInt32(stream.Length);
            Byte[] buffer = new Byte[length];
            stream.Read(buffer, 0, length);
            return buffer;
        }
    }
}
