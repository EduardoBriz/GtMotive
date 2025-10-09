// <copyright file="VehicleId.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System;

namespace GtMotive.Estimate.Microservice.Domain.AggregateModels.Vehicles.ValueObjects
{
    public readonly record struct VehicleId(Guid Value)
    : IEquatable<VehicleId>
    {
        public override string ToString() => this.Value.ToString();

        public static VehicleId NewId() => new VehicleId(Guid.NewGuid());
    }
}
