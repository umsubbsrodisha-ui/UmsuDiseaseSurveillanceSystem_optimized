using Surveillance.Application.DTOs;
using Surveillance.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using UPHC.SurveillanceDashboard.Models;

namespace Surveillance.Application.Interfaces.Repositories
{

    public interface IRepository
    {
        // ============ CASE RECORDS ============

        Task<CaseRecord?> GetCaseById_ForUpdateAsync(int id);
        Task<CaseRecordDetails?> GetCaseByIdAsync(int id);

        Task<int> GetCommunicableCaseCountAsync(DateTime fromDate);

        Task<List<OutbreakDto>>
            GetConfirmedOutbreaksAsync(DateTime fromDate);

        Task<List<OutbreakDto>>
            GetSuspectedClustersAsync(DateTime fromDate);

        Task<List<FacilityCaseInfo>> GetCasesByFacilityAsync(
            int facilityId,
            int page = 1,
            int pageSize = 10);

        Task<int> GetCasesCountByFacilityAsync(int facilityId);

        Task<CaseRecord> AddCaseAsync(CaseRecord caseRecord);

        Task UpdateCaseAsync(CaseRecord caseRecord);

        Task<List<CommunicableRecordListItem>> GetCommunicableRecordsAsync(int pageNumber,int pageSize);



        // ============ FACILITIES ============

        Task<List<FacilityDiseaseData>> GetAllFacilitiesAsync();

        Task<FacilityInfo?> GetFacilityByIdAsync(int id);

        Task<List<FacilityStatDto>> GetFacilityStatsAsync(DateTime fromDate);

        // ============ DASHBOARD DATA ============
        Task<List<TrendPointDto>> GetTrendDataAsync(DateTime fromDate);

        Task<List<DiseaseDistributionDto>> GetDiseaseDistributionAsync(DateTime fromDate);

        Task<List<FacilityChartDto>> GetFacilityChartDataAsync(DateTime fromDate);


        // ============ NOTIFICATIONS ============

        Task<List<Notification>> GetNotificationsByFacilityAsync(int facilityId);

        Task<List<NotificationDetails>> GetAllNotificationsAsync();

        Task<Notification?> GetNotificationByIdAsync(int id);

        Task AddNotificationAsync(Notification notification);

        Task UpdateNotificationAsync(Notification notification);


        // ============ SAVE ============

        Task SaveChangesAsync();
    }

    //public interface IRepository
    //{
    //    // ============ CASE RECORDS ============
    //    Task<CaseRecordDetails?> GetCaseByIdAsync(int id);
    //    Task<List<CaseRecord>> GetCommunicableCasesFromDateAsync(DateTime fromDate);
    //    Task<List<CaseRecord>> GetCasesByFacilityAsync(int facilityId, int page = 1, int pageSize = 10);
    //    Task<int> GetCasesCountByFacilityAsync(int facilityId);
    //    Task<CaseRecord> AddCaseAsync(CaseRecord caseRecord);
    //    Task UpdateCaseAsync(CaseRecord caseRecord);

    //    // ============ FACILITIES ============
    //    Task<List<Facility>> GetAllFacilitiesAsync();
    //    Task<Facility?> GetFacilityByIdAsync(int id);

    //    // ============ NOTIFICATIONS ============
    //    Task<List<Notification>> GetNotificationsByFacilityAsync(int facilityId);
    //    Task<List<Notification>> GetAllNotificationsAsync();
    //    Task<Notification?> GetNotificationByIdAsync(int id);
    //    Task AddNotificationAsync(Notification notification);
    //    Task UpdateNotificationAsync(Notification notification);

    //    // ============ SAVE ============
    //    Task SaveChangesAsync();
    //}
}











