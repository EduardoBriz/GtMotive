// <copyright file="PersonId.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System;

namespace GtMotive.Estimate.Microservice.Domain.AggregateModels.Rentals.ValueObjects
{
    public readonly record struct PersonId(Guid Value)
    : IEquatable<PersonId>
    {
        public override string ToString() => this.Value.ToString();

        public static PersonId NewId() => new PersonId(Guid.NewGuid());
    }
}
