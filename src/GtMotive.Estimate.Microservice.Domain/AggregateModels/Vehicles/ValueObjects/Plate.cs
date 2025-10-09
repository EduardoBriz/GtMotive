// <copyright file="Plate.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System;

namespace GtMotive.Estimate.Microservice.Domain.AggregateModels.Vehicles.ValueObjects
{
    public readonly record struct Plate
    {
        public Plate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Plate cannot be empty.", nameof(value));
            }

            this.Value = value.Trim().ToUpperInvariant();
        }

        public string Value { get; }

        public override string ToString() => this.Value;
    }
}