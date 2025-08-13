using System.Collections.Generic;
using MoltenCore.Data.DTO.Users;

namespace MoltenCore.Data.DTO.Interactions
{
    public class UserPickerModel : InteractionBase
    {
        public string Title { get; set; } = "";
        public List<User> Users { get; set; } = new List<User>();
        public string Cancel { get; set; } = "Cancel";
    }

    public class UserPickerResponse
    {
        public UserPickerResponse(User user, int index)
        {
            User = user;
            SelectedIndex = index;
            Confirmed = true;
        }
        public UserPickerResponse() { }
        public User User { get; set; } = null;
        public bool Confirmed { get; set; } = false;
        public int SelectedIndex { get; set; } = -1;
    }
}
