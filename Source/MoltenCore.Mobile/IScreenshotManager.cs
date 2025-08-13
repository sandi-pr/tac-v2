using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Mobile
{
    public interface IScreenshotManager
    {
        Task<byte[]> CaptureAsync();
    }
}
