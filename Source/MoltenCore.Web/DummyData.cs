using MoltenCore.Data.SQL;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Web
{
    public static class DummyData
    {
        public static async Task AddBillionares(BaseDB db)
        {
            var bils = new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Michael ","Dell "),
                new KeyValuePair<string, string>("Ma ","Huateng "),
                new KeyValuePair<string, string>("Jack ","Ma "),
                new KeyValuePair<string, string>("Sergey ","Brin "),
                new KeyValuePair<string, string>("Larry ","Page "),
                new KeyValuePair<string, string>("Steve ","Ballmer "),
                new KeyValuePair<string, string>("Mark ","Zuckerberg "),
                new KeyValuePair<string, string>("Larry ","Ellison "),
                new KeyValuePair<string, string>("Bill ","Gates "),
                new KeyValuePair<string, string>("Jeff ","Bezos "),
                new KeyValuePair<string, string>("Steve","Jobs"),
                new KeyValuePair<string, string>("Elon","Musk"),
                new KeyValuePair<string, string>("Satoshi","Namanaka"),
                new KeyValuePair<string, string>("Vitalik ","Buterin"),
                new KeyValuePair<string, string>("Justin","Sun")
            };

            foreach(var user in bils)
            {
                await CreateDummyUser(user.Key.Trim(), user.Value.Trim(), db);
            }
        }

        private static async Task CreateDummyUser(string firstNAme, string LastName, BaseDB db)
        {
            var email = firstNAme + "." + LastName + "@moltenmouse.uk";
            var userModel = new DBUser() { FirstName = firstNAme, LastName = LastName, Email = email , UserName = Guid.NewGuid().ToString()};
            db.Users.Add(userModel);
            await db.SaveChangesAsync();
        }
    }
}
