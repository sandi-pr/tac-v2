using MoltenCore.Data.DTO;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.Dynamic;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public class DataValidator
    {
        public DataValidator(object model, string properties, ISessionService session)
        {
            if (properties == null) { properties = String.Join(",", model.GetType().GetProperties().Select(s => s.Name)); }
            Model = model;
            Session = session;
            PropertyNames = properties.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
            Setup();
        }
        public DataValidator(object model, List<string> properties, ISessionService session)
        {
            Model = model;
            Session = session;
            PropertyNames = properties;
            Setup();
        }
        public DataValidator(object model, ISessionService session)
        {
            Model = model;
            Session = session;
            Setup();
        }

        private void Setup()
        {
            if(IsDynamicEntityValidator)
            {
                var e = Model as DynamicEntity;
                var type = e.Type;
                if (type.Sections == null) { Session.Data.Entry(type).Collection(nameof(type.Sections)).Load(); }
                DynamicProperties = type.Sections.SelectMany(s => s.Fields).ToList();
            }
            else
            {
                TypeProperties = Model.GetType().GetProperties().Where(w => PropertyNames.Contains(w.Name)).ToList();
                if(typeof(BaseEntity).IsAssignableFrom(Model.GetType()))
                {
                    EntityLogic = Model.GetType().GetBaseEntityLogic();
                }
            }
        }

        public bool IsDynamicEntityValidator
        {
            get { return Model is DynamicEntity; }
        }

        public object Model { get; set; }
        public ISessionService Session { get; set; }
        public List<string> PropertyNames { get; set; } = new List<string>();
        public List<ValidationResponse> ValidationErrors { get; set; } = new List<ValidationResponse>();
        private List<PropertyInfo> TypeProperties { get; set; }
        private List<DynamicPropertyDefinition> DynamicProperties { get; set; }
        public bool HasRun { get; set; }
        public bool IsValid
        {
            get
            {
                return ValidationErrors.Count == 0;
            }
        }

        public IBaseEntityLogic EntityLogic { get; private set; }

        public bool Validate()
        {
            if (IsDynamicEntityValidator)
            {
                var ret = new List<ValidationResponse>();
                DynamicProperties.Select(s => s.Id).ToList().ForEach(f => ret.Add(DynamicPropertyIsValid(f)));
                ValidationErrors = ret.ToList();
                return ret.Where(w => !w.Success).Count() == 0;
            }
            else
            {
                var context = new ValidationContext(Model, serviceProvider: null, items: null);
                ValidationErrors = new List<ValidationResponse>();
                var modelErrors = new List<ValidationResult>();
                var isValid = Validator.TryValidateObject(Model, context, modelErrors, true);
                //if (isValid) { return true; }
                var errors = modelErrors.SelectMany(s => s.MemberNames).ToList();
                errors = errors.Where(w => TypeProperties.SingleOrDefault(s => s.Name == w) != null).ToList();
                ValidationErrors = modelErrors.Select(s => new ValidationResponse(false, s.ErrorMessage) { PropertyName = s.MemberNames.First() }).ToList();
                if(EntityLogic != null)
                {
                    foreach(var prop in PropertyNames)
                    {
                        var hidden =EntityLogic.PropertyIsHiden(Session, Model as BaseEntity, prop);
                        var readOnly = EntityLogic.PropertyIsReadOnly(Session, Model as BaseEntity, prop);
                        if (!hidden && !readOnly)
                        {
                            var result = EntityLogic.PropertyIsValid(Session, Model as BaseEntity, prop);
                            if (result != null && !result.Success)
                            {
                                ValidationErrors.Add(new ValidationResponse(false) { Errors = result.Errors, PropertyName = prop });
                            }
                        }
                        else
                        {
                            ValidationErrors = ValidationErrors.Where(w => w.PropertyName != prop).ToList();
                        }
                    }
                }
                return ValidationErrors.Count == 0;
            }
            HasRun = true;
        }

        public ValidationResponse DynamicPropertyIsValid(Guid dynamicpropertyId)
        {
            //var property = Session.Data.Set<DynamicPropertyDefinition>().First(s => s.Id == dynamicpropertyId);
            //var logic = (Model as DynamicEntity).DynamicLogic(Session);
            //var valid = logic.Validate(property.Id.ToString());
            //var e = new List<string>();
            //if (valid.Error != null) { e.Add(valid.Error); }
            //return new ValidationResponse() { Success = valid.Valid, Errors = e, PropertyId = dynamicpropertyId, PropertyName = property.DisplayName };

            //UPDATE: 29-4-2025
            //Fix Bug Null Reference add exception logic
            var property = Session.Data.Set<DynamicPropertyDefinition>().FirstOrDefault(s => s.Id == dynamicpropertyId);
            if (property == null)
            {
                return new ValidationResponse
                {
                    Success = false,
                    Errors = new List<string> { $"Property with ID {dynamicpropertyId} not found." },
                    PropertyId = dynamicpropertyId
                };
            }

            var dynamicModel = Model as DynamicEntity;
            if (dynamicModel == null)
            {
                return new ValidationResponse
                {
                    Success = false,
                    Errors = new List<string> { $"Model is not a valid DynamicEntity." },
                    PropertyId = dynamicpropertyId,
                    PropertyName = property.DisplayName
                };
            }

            var logic = dynamicModel.DynamicLogic(Session);
            var valid = logic?.Validate(property.Id.ToString());
            if (valid == null)
            {
                return new ValidationResponse
                {
                    Success = false,
                    Errors = new List<string> { "Validation logic returned null." },
                    PropertyId = dynamicpropertyId,
                    PropertyName = property.DisplayName
                };
            }

            var e = new List<string>();
            if (valid.Error != null) { e.Add(valid.Error); }
            return new ValidationResponse
            {
                Success = valid.Valid,
                Errors = e,
                PropertyId = dynamicpropertyId,
                PropertyName = property.DisplayName
            };
        }

        public ValidationResponse PropertyIsValid(PropertyInfo prop)
        {
            //UPDATE: 29-4-2025
            //Add Exception logic if null
            if (prop == null) return new ValidationResponse { Success = false, Errors = new List<string> { "Property is null" } };
            return PropertyIsValid(prop.Name);
        }

        public ValidationResponse PropertyIsValid(string propertyName)
        {
            //Validate();
            //if (ValidationErrors.Count == 0) { return new ValidationResponse() { PropertyName = propertyName, Success = true }; }
            //if (ValidationErrors.Where(w => w.PropertyName == propertyName).Any())
            //{
            //    return ValidationErrors.First(w => w.PropertyName == propertyName);
            //}
            //return new ValidationResponse() { Success = true, PropertyName = propertyName };

            //UPDATE: 29-4-2025
            //Add Exception logic if null
            Validate();

            if (ValidationErrors == null || ValidationErrors.Count == 0)
            {
                return new ValidationResponse
                {
                    PropertyName = propertyName,
                    Success = true
                };
            }

            var error = ValidationErrors.FirstOrDefault(w => w.PropertyName == propertyName);
            if (error != null)
            {
                return error;
            }

            return new ValidationResponse
            {
                PropertyName = propertyName,
                Success = true
            };
        }
    }
}
