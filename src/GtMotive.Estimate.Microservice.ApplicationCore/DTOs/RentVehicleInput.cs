using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.DTOs;

public sealed record RentVehicleInput(Guid VehicleId, Guid PersonId);
