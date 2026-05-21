using Microsoft.EntityFrameworkCore;
using Surveillance.Application.DTOs;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Domain.Entities;
using Surveillance.Domain.Enums;
using Surveillance.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Text.RegularExpressions;
using UPHC.SurveillanceDashboard.Models;
using static System.Net.WebRequestMethods;
//using Surveillance.Domain.Entities;


namespace Surveillance.Infrastructure.Repositories
{
    public class Repository : IRepository
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        public Repository(IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        // ============ CASE RECORDS ============

        public async Task<CaseRecord?> GetCaseById_ForUpdateAsync(int id)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            return await db.CaseRecords.AsNoTracking()
                .Include(c => c.Facility)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
        public async Task<CaseRecordDetails?> GetCaseByIdAsync(int id)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            //return await db.CaseRecords
            //    .Include(c => c.Facility)
            //    .FirstOrDefaultAsync(c => c.Id == id);

            return await db.CaseRecords
          .AsNoTracking()
          .Where(c => c.Id == id)
          .Select(c => new CaseRecordDetails
          {
              Id = c.Id,
              PatientName = c.PatientName,
              Phone = c.Phone,
              DiseaseName = c.DiseaseName,
              Symptoms = c.Symptoms,
              AddressOfPatient = c.AddressOfPatient,
              CreatedDate = c.CreatedDate,
              IsCommunicable = c.IsCommunicable,
              Status = c.Status,
              FacilityId = c.FacilityId,
              FacilityName = c.Facility.FacilityName
          })
          .FirstOrDefaultAsync();



        }


        public async Task<int> GetCommunicableCaseCountAsync(DateTime fromDate)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            return await db.CaseRecords
                .AsNoTracking()
                .CountAsync(c =>
                    c.IsCommunicable &&
                    c.OnsetDate >= fromDate.Date);
        }

        public async Task<List<OutbreakDto>> GetConfirmedOutbreaksAsync(DateTime fromDate)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            return await db.CaseRecords
                .AsNoTracking()
                .Where(c =>
                    c.IsCommunicable &&
                    c.Status == CaseStatus.Confirmed &&
                    c.OnsetDate >= fromDate.Date)
                .GroupBy(c => new
                {
                    c.DiseaseName,
                    FacilityName = c.Facility.FacilityName
                })
                .Where(g => g.Count() >= 3)
                .Select(g => new OutbreakDto
                {
                    DiseaseName = g.Key.DiseaseName,
                    FacilityName = g.Key.FacilityName,
                    Count = g.Count(),
                    FirstCaseDate = g.Min(x => x.OnsetDate)
                })
                .ToListAsync();
        }

        public async Task<List<OutbreakDto>> GetSuspectedClustersAsync(DateTime fromDate)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            return await db.CaseRecords
                .AsNoTracking()
                .Where(c =>
                    c.IsCommunicable &&
                    c.Status == CaseStatus.Suspected &&
                    c.OnsetDate >= fromDate.Date)
                .GroupBy(c => new
                {
                    c.DiseaseName,
                    FacilityName = c.Facility.FacilityName
                })
                .Where(g => g.Count() >= 5)
                .Select(g => new OutbreakDto
                {
                    DiseaseName = g.Key.DiseaseName,
                    FacilityName = g.Key.FacilityName,
                    Count = g.Count(),
                    FirstCaseDate = g.Min(x => x.OnsetDate)
                })
                .ToListAsync();
        }

        //Discarded
        //public async Task<List<CaseRecord>> GetCommunicableCasesFromDateAsync(DateTime fromDate)
        //{
        //    using var db = await _dbFactory.CreateDbContextAsync();

        //    return await db.CaseRecords
        //        .Include(c => c.Facility)
        //        .Where(c => c.IsCommunicable && c.OnsetDate >= fromDate.Date)
        //        .ToListAsync();
        //}

        public async Task<List<FacilityCaseInfo>> GetCasesByFacilityAsync(int facilityId, int page = 1, int pageSize = 10)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            //return await db.CaseRecords.AsNoTracking()
            //    .Where(c => c.FacilityId == facilityId)
            //    .OrderByDescending(c => c.CreatedDate)
            //    .Skip((page - 1) * pageSize)
            //    .Take(pageSize)
            //    .ToListAsync();

            return await db.CaseRecords
       .AsNoTracking()
       .Where(c => c.FacilityId == facilityId)
       .OrderByDescending(c => c.CreatedDate)
       .Skip((page - 1) * pageSize)
       .Take(pageSize)
       .Select(c => new FacilityCaseInfo
       {
           Id = c.Id,
           CreatedDate = c.CreatedDate,
           DiseaseName = c.DiseaseName,
           PatientName = c.PatientName
       })
       .ToListAsync();
        }


        //optimized
        public async Task<int> GetCasesCountByFacilityAsync(int facilityId)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            return await db.CaseRecords.AsNoTracking()
                .Where(c => c.FacilityId == facilityId)
                .CountAsync();
        }

        public async Task<CaseRecord> AddCaseAsync(CaseRecord caseRecord)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            db.CaseRecords.Add(caseRecord);
            await db.SaveChangesAsync();

            return caseRecord;
        }

        public async Task UpdateCaseAsync(CaseRecord caseRecord)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            db.CaseRecords.Update(caseRecord);
            await db.SaveChangesAsync();
        }

        // ============ FACILITIES ============

        public async Task<List<FacilityDiseaseData>> GetAllFacilitiesAsync()
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            //return await db.Facilities
            //    .Include(f => f.CaseRecords)
            //    .ToListAsync();


          

            var fromDate = DateTime.UtcNow.AddDays(-14);

            return await db.CaseRecords
                .AsNoTracking()
                .Where(c =>
                    c.IsCommunicable &&
                    c.OnsetDate >= fromDate)
                .GroupBy(c => new
                {
                    c.FacilityId,
                    c.Facility.FacilityName,
                    c.DiseaseName
                })
                .Select(g => new FacilityDiseaseData
                {
                    FacilityId = g.Key.FacilityId,
                    FacilityName = g.Key.FacilityName,
                    DiseaseName = g.Key.DiseaseName,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .ToListAsync();













        }


        // optimized

        public async Task<FacilityInfo?> GetFacilityByIdAsync(int id)
        {
            using var db = await _dbFactory.CreateDbContextAsync();
            return await db.Facilities
       .AsNoTracking()
       .Where(f => f.Id == id)
       .Select(f => new FacilityInfo
       {
           FacilityName = f.FacilityName,
           FacilityAddress = f.FacilityAddress
       })
       .FirstOrDefaultAsync();

            //return await db.Facilities
            //    .Include(f => f.CaseRecords)
            //    .FirstOrDefaultAsync(f => f.Id == id);
        }



        public async Task<List<FacilityStatDto>> GetFacilityStatsAsync(DateTime fromDate)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            return await db.Facilities
                .AsNoTracking()
                .Select(f => new FacilityStatDto
                {
                    Id = f.Id,
                    Name = f.FacilityName,

                    TotalCases = f.CaseRecords.Count(c =>
                        c.IsCommunicable &&
                        c.OnsetDate >= fromDate)
                })
                .ToListAsync();
        }


        public async Task<List<TrendPointDto>> GetTrendDataAsync(DateTime fromDate)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            var groupedData = await db.CaseRecords
                .AsNoTracking()
                .Where(c =>
                    c.IsCommunicable &&
                    c.OnsetDate >= fromDate.Date)
                .GroupBy(c => c.OnsetDate.Date)
                .Select(g => new
                {
                    Date = g.Key,

                    ConfirmedCount = g.Count(c =>
                        c.Status == CaseStatus.Confirmed),

                    SuspectedCount = g.Count(c =>
                        c.Status == CaseStatus.Suspected)
                })
                .ToListAsync();

            var trend = new List<TrendPointDto>();

            for (int i = 13; i >= 0; i--)
            {
                var date = DateTime.UtcNow.Date.AddDays(-i);

                var existing = groupedData
                    .FirstOrDefault(x => x.Date == date);

                trend.Add(new TrendPointDto
                {
                    Label = date.ToString("dd MMM"),

                    ConfirmedCount =
                        existing?.ConfirmedCount ?? 0,

                    SuspectedCount =
                        existing?.SuspectedCount ?? 0
                });
            }

            return trend;
        }

        public async Task<List<DiseaseDistributionDto>> GetDiseaseDistributionAsync(DateTime fromDate)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            return await db.CaseRecords
                .AsNoTracking()
                .Where(c =>
                    c.IsCommunicable &&
                    c.OnsetDate >= fromDate.Date)
                .GroupBy(c => c.DiseaseName)
                .Select(g => new DiseaseDistributionDto
                {
                    DiseaseName = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(6)
                .ToListAsync();
        }


        public async Task<List<FacilityChartDto>> GetFacilityChartDataAsync(DateTime fromDate)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

     /////////////Optimized execution plan - CaseRecords//////////////
     ///

            // CaseRecords
            //     ↓
            // Filter first
            //     ↓-----------------Execution plan will show this as a clustered index scan with a filter on IsCommunicable and OnsetDate
            //GROUP BY Facility
            //     ↓
            //   COUNT
            //return await db.CaseRecords.AsNoTracking().Where(c => c.IsCommunicable && c.OnsetDate >= fromDate).
            //    GroupBy(c => new { c.FacilityId, c.Facility.FacilityName }).
            //    Select(g => new FacilityChartDto { FacilityName = g.Key.FacilityName, Count = g.Count() }).
            //    OrderByDescending(x => x.Count).Take(8).ToListAsync();

            //No so optimized execution plan - Facilities///


            //////Not optimized..Old execution plan - Facilities
            ////                           ↓
            ///                           Count CaseRecords per facility---> old execution plan
            ///                            ↓
            /////                         Correlated subqueries
           
            
            return await db.Facilities
                .AsNoTracking()
                .Select(f => new FacilityChartDto
                {
                    FacilityName = f.FacilityName,

                    Count = f.CaseRecords.Count(c =>
                        c.IsCommunicable &&
                        c.OnsetDate >= fromDate)
                })
                .OrderByDescending(x => x.Count)
                .Take(8)
                .ToListAsync();




        }

        // ============ NOTIFICATIONS ============

        public async Task<List<Notification>> GetNotificationsByFacilityAsync(int facilityId)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            return await db.Notifications
                .Include(n => n.Facility)
                .Include(n => n.CaseRecord)
                .Where(n => n.FacilityId == facilityId)
                .OrderByDescending(n => n.Timestamp)
                .ToListAsync();
        }

        public async Task<List<NotificationDetails>> GetAllNotificationsAsync()
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            return await db.Notifications.AsNoTracking().OrderByDescending(n => n.Timestamp).Take(50).
                Select(n => new NotificationDetails
                { 
                    Id = n.Id,
                    FacilityId = n.FacilityId, 
                    CaseRecordId = n.CaseRecordId,
                    Type = n.Type.ToString(), 
                    IsChecked = n.IsChecked,
                    Timestamp = n.Timestamp,
                    FacilityName = n.Facility.FacilityName,
                    DiseaseName = n.CaseRecord.DiseaseName,
                    Status = n.CaseRecord.Status }).ToListAsync();

            //return await db.Notifications.AsNoTracking()
            //    .Include(n => n.Facility)
            //    .Include(n => n.CaseRecord)
            //    .OrderByDescending(n => n.Timestamp)
            //    .Take(50)
            //    .ToListAsync();
        }

        public async Task<Notification?> GetNotificationByIdAsync(int id)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            return await db.Notifications
                .Include(n => n.Facility)
                .Include(n => n.CaseRecord)
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        public async Task AddNotificationAsync(Notification notification)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            db.Notifications.Add(notification);
            await db.SaveChangesAsync();
        }

        public async Task UpdateNotificationAsync(Notification notification)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            db.Notifications.Update(notification);
            await db.SaveChangesAsync();
        }

        // ============ SAVE ============

        public async Task SaveChangesAsync()
        {
            using var db = await _dbFactory.CreateDbContextAsync();
            await db.SaveChangesAsync();
        }

        public async Task<List<CommunicableRecordListItem>> GetCommunicableRecordsAsync(int pageNumber, int pageSize)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            return await db.CaseRecords

                .AsNoTracking()

                .Where(c => c.IsCommunicable)

                .OrderByDescending(c => c.OnsetDate)

                .Skip((pageNumber - 1) * pageSize)

                .Take(pageSize)

                .Select(c => new CommunicableRecordListItem
                {
                    Id = c.Id,

                    PatientName = c.PatientName,

                    FacilityName = c.Facility.FacilityName,

                    OnsetDate = c.OnsetDate
                })

                .ToListAsync();
        }
    }

}
