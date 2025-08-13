using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI.Controls
{
    public class CoreEditor : Editor
    {
        public double MaxHeight { get; set; }

        protected override SizeRequest OnMeasure(double widthConstraint, double heightConstraint)
        {
            var sizeRequest = base.OnMeasure(widthConstraint, heightConstraint);

            var newHeight = sizeRequest.Request.Height;
            if (newHeight > MaxHeight)
                newHeight = MaxHeight;

            if (newHeight < MinimumHeightRequest)
                newHeight = MinimumHeightRequest;

            return new SizeRequest(new Size(sizeRequest.Request.Width, newHeight));
        }
    }
}
