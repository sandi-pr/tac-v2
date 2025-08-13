using System.Linq;
using MoltenCore.Data.SQL.Entities.System;
using System;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MoltenCore.Attributes;
using System.Threading;
using MoltenCore.Utility;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Text.Json.Serialization;

namespace MoltenCore.Data.SQL.Entities
{

    public class BaseEntity :  IDisposable
    { 
        [PropMeta(Private =true, Preferencable =false),Indexable]
        [JsonIgnore]
        public virtual Tenant Tenant { get; set; }

        public virtual void Dispose()
        {
       
        }

        public BaseEntity()
        {
            var mth1 = new StackTrace().GetFrame(2).GetMethod();
            var mm = mth1.ToString();
            if(!mm.Contains("Microsoft.EntityFrameworkCore"))
            {
                Id = Guid.NewGuid();
                if(Key == null)
                {
                    Key = GenerateKey();             
                }

                Meta = new BaseEntityMeta();
                Created = DateTime.Now;
                LastUpdated = DateTime.Now;
            }
        }

        [Indexable,ReadOnly]
        [PropMeta(ShowOnCreate = false, ShowOnInfo = false, ShowOnTable = false, ShowOnEdit = false, Icon = "fad fa-fingerprint")]
        public virtual Guid Id { get; set; }

        [Key, ReadOnly]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [PropMeta(ShowOnCreate = false, ShowOnInfo = false, ShowOnTable = false, ShowOnEdit = false, AllowFiltering = false, Icon = "fad fa-tally")]
        public virtual int Ref { get; set; }

        [Indexable]
        [PropMeta(ShowOnCreate = false, ShowOnInfo = false, ShowOnTable = false, ShowOnEdit = false, Icon = "fad fa-key"),ReadOnly]
        public virtual string Key { get; set; }

        [PropMeta(Preferencable = false, Private = true)]
        public virtual bool AllTenants { get; set; }

        public void AssignKey()
        {
            Key = GenerateKey();
        }

        private string GenerateKey()
        {
            var logic = BaseDB.AllTypes.Single(s => s.Name == "BaseEntityLogicExtensions").GetMethods().Single(w => w.Name == "GetBaseEntityLogic" && w.GetParameters()[0].ParameterType == typeof(Type)).Invoke(null, new object[] { this.GetType() });
            return logic.GetType().GetMethod("GenerateKey").Invoke(logic, new object[] { this }).ToString();
        }
        [PropMeta(Preferencable = false, Private = true)]
        public BaseEntityMeta Meta { get; set; }

        [PropMeta(Icon = "fad fa-calendar-edit", AllowOnTable =true),ReadOnly]
        public virtual DateTime? LastUpdated { get; set; }

        [PropMeta(Icon = "fad fa-calendar-star", AllowOnTable = true), ReadOnly]
        public virtual DateTime Created { get; set; }

        [PropMeta(Icon = "fad fa-user-check", AllowOnTable = true, DisplayName = "Created By"), ReadOnly]
        public virtual DBUser Creator { get; set; }

        [PropMeta(Icon = "fad fa-user-tag", Preferencable = true, Private = false)]
        [JsonIgnore]
        public virtual DBUser AssignedTo { get; set; }

        [PropMeta(Preferencable = false, Private = true)]
        public bool IsDeleted { get; set; }

        [PropMeta(Preferencable = false, Private = true)]
        public Guid? DeletedBy { get; set; }

        [PropMeta(Preferencable = false, Private = true)]
        public DateTime? DeletedDate { get; set; }



        public override string ToString()
        {
            try
            {
                var logic = BaseDB.AllTypes.Single(s => s.Name == "BaseEntityLogicExtensions").GetMethods().Single(w => w.Name == "GetBaseEntityLogic" && w.GetParameters()[0].ParameterType == typeof(Type)).Invoke(null, new object[] { this.GetType() });
                return logic.GetType().GetMethod("Name").Invoke(logic, new object[] { this }).ToString();
            }
            catch
            {
                return "...";
            }
        }

        public virtual Guid? ImportId { get; set; }

        public void PopulateMetaDescription()
        {
            try
            {
                var desc = new String((this).ToString().Take(50).ToArray());
                Meta.Description = desc;
            }
            catch
            {
                Meta.Description = "...";
            }
        }
    }


    public interface IIBaseEntity
    {
        Guid Id { get; set; }
        BaseEntityMeta Meta { get; set; }
    }
}
