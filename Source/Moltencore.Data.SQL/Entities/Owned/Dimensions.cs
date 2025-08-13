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
    public class Dimensions : IDataStoreEntity
    {
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public decimal Depth { get; set; }
        public SizeMeasurementTypes Unit { get; set; } = SizeMeasurementTypes.CM;

        public decimal Volume
        {
            get { return Width * Height * Depth; }
        }

        public bool FitsInside(Dimensions dims)
        {
            var a = Copy();
            var b = dims.Copy();
            b.ChangeUnit(a.Unit);
            return a.Width * a.Height * a.Depth < b.Width * b.Height * b.Depth;
        }

        public Dimensions Copy()
        {
            return new Dimensions() { Height = Height, Depth = Depth, Width = Width, Unit = Unit };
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
            return "W: " + Math.Round(Width,2) + "  H: " + Math.Round(Height, 2) + "  D: " + Math.Round(Depth, 2) + " [" + Unit.ToString() + "]";
        }

        private void ConvertToInch()
        {
            switch (Unit)
            {
                case SizeMeasurementTypes.M:
                    Width = Width * (decimal)39.3701;
                    Height = Height * (decimal)39.3701;
                    Depth = Depth * (decimal)39.3701;
                    break;
                case SizeMeasurementTypes.CM:
                    Width = Width * (decimal)0.393701;
                    Height = Height * (decimal)0.393701;
                    Depth = Depth * (decimal)0.393701;
                    break;
                case SizeMeasurementTypes.MM:
                    Width = Width * (decimal)0.0393701;
                    Height = Height * (decimal)0.0393701;
                    Depth = Depth * (decimal)0.0393701;
                    break;
                case SizeMeasurementTypes.KM:
                    Width = Width * (decimal)39370.1;
                    Height = Height * (decimal)39370.1;
                    Depth = Depth * (decimal)39370.1;
                    break;
                case SizeMeasurementTypes.Mi:
                    Width = Width * (decimal)63360;
                    Height = Height * (decimal)63360;
                    Depth = Depth * (decimal)63360;
                    break;
                case SizeMeasurementTypes.Ft:
                    Width = Width * (decimal)12;
                    Height = Height * (decimal)12;
                    Depth = Depth * (decimal)12;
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
                    Width = Width * (decimal)3.28084;
                    Height = Height * (decimal)3.28084;
                    Depth = Depth * (decimal)3.28084;
                    break;
                case SizeMeasurementTypes.CM:
                    Width = Width * (decimal)0.0328084;
                    Height = Height * (decimal)0.0328084;
                    Depth = Depth * (decimal)0.0328084;
                    break;
                case SizeMeasurementTypes.MM:
                    Width = Width * (decimal)0.00328084;
                    Height = Height * (decimal)0.00328084;
                    Depth = Depth * (decimal)0.00328084;
                    break;
                case SizeMeasurementTypes.KM:
                    Width = Width * (decimal)3280.84;
                    Height = Height * (decimal)3280.84;
                    Depth = Depth * (decimal)3280.84;
                    break;
                case SizeMeasurementTypes.Mi:
                    Width = Width * (decimal)5280;
                    Height = Height * (decimal)5280;
                    Depth = Depth * (decimal)5280;
                    break;
                case SizeMeasurementTypes.Ft:
                    break;
                case SizeMeasurementTypes.Inch:
                    Width = Width * (decimal)0.0833333;
                    Height = Height * (decimal)0.0833333;
                    Depth = Depth * (decimal)0.0833333;
                    break;
            }
        }

        private void ConvertToMile()
        {
            switch (Unit)
            {
                case SizeMeasurementTypes.M:
                    Width = Width * (decimal)0.000621371;
                    Height = Height * (decimal)0.000621371;
                    Depth = Depth * (decimal)0.000621371;
                    break;
                case SizeMeasurementTypes.CM:
                    Width = Width / (decimal)160934;
                    Height = Height / (decimal)160934;
                    Depth = Depth / (decimal)160934;
                    break;
                case SizeMeasurementTypes.MM:
                    Width = Width * (decimal)0.000000621371;
                    Height = Height * (decimal)0.000000621371;
                    Depth = Depth * (decimal)0.000000621371;
                    break;
                case SizeMeasurementTypes.KM:
                    Width = Width * (decimal)0.621371;
                    Height = Height * (decimal)0.621371;
                    Depth = Depth * (decimal)0.621371;
                    break;
                case SizeMeasurementTypes.Mi:
                    break;
                case SizeMeasurementTypes.Ft:
                    Width = Width * (decimal)0.000189394;
                    Height = Height * (decimal)0.000189394;
                    Depth = Depth * (decimal)0.000189394;
                    break;
                case SizeMeasurementTypes.Inch:
                    Width = Width * (decimal)0.0000157828;
                    Height = Height * (decimal)0.0000157828;
                    Depth = Depth * (decimal)0.0000157828;
                    break;
            }
        }

        private void ConvertToKilometer()
        {
            switch (Unit)
            {
                case SizeMeasurementTypes.M:
                    Width = Width * (decimal)0.001;
                    Height = Height * (decimal)0.001;
                    Depth = Depth * (decimal)0.001;
                    break;
                case SizeMeasurementTypes.CM:
                    Width = Width * (decimal)0.00001;
                    Height = Height * (decimal)0.00001;
                    Depth = Depth * (decimal)0.00001;
                    break;
                case SizeMeasurementTypes.MM:
                    Width = Width * (decimal)0.000001;
                    Height = Height * (decimal)0.000001;
                    Depth = Depth * (decimal)0.000001;
                    break;
                case SizeMeasurementTypes.KM:
                    break;
                case SizeMeasurementTypes.Mi:
                    Width = Width * (decimal)1.60934;
                    Height = Height * (decimal)1.60934;
                    Depth = Depth * (decimal)1.60934;
                    break;
                case SizeMeasurementTypes.Ft:
                    Width = Width * (decimal)0.0003048;
                    Height = Height * (decimal)0.0003048;
                    Depth = Depth * (decimal)0.0003048;
                    break;
                case SizeMeasurementTypes.Inch:
                    Width = Width * (decimal)0.0000254;
                    Height = Height * (decimal)0.0000254;
                    Depth = Depth * (decimal)0.0000254;
                    break;
            }
        }

        private void ConvertToMillimeter()
        {
            switch (Unit)
            {
                case SizeMeasurementTypes.M:
                    Width = Width * (decimal)1000;
                    Height = Height * (decimal)1000;
                    Depth = Depth * (decimal)1000;
                    break;
                case SizeMeasurementTypes.CM:
                    Width = Width * (decimal)10;
                    Height = Height * (decimal)10;
                    Depth = Depth * (decimal)10;
                    break;
                case SizeMeasurementTypes.MM:
                    break;
                case SizeMeasurementTypes.KM:
                    Width = Width * (decimal)1000000;
                    Height = Height * (decimal)1000000;
                    Depth = Depth * (decimal)1000000;
                    break;
                case SizeMeasurementTypes.Mi:
                    Width = Width * (decimal)1609000;
                    Height = Height * (decimal)1609000;
                    Depth = Depth * (decimal)1609000;
                    break;
                case SizeMeasurementTypes.Ft:
                    Width = Width * (decimal)304.8;
                    Height = Height * (decimal)304.8;
                    Depth = Depth * (decimal)304.8;
                    break;
                case SizeMeasurementTypes.Inch:
                    Width = Width * (decimal)25.4;
                    Height = Height * (decimal)25.4;
                    Depth = Depth * (decimal)25.4;
                    break;
            }
        }

        private void ConvertToCentimeter()
        {
            switch (Unit)
            {
                case SizeMeasurementTypes.M:
                    Width = Width * (decimal)100;
                    Height = Height * (decimal)100;
                    Depth = Depth * (decimal)100;
                    break;
                case SizeMeasurementTypes.CM:
                    break;
                case SizeMeasurementTypes.MM:
                    Width = Width * (decimal)0.1;
                    Height = Height * (decimal)0.1;
                    Depth = Depth * (decimal)0.1;
                    break;
                case SizeMeasurementTypes.KM:
                    Width = Width * (decimal)100000;
                    Height = Height * (decimal)100000;
                    Depth = Depth * (decimal)100000;
                    break;
                case SizeMeasurementTypes.Mi:
                    Width = Width * (decimal)160934;
                    Height = Height * (decimal)160934;
                    Depth = Depth * (decimal)160934;
                    break;
                case SizeMeasurementTypes.Ft:
                    Width = Width * (decimal)30.48;
                    Height = Height * (decimal)30.48;
                    Depth = Depth * (decimal)30.48;
                    break;
                case SizeMeasurementTypes.Inch:
                    Width = Width * (decimal)2.54;
                    Height = Height * (decimal)2.54;
                    Depth = Depth * (decimal)2.54;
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
                    Width = Width * (decimal)0.01;
                    Height = Height * (decimal)0.01;
                    Depth = Depth * (decimal)0.01;
                    break;
                case SizeMeasurementTypes.MM:
                    Width = Width * (decimal)0.001;
                    Height = Height * (decimal)0.001;
                    Depth = Depth * (decimal)0.001;
                    break;
                case SizeMeasurementTypes.KM:
                    Width = Width * (decimal)1000;
                    Height = Height * (decimal)1000;
                    Depth = Depth * (decimal)1000;
                    break;
                case SizeMeasurementTypes.Mi:
                    Width = Width * (decimal)1609.34;
                    Height = Height * (decimal)1609.34;
                    Depth = Depth * (decimal)1609.34;
                    break;
                case SizeMeasurementTypes.Ft:
                    Width = Width * (decimal)0.3048;
                    Height = Height * (decimal)0.3048;
                    Depth = Depth * (decimal)0.3048;
                    break;
                case SizeMeasurementTypes.Inch:
                    Width = Width * (decimal)0.3048;
                    Height = Height * (decimal)0.3048;
                    Depth = Depth * (decimal)0.0254;
                    break;
            }
        }
    }
}
