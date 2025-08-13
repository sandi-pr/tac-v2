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
    public class Length : IDataStoreEntity
    {
        public Length() { }
        public Length(decimal length, SizeMeasurementTypes unit) { Unit = unit; Measurement = length; }
        public decimal Measurement { get; set; }
        public SizeMeasurementTypes Unit { get; set; } = SizeMeasurementTypes.CM;


        public Length Copy()
        {
            return new Length() { Measurement = Measurement,  Unit = Unit };
        }

        public void ChangeUnit(SizeMeasurementTypes newUnit)
        {
            switch (newUnit)
            {
                case SizeMeasurementTypes.M:
                    ConvertToMeter();
                    break;
                case SizeMeasurementTypes.CM:
                    ConvertToCentimeter();
                    break;
                case SizeMeasurementTypes.MM:
                    ConvertToMillimeter();
                    break;
                case SizeMeasurementTypes.KM:
                    ConvertToKilometer();
                    break;
                case SizeMeasurementTypes.Mi:
                    ConvertToMile();
                    break;
                case SizeMeasurementTypes.Ft:
                    ConvertToFeet();
                    break;
                case SizeMeasurementTypes.Inch:
                    ConvertToInch();
                    break;
            }           
            Unit = newUnit;
        }

        public override string ToString()
        {
            return Math.Round(Measurement,2) + " [" + Unit.ToString() + "]";
        }

        private void ConvertToInch()
        {
            switch (Unit)
            {
                case SizeMeasurementTypes.M:
                    Measurement = Measurement * (decimal)39.3701;
                    break;
                case SizeMeasurementTypes.CM:
                    Measurement = Measurement * (decimal)0.393701;
                    break;
                case SizeMeasurementTypes.MM:
                    Measurement = Measurement * (decimal)0.0393701;
                    break;
                case SizeMeasurementTypes.KM:
                    Measurement = Measurement * (decimal)39370.1;
                    break;
                case SizeMeasurementTypes.Mi:
                    Measurement = Measurement * (decimal)63360;
                    break;
                case SizeMeasurementTypes.Ft:
                    Measurement = Measurement * (decimal)12;
                    break;
                case SizeMeasurementTypes.Inch:
                    break;
            }
        }

        private void ConvertToFeet()
        {
            switch (Unit)
            {
                case SizeMeasurementTypes.M:
                    Measurement = Measurement * (decimal)3.28084;
                    break;
                case SizeMeasurementTypes.CM:
                    Measurement = Measurement * (decimal)0.0328084;
                    break;
                case SizeMeasurementTypes.MM:
                    Measurement = Measurement * (decimal)0.00328084;
                    break;
                case SizeMeasurementTypes.KM:
                    Measurement = Measurement * (decimal)3280.84;
                    break;
                case SizeMeasurementTypes.Mi:
                    Measurement = Measurement * (decimal)5280;
                    break;
                case SizeMeasurementTypes.Ft:
                    break;
                case SizeMeasurementTypes.Inch:
                    Measurement = Measurement * (decimal)0.0833333;
                    break;
            }
        }

        private void ConvertToMile()
        {
            switch (Unit)
            {
                case SizeMeasurementTypes.M:
                    Measurement = Measurement * (decimal)0.000621371;
                    break;
                case SizeMeasurementTypes.CM:
                    Measurement = Measurement / (decimal)160934;
                    break;
                case SizeMeasurementTypes.MM:
                    Measurement = Measurement * (decimal)0.000000621371;
                    break;
                case SizeMeasurementTypes.KM:
                    Measurement = Measurement * (decimal)0.621371;
                    break;
                case SizeMeasurementTypes.Mi:
                    break;
                case SizeMeasurementTypes.Ft:
                    Measurement = Measurement * (decimal)0.000189394;
                    break;
                case SizeMeasurementTypes.Inch:
                    Measurement = Measurement * (decimal)0.0000157828;
                    break;
            }
        }

        private void ConvertToKilometer()
        {
            switch (Unit)
            {
                case SizeMeasurementTypes.M:
                    Measurement = Measurement * (decimal)0.001;
                    break;
                case SizeMeasurementTypes.CM:
                    Measurement = Measurement * (decimal)0.00001;
                    break;
                case SizeMeasurementTypes.MM:
                    Measurement = Measurement * (decimal)0.000001;
                    break;
                case SizeMeasurementTypes.KM:
                    break;
                case SizeMeasurementTypes.Mi:
                    Measurement = Measurement * (decimal)1.60934;
                    break;
                case SizeMeasurementTypes.Ft:
                    Measurement = Measurement * (decimal)0.0003048;
                    break;
                case SizeMeasurementTypes.Inch:
                    Measurement = Measurement * (decimal)0.0000254;
                    break;
            }
        }

        private void ConvertToMillimeter()
        {
            switch (Unit)
            {
                case SizeMeasurementTypes.M:
                    Measurement = Measurement * (decimal)1000;
                    break;
                case SizeMeasurementTypes.CM:
                    Measurement = Measurement * (decimal)10;
                    break;
                case SizeMeasurementTypes.MM:
                    break;
                case SizeMeasurementTypes.KM:
                    Measurement = Measurement * (decimal)1000000;
                    break;
                case SizeMeasurementTypes.Mi:
                    Measurement = Measurement * (decimal)1609000;
                    break;
                case SizeMeasurementTypes.Ft:
                    Measurement = Measurement * (decimal)304.8;
                    break;
                case SizeMeasurementTypes.Inch:
                    Measurement = Measurement * (decimal)25.4;
                    break;
            }
        }

        private void ConvertToCentimeter()
        {
            switch (Unit)
            {
                case SizeMeasurementTypes.M:
                    Measurement = Measurement * (decimal)100;
                    break;
                case SizeMeasurementTypes.CM:
                    break;
                case SizeMeasurementTypes.MM:
                    Measurement = Measurement * (decimal)0.1;
                    break;
                case SizeMeasurementTypes.KM:
                    Measurement = Measurement * (decimal)100000;
                    break;
                case SizeMeasurementTypes.Mi:
                    Measurement = Measurement * (decimal)160934;
                    break;
                case SizeMeasurementTypes.Ft:
                    Measurement = Measurement * (decimal)30.48;
                    break;
                case SizeMeasurementTypes.Inch:
                    Measurement = Measurement * (decimal)2.54;
                    break;
            }
        }

        private void ConvertToMeter()
        {
            switch (Unit)
            {
                case SizeMeasurementTypes.M:
                    break;
                case SizeMeasurementTypes.CM:
                    Measurement = Measurement * (decimal)0.01;
                    break;
                case SizeMeasurementTypes.MM:
                    Measurement = Measurement * (decimal)0.001;
                    break;
                case SizeMeasurementTypes.KM:
                    Measurement = Measurement * (decimal)1000;
                    break;
                case SizeMeasurementTypes.Mi:
                    Measurement = Measurement * (decimal)1609.34;
                    break;
                case SizeMeasurementTypes.Ft:
                    Measurement = Measurement * (decimal)0.3048;
                    break;
                case SizeMeasurementTypes.Inch:
                    Measurement = Measurement * (decimal)0.3048;
                    break;
            }
        }
    }
}
