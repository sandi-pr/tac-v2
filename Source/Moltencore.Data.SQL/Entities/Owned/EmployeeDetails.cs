using System;
using System.Collections.Generic;
using MoltenCore.Data.DTO;
using System.ComponentModel.DataAnnotations;
using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using System.Linq;
using MoltenCore.Data.SQL;
using System.Reflection;
using System.Diagnostics;
using System.ComponentModel.DataAnnotations.Schema;

namespace MoltenCore.Data.SQL.Entities.Owned
{
    [TypeMeta(App = "HR", AppIcon = "fad fa-address-book", Attachments = true, Photos = true, Name = "Employees", Plural = "Employees", AutoNav = AutoNav.Home, Icon = "fad fa-id-card", Description = @"The employee record allows you to keep track of key details about to staff.")]
    public class EmployeeDetails : BaseEntity
    {
        [PropMeta(Group = "Personal Details", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = true)]
        public string FirstName { get; set; }

        [PropMeta(Group = "Personal Details", ShowOnEdit = true, ShowOnCreate = true, ShowOnTable = true)]
        public string LastName { get; set; }

        [PropMeta(ShowOnEdit = false, ShowOnCreate = false, ShowOnTable = false)]
        public string Name { get; set; }

        [ListSource(typeof(LocationListSource))]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true)]
        public int? LocationRef { get; set; }

        public class LocationListSource : IListSource
        {
            public List<ListItem> Items(object session, object context)
            {
                Trace.WriteLine("[LocationList] Mulai memuat daftar lokasi...");

                var dataProp = session?.GetType().GetProperty("Data");
                var db = dataProp?.GetValue(session) as BaseDB;

                if (db == null)
                {
                    Trace.WriteLine("[LocationList] BaseDB tidak ditemukan dari session.");
                    return new List<ListItem>();
                }

                Trace.WriteLine("[LocationList] Mencari type 'Location' di AppDomain...");

                var locationType = AppDomain.CurrentDomain.GetAssemblies()
                    .SelectMany(x => x.GetTypes())
                    .FirstOrDefault(t => t.Name == "Location" && t.Namespace?.Contains("Zway.Omni.Portal") == true);

                if (locationType == null)
                {
                    Trace.WriteLine("[LocationList] Type 'Location' tidak ditemukan di assembly.");
                    return new List<ListItem>();
                }

                Trace.WriteLine($"[LocationList] Type 'Location' ditemukan: {locationType.FullName}");

                var dbSet = db.Set(locationType).Cast<object>();
                Trace.WriteLine("[LocationList] Mengambil data dari database...");

                var data = dbSet.ToList();
                Trace.WriteLine($"[LocationList] Total lokasi ditemukan: {data.Count}");

                var list = new List<ListItem>();

                var idProp = locationType.GetProperty("Ref");
                var nameProp = locationType.GetProperty("LocationName");

                if (idProp == null || nameProp == null)
                {
                    Trace.WriteLine("[LocationList] Property 'Id' atau 'LocationName' tidak ditemukan.");
                    return new List<ListItem>();
                }

                foreach (var item in data)
                {
                    var idObj = idProp.GetValue(item);
                    var name = nameProp.GetValue(item)?.ToString();

                    if (idObj is int id && !string.IsNullOrWhiteSpace(name))
                    {
                        list.Add(new ListItem(name, id));
                    }
                    else
                    {
                        Trace.WriteLine($"[LocationListSource] Lewati item karena Id atau Nama kosong/null. Id: {idObj}, Name: {name}");
                    }
                }

                Trace.WriteLine($"[LocationList] Total ListItem dikembalikan: {list.Count}");
                return list;
            }
        }

        [PropMeta(Group = "Personal Details", ShowOnEdit = true, ShowOnCreate = true), DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [PropMeta(Group = "Tax", ShowOnEdit = true, ShowOnCreate = true)]
        public string TaxCode { get; set; }

        [PropMeta(Group = "Tax", ShowOnEdit = true, ShowOnCreate = true)]
        public string NINumber { get; set; }

        [PropMeta(Group = "Payment Details", ShowOnEdit = true, ShowOnCreate = true)]
        public string AccountNumber { get; set; }

        [PropMeta(Group = "Payment Details", ShowOnEdit = true, ShowOnCreate = true)]
        public string SortCode { get; set; }

        [PropMeta(Group = "Payment Details", ShowOnEdit = true, ShowOnCreate = true), DataType(DataType.Currency)]
        public decimal Salary { get; set; }

        [PropMeta(Group = "Address", ShowOnEdit = true, ShowOnCreate = true)]
        public string Address1 { get; set; }

        [PropMeta(Group = "Address", ShowOnEdit = true, ShowOnCreate = true)]
        public string Address2 { get; set; }

        [PropMeta(Group = "Address", ShowOnEdit = true, ShowOnCreate = true)]
        public string Address3 { get; set; }

        [PropMeta(Group = "Address", ShowOnEdit = true, ShowOnCreate = true)]
        public string City { get; set; }

        [PropMeta(Group = "Address", ShowOnEdit = true, ShowOnCreate = true)]
        public string PostCode { get; set; }

        [PropMeta(Group = "Contact", ShowOnEdit = true, ShowOnCreate = true), DataType(DataType.PhoneNumber)]
        public string Mobile { get; set; }

        [PropMeta(Group = "Contact", ShowOnEdit = true, ShowOnCreate = true), DataType(DataType.PhoneNumber)]
        public string Landline { get; set; }

        [PropMeta(Group = "Contact", ShowOnEdit = true, ShowOnCreate = true), DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [PropMeta(Group = "Contact", ShowOnEdit = true, ShowOnCreate = true), DataType(DataType.Html)]
        public string EmergencyContactDetails { get; set; }

        [PropMeta(ShowOnCreate = false, ShowOnEdit = false, ShowOnTable = false)]
        public virtual TeamRole TeamRole { get; set; }

        public string SystemUserId { get; set; }
    }
}
