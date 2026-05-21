using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace Surveillance.Application.Features.Cases.Commands
{
    public class CreateCaseCommand : IRequest<int>
    {
        public string PatientName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string DiseaseName { get; set; } = string.Empty;
        public string Symptoms { get; set; } = string.Empty;
        public string AddressOfPatient { get; set; } = string.Empty;
        public DateTime OnsetDate { get; set; }
        public DateTime DateReported { get; set; }

        // User info passed from Blazor
        public string UserId { get; set; } = string.Empty;
        public int FacilityId { get; set; }
    }
}