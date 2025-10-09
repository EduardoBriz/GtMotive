// <copyright file="GlobalSuppressions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

[assembly: SuppressMessage("Security Hotspot", "S4834:Controlling permissions is security-sensitive", Justification = "Needed for Microsoft.AspNetCore.Authorization.IAuthorizationService", Scope = "type", Target = "~T:GtMotive.Estimate.Microservice.Domain.Interfaces.IAuthorizationService")]
[assembly: SuppressMessage("Major Code Smell", "S2326:Unused type parameters should be removed", Justification = "T is necessary for dependency injection.", Scope = "type", Target = "~T:GtMotive.Estimate.Microservice.Domain.Interfaces.IAppLogger`1")]
[assembly: SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1600:Elements should be documented", Justification = "<pendiente>", Scope = "type", Target = "~T:GtMotive.Estimate.Microservice.Domain.Interfaces.IAggregateRoot")]
[assembly: SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1600:Elements should be documented", Justification = "<pendiente>", Scope = "member", Target = "~P:GtMotive.Estimate.Microservice.Domain.AggregateModels.Vehicles.ValueObjects.VehicleId.Value")]
[assembly: SuppressMessage("Design", "CA1040:Evitar interfaces vacías", Justification = "<pendiente>", Scope = "type", Target = "~T:GtMotive.Estimate.Microservice.Domain.Interfaces.IAggregateRoot")]
