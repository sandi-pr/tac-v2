using Microsoft.EntityFrameworkCore;
using MoltenCore.Constants;
using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using MoltenCore.Data.DTO;
using MoltenCore.Constants.Enums;

namespace MoltenCore.Data.SQL.Entities.Owned
{
    [Owned]
    public class Weight : IDataStoreEntity
    {
        public decimal Value { get; set; }
        public WeightMeasurementTypes Unit { get; set; } = WeightMeasurementTypes.KG;

        public bool IsLigherThan(Weight other)
        {
            var a = Copy();
            var b = other.Copy();
            b.ChangeUnit(a.Unit);
            return a.Value < b.Value;
        }

        public Weight Copy()
        {
            return new Weight() { Value = Value, Unit = Unit };
        }

        public void ChangeUnit(WeightMeasurementTypes newUnit)
        {
            switch (newUnit)
            {
                case WeightMeasurementTypes.KG:
                    ConvertToKilograms();
                    break;
                case WeightMeasurementTypes.G:
                    ConvertToGrams();
                    break;
                case WeightMeasurementTypes.Oz:
                    ConvertToOunces();
                    break;
                case WeightMeasurementTypes.Lbs:
                    ConvertToLbs();
                    break;
                case WeightMeasurementTypes.St:
                    ConvertToStones();
                    break;
                case WeightMeasurementTypes.t:
                    ConvertToTonne();
                    break;
            }
            Unit = newUnit;
        }

        private void ConvertToTonne()
        {
            switch (Unit)
            {
                case WeightMeasurementTypes.KG:
                    Value = Value * (decimal)0.001;
                    break;
                case WeightMeasurementTypes.G:
                    Value = Value * (decimal)0.000001;
                    break;
                case WeightMeasurementTypes.Oz:
                    Value = Value * (decimal)0.0000283495;
                    break;
                case WeightMeasurementTypes.Lbs:
                    Value = Value * (decimal)0.000453592;
                    break;
                case WeightMeasurementTypes.St:
                    Value = Value * (decimal)0.00635029;
                    break;
                case WeightMeasurementTypes.t:

                    break;
            }
        }

        private void ConvertToStones()
        {
            switch (Unit)
            {
                case WeightMeasurementTypes.KG:
                    Value = Value * (decimal)0.157473;
                    break;
                case WeightMeasurementTypes.G:
                    Value = Value * (decimal)0.000157473;
                    break;
                case WeightMeasurementTypes.Oz:
                    Value = Value * (decimal)0.00446429;
                    break;
                case WeightMeasurementTypes.Lbs:
                    Value = Value * (decimal)0.0714286;
                    break;
                case WeightMeasurementTypes.St:

                    break;
                case WeightMeasurementTypes.t:
                    Value = Value * (decimal)157.473;
                    break;
            }
        }

        private void ConvertToLbs()
        {
            switch (Unit)
            {
                case WeightMeasurementTypes.KG:
                    Value = Value * (decimal)2.20462;
                    break;
                case WeightMeasurementTypes.G:
                    Value = Value * (decimal)0.00220462;
                    break;
                case WeightMeasurementTypes.Oz:
                    Value = Value * (decimal)0.0625;
                    break;
                case WeightMeasurementTypes.Lbs:

                    break;
                case WeightMeasurementTypes.St:
                    Value = Value * (decimal)14;
                    break;
                case WeightMeasurementTypes.t:
                    Value = Value * (decimal)2204.62;
                    break;
            }
        }

        private void ConvertToOunces()
        {
            switch (Unit)
            {
                case WeightMeasurementTypes.KG:
                    Value = Value * (decimal)35.274;
                    break;
                case WeightMeasurementTypes.G:
                    Value = Value * (decimal)0.035274;
                    break;
                case WeightMeasurementTypes.Oz:
                    break;
                case WeightMeasurementTypes.Lbs:
                    Value = Value * (decimal)16;
                    break;
                case WeightMeasurementTypes.St:
                    Value = Value * (decimal)224;
                    break;
                case WeightMeasurementTypes.t:
                    Value = Value * (decimal)35274;
                    break;

            }
        }

        private void ConvertToGrams()
        {
            switch (Unit)
            {
                case WeightMeasurementTypes.KG:
                    Value = Value * (decimal)1000;
                    break;
                case WeightMeasurementTypes.G:

                    break;
                case WeightMeasurementTypes.Oz:
                    Value = Value * (decimal)28.3495;
                    break;
                case WeightMeasurementTypes.Lbs:
                    Value = Value * (decimal)453.592;
                    break;
                case WeightMeasurementTypes.St:
                    Value = Value * (decimal)6350.29;
                    break;
                case WeightMeasurementTypes.t:
                    Value = Value * (decimal)1000000;
                    break;
            }
        }

        private void ConvertToKilograms()
        {
            switch (Unit)
            {
                case WeightMeasurementTypes.KG:

                    break;
                case WeightMeasurementTypes.G:
                    Value = Value * (decimal)0.001;
                    break;
                case WeightMeasurementTypes.Oz:
                    Value = Value * (decimal)0.0283495;
                    break;
                case WeightMeasurementTypes.Lbs:
                    Value = Value * (decimal)0.453592;
                    break;
                case WeightMeasurementTypes.St:
                    Value = Value * (decimal)6.35029;
                    break;
                case WeightMeasurementTypes.t:
                    Value = Value * (decimal)1000;
                    break;
            }
        }

        public override string ToString()
        {
            return Math.Round(Value, 2) + " [" + Unit.ToString() + "]";
        }
    }
}
