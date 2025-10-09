// <copyright file="RentalId.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System;

namespace GtMotive.Estimate.Microservice.Domain.AggregateModels.Rentals.ValueObjects
{
    public readonly record struct RentalId(Guid Value)
    : IEquatable<RentalId>
    {
        public override string ToString() => this.Value.ToString();

        public static RentalId NewId() => new RentalId(Guid.NewGuid());
    }
}
