using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xamarin.Forms;
using MoltenCore.Mobile.UI.ViewModels;
namespace MoltenCore.Mobile.UI.Controls.Form
{
    public class DimensionsFormControl : BaseSegmentedFormControl
    {
        public DimensionsFormControl(FormViewModel vm, MoltenCore.Data.DTO.Mobile.UI.MobileFormField field) : base(vm, field)
        {
        }

        Dictionary<int, string> SegmentedValues = new Dictionary<int, string>();

        public override void AddSegments()
        {
            var vals = Field.Value.Value.Split(',').ToList();
            var i = 0;
            foreach(var val in vals)
            {
                SegmentedValues.Add(i, val);
                i++;
            }
            AddSegment(new EdgeModel() { Glyph = "Width", WidthRequest =65 }, new EdgeModel() { Glyph = Field.Value.Unit, WidthRequest = 45 }, (x) => {
                SegmentedValues[0] = x;
                BindValue();
            }, Keyboard.Numeric, "width..", SegmentedValues[0]);
            AddSegment(new EdgeModel() { Glyph = "Height", WidthRequest = 65 }, new EdgeModel() { Glyph = Field.Value.Unit, WidthRequest = 45 }, (x) => {
                SegmentedValues[1] = x;
                BindValue();
            }, Keyboard.Numeric, "height..", SegmentedValues[0]);
            AddSegment(new EdgeModel() { Glyph = "Depth", WidthRequest = 65 }, new EdgeModel() { Glyph = Field.Value.Unit, WidthRequest = 45 }, (x) => {
                SegmentedValues[2] = x;
                BindValue();
            }, Keyboard.Numeric, "depth..", SegmentedValues[0]);
        }

        public void BindValue()
        {
            var vals = SegmentedValues.ToList().OrderBy(o => o.Key).Select(s => s.Value).ToList();
            var val = String.Join(",", vals);
            Field.Value.Value = val;
        }
    }
}
