using System;
using Microsoft.EntityFrameworkCore;
using MoltenCore.Constants.Enums;

namespace MoltenCore.Data.SQL.Entities.Owned
{
    [Owned]

    public class TimeDuration
    {
        public int Value { get; set; }
        public TimeMeasurementTypes Unit { get; set; } = TimeMeasurementTypes.Days;

        public bool IsShorterThan(TimeDuration other)
        {
            var a = Copy();
            var b = other.Copy();
            b.ChangeUnit(a.Unit);
            return a.Value < b.Value;
        }

        public TimeDuration Copy()
        {
            return new TimeDuration() { Value = Value, Unit = Unit };
        }

        public void ChangeUnit(TimeMeasurementTypes newUnit)
        {
            switch (newUnit)
            {
                case TimeMeasurementTypes.Days:
                    ConvertToDays();
                    break;
                case TimeMeasurementTypes.Months:
                    ConvertToMonths();
                    break;
                case TimeMeasurementTypes.Years:
                    ConvertToYears();
                    break;
            }
            Unit = newUnit;
        }

        private void ConvertToDays()
        {
            switch (Unit)
            {
                case TimeMeasurementTypes.Days:
                    break;
                case TimeMeasurementTypes.Months:
                    Value = Value * 30; // Asumsi 1 bulan = 30 hari
                    break;
                case TimeMeasurementTypes.Years:
                    Value = Value * 365; // Asumsi 1 tahun = 365 hari
                    break;
            }
        }

        private void ConvertToMonths()
        {
            switch (Unit)
            {
                case TimeMeasurementTypes.Days:
                    Value = Value / 30; // Asumsi 1 bulan = 30 hari
                    break;
                case TimeMeasurementTypes.Months:
                    break;
                case TimeMeasurementTypes.Years:
                    Value = Value * 12; // 1 tahun = 12 bulan
                    break;
            }
        }

        private void ConvertToYears()
        {
            switch (Unit)
            {
                case TimeMeasurementTypes.Days:
                    Value = Value / 365; // Asumsi 1 tahun = 365 hari
                    break;
                case TimeMeasurementTypes.Months:
                    Value = Value / 12; // 1 tahun = 12 bulan
                    break;
                case TimeMeasurementTypes.Years:
                    break;
            }
        }

        public override string ToString()
        {
            return $"{Value} [{Unit}]";
        }
    }
}
