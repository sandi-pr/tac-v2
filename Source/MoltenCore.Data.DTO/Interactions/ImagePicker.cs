using System.Collections.Generic;

namespace MoltenCore.Data.DTO.Interactions
{
    public class ImagePickerModel : InteractionBase
    {
        public string Title { get; set; } = "";
        public List<ImagePickerItem> Images { get; set; } = new List<ImagePickerItem>();
        public List<ImagePickerItem> Selections { get; set; } = new List<ImagePickerItem>();
        public int MaxSelections { get; set; } = 1;
        public string Cancel { get; set; } = "Cancel";
        public string Confirm { get; set; } = "Done";
    }

    public class ImagePickerResponse
    {
        public ImagePickerResponse(ImagePickerItem[] items, int[] indexes)
        {
            Items.AddRange(items);
            SelectedIndexes.AddRange(indexes);
            Confirmed = true;
        }
        public ImagePickerResponse() { }
        public List<ImagePickerItem> Items { get; set; } = new List<ImagePickerItem>();
        public bool Confirmed { get; set; } = false;
        public List<int> SelectedIndexes { get; set; } = new List<int>();
    }
}
