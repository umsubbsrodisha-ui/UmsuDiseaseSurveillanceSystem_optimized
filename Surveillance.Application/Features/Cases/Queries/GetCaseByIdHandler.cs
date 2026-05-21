using MediatR;
using Surveillance.Application.DTOs;
using Surveillance.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Surveillance.Application.Features.Cases.Queries
{
    public class GetCaseByIdHandler : IRequestHandler<GetCaseByIdQuery, CaseDetailsDto?>
    {
        private readonly IRepository _repository;

        public GetCaseByIdHandler(IRepository repository)
        {
            _repository = repository;
        }

        public async Task<CaseDetailsDto?> Handle(GetCaseByIdQuery request, CancellationToken cancellationToken)
        {
            var caseRecord = await _repository.GetCaseById_ForUpdateAsync(request.Id);

            if (caseRecord == null)
                return null;

            // Map Domain Entity → DTO
            return new CaseDetailsDto
            {
                Id = caseRecord.Id,
                PatientName = caseRecord.PatientName,
                Phone = caseRecord.Phone,
                DiseaseName = caseRecord.DiseaseName,
                Symptoms = caseRecord.Symptoms,
                AddressOfPatient = caseRecord.AddressOfPatient,
                CreatedDate = caseRecord.CreatedDate,
                IsCommunicable = caseRecord.IsCommunicable,
                Status = caseRecord.Status.ToString(),
                FacilityId = caseRecord.FacilityId,
                FacilityName = caseRecord.Facility?.FacilityName ?? "N/A"
            };
        }
    }
}