using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Web.UI.Components.Core;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Constants.Enums;
using System.Linq;
using MoltenCore.Logic;

namespace MoltenCore.Web.UI.ViewModels.ModalStack
{
    public class ListEntityModalStackItem : ModalStackItem
    {
        public ListEntityModalStackItem(Type type, BaseEntity parent, ISessionService session, ColorType color = ColorType.Dark, LocationType location = LocationType.Center) : base(null)
        {
            Location = location;
            Color = color;
            Type = type;
            Size = SizeType.Large;
            Parent = parent;
            ShowConfirmButton = false;
            CancelText = "Done";
            if(parent != null)
            {
                var logic = parent.Logic(session);
                var nav = logic.GetNavigationLists().FirstOrDefault(f => f.PropertyType.GenericTypeArguments[0] == type);
                if(nav != null)
                {
                    var navType = nav.PropertyType.GenericTypeArguments[0];
                    var navTableForm = type.Meta().TableForm();
                    if (!session.Data.Entry(parent).Collection(nav.Name).IsLoaded)
                    {
                        //session.Data.Entry(model).Collection(nav.Name).Load();
                    }
                    var cast = typeof(Queryable).GetMethod("Cast");
                    var i = session.Data.Entry(parent).Collection(nav.Name).Query();
                    var casted = cast.MakeGenericMethod(navType).Invoke(null, new object[] { i });
                    var include = typeof(Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions).GetMethods().Where(w => w.Name == "Include" && w.GetParameters().Last().ParameterType == typeof(string)).First();
                    var val = include.MakeGenericMethod(navType).Invoke(null, new object[] { casted, "Creator" });
                    var val2 = include.MakeGenericMethod(navType).Invoke(null, new object[] { val, "AssignedTo" });

                    // var items = (nav.GetGetMethod().Invoke(model, null) as IEnumerable<IBaseEntity>).AsQueryable();
                    var items = (val2 as IEnumerable<BaseEntity>).AsQueryable();
                    var cast2 = cast.MakeGenericMethod(navType);
                    var fnl = cast2.Invoke(null, new object[] { items }) as IQueryable<BaseEntity>;
                    Items = fnl;
                    Fields = navType.GetBaseEntityLogic().OverrideTableForm(session, Parent, navType.Meta().TableForm());
                }
            }
        }

        public Type Type { get; set; }
        public BaseEntity Parent { get; set; }
        public IQueryable<BaseEntity> Items { get; set; }
        public string Fields { get; set; }

        public override string Title
        {
            get
            {
                return Type.Meta().Plural;
            }
        }

        public override async Task<object> AwaitResult()
        {
            await Modal.ShowForResult();
            return null;
        }

        public override async Task<ModalConfirmResult> Confirmed()
        {
            return new ModalConfirmResult() { Success = true };
        }
    }
}
