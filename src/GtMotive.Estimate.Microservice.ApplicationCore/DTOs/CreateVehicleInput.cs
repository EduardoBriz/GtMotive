using System;
using GtMotive.Estimate.Microservice.Domain.Enums;

namespace GtMotive.Estimate.Microservice.ApplicationCore.DTOs;

public sealed record CreateVehicleInput(string Plate, DateTime ManufactureDate, VehicleType Type);
