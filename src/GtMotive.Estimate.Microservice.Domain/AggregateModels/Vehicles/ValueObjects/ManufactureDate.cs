using System;
using System.Globalization;

namespace GtMotive.Estimate.Microservice.Domain.AggregateModels.Vehicles.ValueObjects
{
    public readonly struct ManufactureDate : IEquatable<ManufactureDate>
    {
        public ManufactureDate(DateTime value)
        {
            if (value > DateTime.UtcNow)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Future manufacture date not allowed.");
            }

            this.Value = value;
        }

        public DateTime Value { get; }

        public static bool operator ==(ManufactureDate left, ManufactureDate right) => left.Equals(right);

        public static bool operator !=(ManufactureDate left, ManufactureDate right) => !left.Equals(right);

        public bool Equals(ManufactureDate other)
        {
            return this.Value.Equals(other.Value);
        }

        public override bool Equals(object obj)
        {
            if (obj is ManufactureDate other)
            {
                return this.Equals(other);
            }

            return false;
        }

        public override int GetHashCode()
        {
            return this.Value.GetHashCode();
        }

        public bool OlderThanYears(int years)
        {
            var now = DateTime.UtcNow;
            return this.Value < now.AddYears(-years);
        }

        public override string ToString()
        {
            return this.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
    }
}
